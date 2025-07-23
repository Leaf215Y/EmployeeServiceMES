using SqlSugar;
using SqlsugarService.Application.DTOs.Materials;
using SqlsugarService.Application.IService.Material;
using SqlsugarService.Application.Until;
using SqlsugarService.Domain.Materials;
using SqlsugarService.Infrastructure.DbContext;
using SqlsugarService.Infrastructure.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqlsugarService.Application.Service.Material
{
    public class MaterialService : IMaterialService
    {
        private readonly SqlSugarDbContext _dbContext;
        private readonly IBaseRepository<MaterialCategory> _categoryRepository;
        private readonly IBaseRepository<MaterialEntity> _materialRepository;

        public MaterialService(
            SqlSugarDbContext dbContext,
            IBaseRepository<MaterialCategory> categoryRepository,
            IBaseRepository<MaterialEntity> materialRepository)
        {
            _dbContext = dbContext;
            _categoryRepository = categoryRepository;
            _materialRepository = materialRepository;
        }

        #region 物料分类管理

        /// <summary>
        /// 添加物料分类（支持树形结构）
        /// </summary>
        /// <param name="categoryDto">物料分类DTO</param>
        public async Task<ApiResult> AddMaterialCategory(MaterialCategoryDto categoryDto)
        {
            try
            {
                // 验证父分类是否存在
                if (categoryDto.ParentId.HasValue)
                {
                    var parentExists = await _dbContext.Db.Queryable<MaterialCategory>()
                        .AnyAsync(c => c.Id == categoryDto.ParentId.Value);
                    
                    if (!parentExists)
                    {
                        categoryDto.ParentId = Guid.Empty;
                    }
                }

                // 验证同级分类下名称是否重复
                var existingSameName = await _dbContext.Db.Queryable<MaterialCategory>()
                    .Where(c => c.Name == categoryDto.Name && c.ParentId == categoryDto.ParentId)
                    .AnyAsync();

                if (existingSameName)
                {
                    return ApiResult.Fail("同级分类下已存在相同名称", ResultCode.Error);
                }

                // 创建实体并设置基本信息
                var category = new MaterialCategory
                {
                    Id = Guid.NewGuid(),
                    Name = categoryDto.Name,
                    ParentId = categoryDto.ParentId,
                    ParentCategory = null,
                    Remark = categoryDto.Remark,
                    CreatedAt = DateTime.Now,
                    CreatedBy = "system", // 实际应该是当前用户
                    ChildCategories = null,
                    Materials = null,
                };

                await _categoryRepository.InsertAsync(category);

                return ApiResult.Success(ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult.Fail($"添加分类失败: {ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 获取展平的物料分类列表（仅返回ID、名称和父级ID）
        /// </summary>
        public async Task<ApiResult<List<MaterialCategoryListDto>>> GetFlatMaterialCategories()
        {
            try
            {
                // 直接查询简化字段
                var categories = await _dbContext.Db.Queryable<MaterialCategory>()
                    .Select(c => new MaterialCategoryListDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        ParentId = c.ParentId
                    })
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                return ApiResult<List<MaterialCategoryListDto>>.Success(categories, ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<List<MaterialCategoryListDto>>.Fail($"获取分类列表失败: {ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 获取树形结构的物料分类
        /// </summary>
        public async Task<ApiResult<List<MaterialCategoryTreeDto>>> GetMaterialCategoryTree()
        {
            try
            {
                // 获取所有分类的简化数据
                var allCategories = await _dbContext.Db.Queryable<MaterialCategory>()
                    .Select(c => new MaterialCategoryTreeDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        ParentId = c.ParentId
                    })
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                // 只获取根节点（无父级的分类）
                var rootCategories = allCategories.Where(c => c.ParentId == Guid.Empty).ToList();
                
                // 递归构建树形结构
                BuildCategoryTreeDto(rootCategories, allCategories);

                return ApiResult<List<MaterialCategoryTreeDto>>.Success(rootCategories, ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<List<MaterialCategoryTreeDto>>.Fail($"获取分类树失败: {ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 递归构建分类树DTO
        /// </summary>
        private void BuildCategoryTreeDto(List<MaterialCategoryTreeDto> parentNodes, List<MaterialCategoryTreeDto> allNodes)
        {
            foreach (var parent in parentNodes)
            {
                // 查找当前节点的所有子节点
                var children = allNodes.Where(n => n.ParentId == parent.Id).ToList();
                parent.Children = children;

                // 如果有子节点，递归构建子树
                if (children.Any())
                {
                    BuildCategoryTreeDto(children, allNodes);
                }
            }
        }

        #endregion

        #region 物料管理

        /// <summary>
        /// 添加物料
        /// </summary>
        public async Task<ApiResult> AddMaterial(MaterialDto materialDto)
        {
            try
            {
                // 验证分类是否存在
                var categoryExists = await _dbContext.Db.Queryable<MaterialCategory>()
                    .AnyAsync(c => c.Id == materialDto.MaterialCategoryId);
                
                if (!categoryExists)
                {
                    return ApiResult.Fail("物料分类不存在", ResultCode.NotFound);
                }

                // 验证物料编号是否重复
                if (!string.IsNullOrEmpty(materialDto.MaterialNumber))
                {
                    var exists = await _dbContext.Db.Queryable<MaterialEntity>()
                        .AnyAsync(m => m.MaterialNumber == materialDto.MaterialNumber);
                    
                    if (exists)
                    {
                        return ApiResult.Fail("物料编号已存在", ResultCode.Error);
                    }
                }

                // 创建实体并设置基本信息
                var material = new MaterialEntity
                {
                    Id = Guid.NewGuid(),
                    MaterialNumber = materialDto.MaterialNumber,
                    MaterialName = materialDto.MaterialName,
                    SpecificationModel = materialDto.SpecificationModel,
                    Unit = materialDto.Unit,
                    MaterialType = materialDto.MaterialType,
                    MaterialProperty = materialDto.MaterialProperty,
                    MaterialCategoryId = materialDto.MaterialCategoryId,
                    Status = materialDto.Status ?? "启用", // 默认启用
                    PurchasePrice = materialDto.PurchasePrice,
                    SalesPrice = materialDto.SalesPrice,
                    Remarks = materialDto.Remarks,
                    CreatedAt = DateTime.Now,
                    CreatedBy = "system" // 实际应该是当前用户
                };

                // 添加物料
                await _dbContext.Db.Insertable(material).ExecuteCommandAsync();

                return ApiResult.Success(ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult.Fail($"添加物料失败: {ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 按分类获取物料(分页)
        /// </summary>
        public async Task<ApiResult<PageResult<List<MaterialEntity>>>> GetMaterialsByCategory(Guid categoryId, int pageIndex, int pageSize)
        {
            try
            {
                // 构建查询
                var query = _dbContext.Db.Queryable<MaterialEntity>()
                    .Where(m => m.MaterialCategoryId == categoryId);
                
                // 获取总数
                var totalCount = await query.CountAsync();
                
                // 分页查询
                var data = await query.OrderBy(m => m.MaterialNumber)
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var pageResult = new PageResult<List<MaterialEntity>>
                {
                    Data = data,
                    TotalCount = totalCount,
                    TotalPage = (int)Math.Ceiling(totalCount * 1.0 / pageSize)
                };

                return ApiResult<PageResult<List<MaterialEntity>>>.Success(pageResult, ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<PageResult<List<MaterialEntity>>>.Fail(
                    $"获取物料列表失败: {ex.Message}", 
                    ResultCode.Error);
            }
        }

        #endregion
    }
}
