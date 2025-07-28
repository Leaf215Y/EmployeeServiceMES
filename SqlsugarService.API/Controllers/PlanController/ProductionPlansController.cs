using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlsugarService.Application.DTOs.PlanDto;
using SqlsugarService.Application.IService.Plan;
using SqlsugarService.Application.Until;

namespace SqlsugarService.API.Controllers.PlanController
{
    /// <summary>
    /// 生产计划
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ProductionPlansController : ControllerBase
    {
        private readonly IProductionPlanService _productionPlanService;

        public ProductionPlansController(IProductionPlanService productionPlanService)
        {
            _productionPlanService = productionPlanService;
        }
        /// <summary>
        /// 新增生产计划
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiResult> AddProductionPlan(InsertupdateproductionplanDto dto)
        {
            return await _productionPlanService.AddProductionPlan(dto);
        }

        /// <summary>
        /// 显示生产计划列表(分页)
        /// </summary>
        /// <param name="seach">分页查询参数</param>
        /// <returns>分页结果</returns>
        [HttpGet]
        public async Task<ApiResult<PageResult<List<GetproductionplanDto>>>> GetProductionPlanList([FromQuery] GetproductionplanSearchDto seach)
        {
            return await _productionPlanService.GetProductionPlanList(seach);
        }

        /// <summary>
        /// 获取BOM树形下拉列表
        /// </summary>
        /// <returns>树形结构的BOM下拉列表</returns>
        [HttpGet("bom-tree")]
        public async Task<ApiResult<List<TreeNodeDto>>> GetBomTreeDropdown()
        {
            return await _productionPlanService.GetBomTreeDropdownSimple();
        }

        /// <summary>
        /// 根据BOM ID获取树形下拉列表
        /// </summary>
        /// <param name="bomId">BOM ID</param>
        /// <returns>树形结构的BOM下拉列表</returns>
        [HttpGet("bom-tree/{bomId}")]
        public async Task<ApiResult<List<TreeNodeDto>>> GetBomTreeDropdownByBomId(Guid bomId)
        {
            return await _productionPlanService.GetBomTreeDropdownByBomId(bomId);
        }

        /// <summary>
        /// 获取简单的BOM项目列表（用于测试数据库连接）
        /// </summary>
        /// <returns>简单的BOM项目列表</returns>
        [HttpGet("test/simple-bom-items")]
        public async Task<ApiResult<List<object>>> GetSimpleBomItems()
        {
            return await _productionPlanService.GetSimpleBomItems();
        }

        /// <summary>
        /// 获取简化的BOM树形下拉列表（用于测试）
        /// </summary>
        /// <returns>简化的树形结构的BOM下拉列表</returns>
        [HttpGet("bom-tree-simple")]
        public async Task<ApiResult<List<TreeNodeDto>>> GetBomTreeDropdownSimple()
        {
            return await _productionPlanService.GetBomTreeDropdownSimple();
        }
    }
}
