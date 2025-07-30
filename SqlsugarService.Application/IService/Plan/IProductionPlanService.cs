using SqlsugarService.Application.DTOs.PlanDto;
using SqlsugarService.Application.Until;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqlsugarService.Application.IService.Plan
{
    public interface IProductionPlanService
    {
        Task<ApiResult> AddProductionPlan(InsertupdateproductionplanDto dto);
        Task<ApiResult> UpdateProductionPlan(InsertupdateproductionplanDto dto);
        Task<ApiResult<PageResult<List<GetproductionplanDto>>>> GetProductionPlanList(GetproductionplanSearchDto seach);
        Task<ApiResult> DeleteProductionPlan(Guid id);
        Task<ApiResult<List<TreeNodeDto>>> GetBomTreeDropdownByBomId(Guid bomId);
       // Task<ApiResult<List<TreeNodeDto>>> GetBomTreeDropdown();
        Task<ApiResult<List<BomTreeDto>>> GetBomTreeDropdownByBomId(Guid bomId);
        Task<ApiResult<List<TreeNodeDto>>> GetBomTreeDropdownSimple();
        
        /// <summary>
        /// 测试BOM数据结构（调试用）
        /// </summary>
        /// <param name="bomId">BOM ID</param>
        /// <returns>测试结果</returns>
        Task<ApiResult<string>> TestBomStructure(Guid bomId);
        
        /// <summary>
        /// 检查BOM数据是否存在（调试用）
        /// </summary>
        /// <returns>数据检查结果</returns>
        Task<ApiResult<string>> CheckBomDataExists();
        
        /// <summary>
        /// 详细分析BOM结构（调试用）
        /// </summary>
        /// <param name="bomId">BOM ID</param>
        /// <returns>详细分析结果</returns>
        Task<ApiResult<string>> AnalyzeBomStructure(Guid bomId);
    }
}
