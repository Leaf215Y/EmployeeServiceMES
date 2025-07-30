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
        Task<ApiResult<string>> CheckBomDataExists();
        Task<ApiResult> DeleteProductionPlan(Guid id);
        Task<ApiResult<List<BomTreeDto>>> GetBomTreeDropdownByBomId(Guid bomId);
        Task<ApiResult<List<TreeNodeDto>>> GetBomTreeDropdownSimple();
        Task<ApiResult<PageResult<List<GetproductionplanDto>>>> GetProductionPlanList(GetproductionplanSearchDto seach);
        Task<ApiResult<string>> TestBomStructure(Guid bomId);
        Task<ApiResult> UpdateProductionPlan(InsertupdateproductionplanDto dto);
    }
}
