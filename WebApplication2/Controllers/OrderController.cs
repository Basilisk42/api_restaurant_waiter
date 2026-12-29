using Microsoft.AspNetCore.Mvc;
using BBL;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Asp.Versioning;
using Model;
using System.Data.SqlClient;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class OrderController : ControllerBase
{
    private const string AllTablesCacheKey = "all-table"; // cùng khóa với TableController

    private readonly IOrderBusiness _orderBusiness;
    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache _distributedCache;
    private readonly ILogger<OrderController> _logger;

    public OrderController(
        IOrderBusiness orderBusiness,
        IMemoryCache memoryCache,
        IDistributedCache distributedCache,
        ILogger<OrderController> logger)
    {
        _orderBusiness = orderBusiness;
        _memoryCache = memoryCache;
        _distributedCache = distributedCache;
        _logger = logger;
    }

    // Đơn đang đợi hoàn tất (open, processing) của nhân viên
    [HttpGet("GetPending")]
    public ActionResult<IEnumerable<OrderModel>> GetPending([FromQuery] Guid? employeeid)
    {
        return Ok(_orderBusiness.GetPending(employeeid));
    }

    // Tất cả đơn nhân viên đã tạo từ trước đến nay
    [HttpGet("GetMyOrders")]
    public ActionResult<IEnumerable<OrderModel>> GetMyOrders(
        [FromQuery] Guid employeeid,
        [FromQuery] DateTime? fromdate,
        [FromQuery] DateTime? todate,
        [FromQuery] string? orderstatus)
    {
        try
        {
            return Ok(_orderBusiness.GetHistory(employeeid, fromdate, todate, orderstatus));
        }
        catch (SqlException ex) when (IsRuleError(ex))
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("GetById/{id}")]
    public ActionResult<OrderModel> GetById(string id)
    {
        var order = _orderBusiness.GetDataByID(id)
            ?? throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã '{id}'.");
        return Ok(order);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<OrderModel>> Create(
        [FromBody] OrderModel model,
        CancellationToken cancellationToken)
    {
        try
        {
            model.orderid = _orderBusiness.Create(model);
        }
        catch (SqlException ex) when (IsRuleError(ex))
        {
            return BadRequest(ex.Message);
        }
        await ClearTableCache(model.tableid, cancellationToken);
        _logger.LogInformation("Đã tạo đơn hàng {orderid}", model.orderid);
        return Ok(_orderBusiness.GetDataByID(model.orderid.ToString()));
    }

    [HttpPost("Update")]
    public async Task<ActionResult<OrderModel>> Update(
        [FromBody] OrderModel model,
        CancellationToken cancellationToken)
    {
        if (model.orderid == Guid.Empty)
        {
            throw new ArgumentException("Mã đơn hàng không được để trống.", nameof(model.orderid));
        }
        var existing = _orderBusiness.GetDataByID(model.orderid.ToString())
            ?? throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã '{model.orderid}'.");
        try
        {
            _orderBusiness.Update(model);
        }
        catch (SqlException ex) when (IsRuleError(ex))
        {
            return BadRequest(ex.Message);
        }
        await ClearTableCache(existing.tableid, cancellationToken);
        await ClearTableCache(model.tableid, cancellationToken);
        _logger.LogInformation("Đã sửa đơn hàng {orderid}", model.orderid);
        return Ok(_orderBusiness.GetDataByID(model.orderid.ToString()));
    }

    // Xóa đơn = chuyển sang cancelled
    [HttpPost("Cancel")]
    public async Task<ActionResult<OrderModel>> Cancel(
        [FromBody] OrderCancelModel model,
        CancellationToken cancellationToken)
    {
        var id = model.orderid.ToString();
        var existing = _orderBusiness.GetDataByID(id)
            ?? throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã '{id}'.");
        try
        {
            _orderBusiness.Cancel(id, model.employeeid);
        }
        catch (SqlException ex) when (IsRuleError(ex))
        {
            return BadRequest(ex.Message);
        }
        await ClearTableCache(existing.tableid, cancellationToken);
        _logger.LogInformation("Đã hủy đơn hàng {orderid}", id);
        return Ok(_orderBusiness.GetDataByID(id));
    }

    // 50000 trở lên: lỗi nghiệp vụ trong stored procedure; 2627: trùng; 547: sai khóa ngoại/ràng buộc
    private static bool IsRuleError(SqlException ex) =>
        ex.Number >= 50000 || ex.Number == 2627 || ex.Number == 547;

    private async Task ClearTableCache(Guid? tableid, CancellationToken cancellationToken)
    {
        _memoryCache.Remove(AllTablesCacheKey);
        if (tableid != null)
        {
            await _distributedCache.RemoveAsync($"item_{tableid}", cancellationToken);
        }
    }
}
