using Microsoft.AspNetCore.Mvc;
using BBL;
using Microsoft.Extensions.Caching.Memory;
using Asp.Versioning;
using Model;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class EmployeeController : ControllerBase
{
    private const string AllItemsCacheKey = "all-employee";
    private static readonly string[] Positions = { "admin", "waiter", "chef", "cashier", "out" };
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IEmployeeBusiness _employeeBusiness;
    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache _distributedCache;
    private readonly ILogger<EmployeeController> _logger;

    public EmployeeController(
        IEmployeeBusiness employeeBusiness,
        IMemoryCache memoryCache,
        IDistributedCache distributedCache,
        ILogger<EmployeeController> logger)
    {
        _employeeBusiness = employeeBusiness;
        _memoryCache = memoryCache;
        _logger = logger;
        _distributedCache = distributedCache;

    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult<EmployeeModel>> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Mã xe không được để trống.", nameof(id));
        }

        var cacheKey = $"item_{id}";
        var cachedData = await _distributedCache.GetStringAsync(cacheKey, cancellationToken);
        if (!string.IsNullOrWhiteSpace(cachedData))
        {
            _logger.LogInformation("Distributed cache hit cho xe {ItemId}", id);
            return Ok(JsonSerializer.Deserialize<EmployeeModel>(cachedData, JsonOptions));
        }

        _logger.LogInformation("Distributed cache miss cho xe {ItemId}", id);
        var item = _employeeBusiness.GetById(id)
            ?? throw new KeyNotFoundException($"Không tìm thấy xe có mã '{id}'.");

        await _distributedCache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(item, JsonOptions),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
                SlidingExpiration = TimeSpan.FromMinutes(10)
            },
            cancellationToken);

        return Ok(item);
    }
    private static void CheckPosition(string employeepos)
    {
        if (!Positions.Contains(employeepos))
        {
            throw new ArgumentException($"Vị trí phải là một trong: {string.Join(", ", Positions)}.");
        }
    }
}
