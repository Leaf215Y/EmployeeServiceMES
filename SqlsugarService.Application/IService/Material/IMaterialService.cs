using SqlsugarService.Application.DTOs.Materials;
using SqlsugarService.Application.Until;
using SqlsugarService.Domain.Materials;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqlsugarService.Application.IService.Material
{
    public interface IMaterialService
    {
        // 物料分类管理
        Task<ApiResult> AddMaterialCategory(MaterialCategoryDto categoryDto);
        Task<ApiResult<List<MaterialCategoryListDto>>> GetFlatMaterialCategories();
        Task<ApiResult<List<MaterialCategoryTreeDto>>> GetMaterialCategoryTree();

        // 物料管理
        Task<ApiResult> AddMaterial(MaterialDto materialDto);
        Task<ApiResult<PageResult<List<MaterialSimpleDto>>>> GetMaterialsByCategory(Guid categoryId, int pageIndex, int pageSize);

        // 为 MES 工具服务添加的异步方法别名
        Task<ApiResult<PageResult<List<MaterialSimpleDto>>>> GetMaterialListAsync(string? materialName = null, string? materialCode = null);

        // 为库存查询提供包含剩余库存（当前库存量）的简表
        Task<ApiResult<PageResult<List<MaterialInventoryDto>>>> GetMaterialInventoryListAsync(string? materialName = null, string? materialCode = null);
    }
}
