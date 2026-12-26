using Microsoft.AspNetCore.Mvc;
using model;
using BBL;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using Asp.Versioning;
using Model;
using System.Net.Http;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class ItemController : ControllerBase
{
    private const string AllItemsCacheKey = "all-item";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IItemBusiness _itemBusiness;
    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache _distributedCache;
    private readonly ILogger<ItemController> _logger;

    public ItemController(
        IItemBusiness itemBusiness,
        IMemoryCache memoryCache,
        IDistributedCache distributedCache,
        ILogger<ItemController> logger)
    {
        _itemBusiness = itemBusiness;
        _memoryCache = memoryCache;
        _distributedCache = distributedCache;
        _logger = logger;
    }
    [HttpGet("GetAll")]
    public ActionResult<IEnumerable<Menu_ItemModel>> GetDatabAll()
    {
        if (_memoryCache.TryGetValue(AllItemsCacheKey, out List<Menu_ItemModel>? items) && items is not null)
        {
            _logger.LogInformation("Memory cache hit cho danh sách xe");
            return Ok(items);
        }

        _logger.LogInformation("Memory cache miss cho danh sách xe");
        items = _itemBusiness.GetDataAll();
        var result = items.Select(item => new
        {
            item.itemid,
            item.Itemname,
            item.Itemtype,
            ImageUrl = (item.Itemimage != null && item.Itemimage.Length > 0)
            ? $"data:image/jpeg;base64,{Convert.ToBase64String(item.Itemimage)}"
            : null
        }).ToList();
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(30))
            .SetSlidingExpiration(TimeSpan.FromMinutes(5));
        _memoryCache.Set(AllItemsCacheKey, items, cacheOptions);
        return Ok(result);
    }

    [Route("GetById/{id}")]
    [HttpGet]
    public Menu_ItemModel GetDatabyID(string id)
    {
        var hoaDon = _itemBusiness.GetDataByID(id)
            ?? throw new KeyNotFoundException($"Không tìm thấy hóa đơn có mã '{id}'.");
        _logger.LogInformation("Đã đọc hóa đơn {HoaDonId}", id);
        return hoaDon;
    }

    //[HttpPost("search")]
    //public ActionResult<ResponseModel> Search([FromBody] Dictionary<string, object> formData)
    //{
    //    var page = GetRequiredInt(formData, "page");
    //    var pageSize = GetRequiredInt(formData, "pageSize");
    //    if (page < 1 || pageSize < 1)
    //    {
    //        throw new ArgumentException("page và pageSize phải lớn hơn 0.");
    //    }

    //    var itemGroupId = GetOptionalString(formData, "item_group_id");
    //    var itemName = GetOptionalString(formData, "item_name");
    //    var data = _itemBusiness.Search(
    //        page,
    //        pageSize,
    //        out var total,
    //        itemGroupId,
    //        itemName);

    //    return Ok(new ResponseModel
    //    {
    //        TotalItems = total,
    //        Data = data,
    //        Page = page,
    //        PageSize = pageSize
    //    });
    //}

    //private static int GetRequiredInt(IReadOnlyDictionary<string, object> data, string key)
    //{
    //    if (!data.TryGetValue(key, out var value) ||
    //        !int.TryParse(Convert.ToString(value), out var result))
    //    {
    //        throw new ArgumentException($"Trường '{key}' không hợp lệ.");
    //    }

    //    return result;
    //}

    //private static string GetOptionalString(IReadOnlyDictionary<string, object> data, string key) =>
    //    data.TryGetValue(key, out var value) ? Convert.ToString(value) ?? string.Empty : string.Empty;
}