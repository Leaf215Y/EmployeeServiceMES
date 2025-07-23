using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlsugarService.Application.Dto.SalesDto;
using SqlsugarService.Application.IService.Sales;
using SqlsugarService.Application.Until;
using SqlsugarService.Domain.InventoryChange;

namespace SqlsugarService.API.Controllers
{
    /// <summary>
    /// 销售出库单
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISalesService salesService;

        public SalesController(ISalesService salesService)
        {
            this.salesService = salesService;
        }
        /// <summary>
        /// 获取销售出库订单列表
        /// </summary>
        /// <param name="seach"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ApiResult<PageResult<List<SalesOutboundEntity>>>> GetSalesOutboundList([FromQuery]Seach seach)
        {
            return await salesService.GetSalesOutboundList(seach);
        }
        /// <summary>
        /// 新增销售出库订单
        /// </summary>
        [HttpPost]
        public async Task<ApiResult> AddSalesOutbound(insertupdatesalesoutboundDto salesoutbounddto)
        {
            return await salesService.AddSalesOutbound(salesoutbounddto);
        }
    }
}
