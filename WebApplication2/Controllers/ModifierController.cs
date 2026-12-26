using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using BLL;
using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Model;
using Asp.Versioning;
using BBL;
using Microsoft.Extensions.Caching.Distributed;

namespace API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ModifierController : ControllerBase
    {
        private IModifierBusiness _modifierBusiness;
        private readonly IItemBusiness _checkBusiness;
        private readonly ILogger<ModifierController> _logger;
        private readonly IDistributedCache _distributedCache;
        public ModifierController(IModifierBusiness ModifierBusiness, IItemBusiness checkbusiness
            , ILogger<ModifierController> logger, IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
            _modifierBusiness = ModifierBusiness;
            _checkBusiness = checkbusiness;
            _logger = logger;
        }
        [Route("GetById/{id}")]
        [HttpGet]
        public ModifierModel GetDatabyID(string id)
        {
            return _modifierBusiness.GetDatabyID(id)
                ?? throw new KeyNotFoundException($"Không tìm thấy modifier có mã '{id}'.");
        }
    }
}
