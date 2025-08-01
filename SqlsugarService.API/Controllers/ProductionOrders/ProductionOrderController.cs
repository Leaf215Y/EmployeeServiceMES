using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlsugarService.Application.DTOs.ProductionOrderDto;
using SqlsugarService.Application.IService.ProductionOrders;
using SqlsugarService.Application.Until;

namespace SqlsugarService.API.Controllers.ProductionOrders
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductionOrderController : ControllerBase
    {
        private readonly IProductionOrderService productorderserservice;

        public ProductionOrderController(IProductionOrderService productorderserservice)
        {
            this.productorderserservice = productorderserservice;
        }
        
        /// <summary>
        /// 获取生产工单分页列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ApiResult<PageResult<List<GetProductionOrderDto>>>> GetProductionOrderList([FromQuery]GetProductionOrderSearchDto search)
        {
            return await productorderserservice.GetProductionOrderList(search);
        }

        /// <summary>
        /// 根据生产工单列表获取物料信息
        /// </summary>
        /// <param name="search">搜索条件</param>
        /// <returns>包含物料信息的生产工单列表</returns>
        [HttpGet("with-materials")]
        public async Task<ApiResult<PageResult<List<GetProductionOrderWithMaterialsDto>>>> GetProductionOrderListWithMaterials([FromQuery]GetProductionOrderSearchDto search)
        {
            return await productorderserservice.GetProductionOrderListWithMaterials(search);
        }

        /// <summary>
        /// 获取生产工单的物料清单
        /// </summary>
        /// <param name="productionOrderId">生产工单ID</param>
        /// <returns>物料清单信息</returns>
        [HttpGet("material-list/{productionOrderId}")]
        public async Task<ApiResult<MaterialListResultDto>> GetProductionOrderMaterialList(Guid productionOrderId)
        {
            return await productorderserservice.GetProductionOrderMaterialList(productionOrderId);
        }
    }
}
