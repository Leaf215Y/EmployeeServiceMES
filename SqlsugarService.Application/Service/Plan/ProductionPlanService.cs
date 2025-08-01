using AutoMapper;
using SqlsugarService.Application.DTOs.PlanDto;
using SqlsugarService.Application.IService.Plan;
using SqlsugarService.Application.Until;
using SqlsugarService.Domain.InventoryChange;
using SqlsugarService.Domain.Materials;
using SqlsugarService.Domain.Plan;
using SqlsugarService.Infrastructure.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlsugarService.Domain.BOM;
using SqlsugarService.Domain.Craftsmanship;
using SqlSugar;

namespace SqlsugarService.Application.Service.Plan
{
    public class ProductionPlanService : IProductionPlanService
    {
        private readonly IBaseRepository<ProductionPlan> baseplan;
        private readonly IBaseRepository<ProductEntity> entitybase;
        private readonly IBaseRepository<Salesorder> orderbase;
        private readonly IBaseRepository<BomItem> bomItemBase;
        private readonly ISqlSugarClient _db;
        private readonly IMapper mapper;

        public ProductionPlanService(
            IBaseRepository<ProductionPlan> baseplan,
            IBaseRepository<ProductEntity> entitybase,
            IBaseRepository<Salesorder> orderbase,
            IBaseRepository<BomItem> bomItemBase,
            ISqlSugarClient db,
            IMapper mapper)
        {
            this.baseplan = baseplan;
            this.entitybase = entitybase;
            this.orderbase = orderbase;
            this.bomItemBase = bomItemBase;
            this._db = db;
            this.mapper = mapper;
        }

        /// <summary>
        /// 新增生产计划
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ApiResult> AddProductionPlan(InsertupdateproductionplanDto dto)
        {
            // 参数校验
            if (dto == null)
                return ApiResult.Fail("参数不能为空", ResultCode.Error);

            try
            {
                // 根据当前时间生成唯一编号
                dto.ProductNumber = GenerateProductNumberByTime();
                dto.Id = Guid.NewGuid();
                var res = mapper.Map<InsertupdateproductionplanDto, ProductionPlan>(dto);
                var result = await baseplan.InsertAsync(res);
                return result ? ApiResult.Success(ResultCode.Success) : ApiResult.Fail("新增失败", ResultCode.Error);
            }
            catch (Exception ex)
            {
                // 记录日志（此处省略日志记录逻辑）
                return ApiResult.Fail("系统异常：" + ex.Message, ResultCode.Error);
            }
        }

        /// <summary>
        /// 根据当前时间生成唯一的 ProductNumber，格式为 D + yyyyMMddHHmmss
        /// </summary>
        /// <returns></returns>
        private string GenerateProductNumberByTime()
        {
            var now = DateTime.Now;
            var timePart = now.ToString("yyyyMMddHHmmssfff");
            return $"SCJH{timePart}";
        }

        /// <summary>
        /// 修改生产计划
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ApiResult> UpdateProductionPlan(InsertupdateproductionplanDto dto)
        {
            var res = mapper.Map<InsertupdateproductionplanDto, ProductionPlan>(dto);
            var result = await baseplan.UpdateAsync(res);
            return result ? ApiResult.Success(ResultCode.Success) : ApiResult.Fail("更新失败", ResultCode.Error);
        }

        /// <summary>
        /// 显示生产计划列表(分页)
        /// </summary>
        /// <param name="seach">分页查询参数</param>
        /// <returns>分页结果</returns>
        public async Task<ApiResult<PageResult<List<GetproductionplanDto>>>> GetProductionPlanList(GetproductionplanSearchDto seach)
        {
            try
            {
                // 获取分页数据
                var pagedList = await baseplan.GetAllAsync();
                if (!string.IsNullOrEmpty(seach.PlanNumber))
                {
                    pagedList = pagedList.Where(x => x.ProductNumber.Contains(seach.PlanNumber) || x.ProductName.Contains(seach.PlanNumber)).ToList();
                }
                if (!string.IsNullOrEmpty(seach.Unit))
                {
                    pagedList = pagedList.Where(x => x.Unit.Contains(seach.Unit)).ToList();
                }
                if (seach.Status != null)
                {
                    pagedList = pagedList.Where(x => x.Status == seach.Status).ToList();
                }
                var totalCount = pagedList.Count();
                var totalPage = (int)Math.Ceiling((double)totalCount / seach.PageSize);
                var res = pagedList.Skip((seach.PageIndex - 1) * seach.PageSize).Take(seach.PageSize).ToList();
                // 映射为DTO
                var mappedList = mapper.Map<List<GetproductionplanDto>>(res);
                // 构建分页结果
                var result = new PageResult<List<GetproductionplanDto>>
                {
                    Data = mappedList,
                    TotalCount = totalCount,
                    TotalPage = totalPage,
                };

                return ApiResult<PageResult<List<GetproductionplanDto>>>.Success(result, ResultCode.Success);
            }
            catch (Exception ex)
            {
                // 记录日志
                return ApiResult<PageResult<List<GetproductionplanDto>>>.Fail($"查询失败：{ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 删除生产计划
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ApiResult> DeleteProductionPlan(Guid id)
        {
            var result = await baseplan.SoftDeleteAsync(id);
            return result ? ApiResult.Success(ResultCode.Success) : ApiResult.Fail("删除失败", ResultCode.Error);
        }

        /// <summary>
        /// 为 MES 工具服务提供的异步方法别名 - 获取生产计划列表
        /// </summary>
        /// <param name="seach"></param>
        /// <returns></returns>
        public async Task<ApiResult<PageResult<List<GetproductionplanDto>>>> GetProductionPlanListAsync(GetproductionplanSearchDto seach)
        {
            return await GetProductionPlanList(seach);
        }

        /// <summary>
        /// 为 MES 工具服务提供的异步方法别名 - 新增生产计划
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> InsertProductionPlanAsync(InsertupdateproductionplanDto dto)
        {
            var result = await AddProductionPlan(dto);
            return result.Code == ResultCode.Success;
        }

        /// <summary>
        /// 为 MES 工具服务提供的异步方法别名 - 更新生产计划
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateProductionPlanAsync(InsertupdateproductionplanDto dto)
        {
            var result = await UpdateProductionPlan(dto);
            return result.Code == ResultCode.Success;
        }

        /// <summary>
        /// 获取树形下拉列表（根据BOM组成界面优化）
        /// </summary>
        /// <returns>树形结构的下拉列表</returns>
        public async Task<ApiResult<List<TreeNodeDto>>> GetBomTreeDropdownSimple()
        {
            try
            {
                // 首先测试数据库连接
                var connectionTest = await TestDatabaseConnection();
                if (!connectionTest.IsSuc)
                {
                    return ApiResult<List<TreeNodeDto>>.Fail($"数据库连接失败", ResultCode.Error);
                }

                // 使用最简单的查询方式
                // 步骤1：查询所有BOM项目的基本信息
                var bomItems = await bomItemBase.AsQueryable()
                    .Select(bi => new
                    {
                        bi.Id,
                        bi.BomId,
                        bi.MaterialId,
                        bi.ParentItemId,
                        bi.Quantity,
                        bi.Unit,
                        bi.InOutType
                    })
                    .ToListAsync();

                if (!bomItems.Any())
                {
                    return ApiResult<List<TreeNodeDto>>.Success(new List<TreeNodeDto>(), ResultCode.Success);
                }

                // 步骤2：查询BomInfo信息
                var bomIds = bomItems.Select(bi => bi.BomId).Distinct().ToList();
                var bomInfos = await _db.Queryable<BomInfo>()
                    .Where(bi => bomIds.Contains(bi.Id))
                    .ToListAsync();

                // 步骤3：查询MaterialEntity信息
                var materialIds = bomItems.Select(bi => bi.MaterialId).Distinct().Where(id => id != Guid.Empty).ToList();
                var materials = new List<MaterialEntity>();
                if (materialIds.Any())
                {
                    materials = await _db.Queryable<MaterialEntity>()
                        .Where(m => materialIds.Contains(m.Id))
                        .ToListAsync();
                }

                // 步骤4：构建完整的BomItem对象
                var bomItemsWithNav = bomItems.Select(bi => new BomItem
                {
                    Id = bi.Id,
                    BomId = bi.BomId,
                    MaterialId = bi.MaterialId,
                    ParentItemId = bi.ParentItemId,
                    Quantity = bi.Quantity,
                    Unit = bi.Unit,
                    InOutType = bi.InOutType,
                    Bom = bomInfos.FirstOrDefault(b => b.Id == bi.BomId),
                    Material = materials.FirstOrDefault(m => m.Id == bi.MaterialId)
                }).ToList();

                // 步骤5：构建优化的树形结构
                var tree = BuildOptimizedTree(bomItemsWithNav, null, 1);

                return ApiResult<List<TreeNodeDto>>.Success(tree, ResultCode.Success);
            }
            catch (Exception ex)
            {
                // 记录详细的错误信息
                return ApiResult<List<TreeNodeDto>>.Fail($"获取树形下拉失败：{ex.Message}\n堆栈跟踪：{ex.StackTrace}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 获取简单的BOM项目列表（用于测试）
        /// </summary>
        /// <returns>简单的BOM项目列表</returns>
        public async Task<ApiResult<List<object>>> GetSimpleBomItems()
        {
            try
            {
                // 执行最简单的查询，避免复杂的导航属性
                var simpleItems = await bomItemBase.AsQueryable()
                    .Select(bi => new
                    {
                        bi.Id,
                        bi.BomId,
                        bi.MaterialId,
                        bi.ParentItemId,
                        bi.Quantity,
                        bi.Unit,
                        bi.InOutType
                    })
                    .Take(10) // 限制数量
                    .ToListAsync();

                return ApiResult<List<object>>.Success(simpleItems.Cast<object>().ToList(), ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<List<object>>.Fail($"获取简单BOM项目失败：{ex.Message}\n堆栈跟踪：{ex.StackTrace}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 测试数据库连接（简化版本）
        /// </summary>
        /// <returns>连接测试结果</returns>
        private async Task<ApiResult> TestDatabaseConnection()
        {
            try
            {
                // 执行最简单的查询测试连接
                var count = await bomItemBase.AsQueryable()
                    .CountAsync();

                return ApiResult.Success(ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult.Fail($"数据库连接测试失败：{ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 根据BOM ID获取树形下拉列表（根据BOM组成界面优化）
        /// </summary>
        /// <param name="bomId">BOM ID</param>
        /// <returns>树形结构的下拉列表</returns>
        public async Task<ApiResult<List<BomTreeDto>>> GetBomTreeDropdownByBomId(Guid bomId)
        {
            try
            {
                // 1. 查询BOM基本信息
                var bomInfo = await _db.Queryable<BomInfo>()
                    .Where(b => b.Id == bomId)
                    .FirstAsync();

                if (bomInfo == null)
                    return ApiResult<List<BomTreeDto>>.Fail("未找到指定的BOM信息", ResultCode.Error);

                // 2. 查询BOM关联的工艺路线
                var processRoute = await _db.Queryable<ProcessRouteEntity>()
                    .Where(pr => pr.Id == bomInfo.ProcessRouteId)
                    .FirstAsync();

                if (processRoute == null)
                    return ApiResult<List<BomTreeDto>>.Fail("未找到BOM关联的工艺路线", ResultCode.Error);

                // 3. 查询工艺路线中的工序（按顺序）
                var processStepsQuery = await _db.Queryable<ProcessStep>()
                    .LeftJoin<ProcessRouteStep>((ps, prs) => ps.Id == prs.ProcessStepId)
                    .Where((ps, prs) => prs.ProcessRouteId == processRoute.Id)
                    .OrderBy((ps, prs) => prs.StepOrder)
                    .Select((ps, prs) => new
                    {
                        ps.Id,
                        ps.ProcessStepName,
                        ps.ProcessStepNumber,
                        ps.SubBomId,
                        prs.StepOrder
                    })
                    .ToListAsync();

                // 转换为dynamic列表
                var processSteps = processStepsQuery.Cast<dynamic>().ToList();

                // 4. 构建基于工艺路线和工序的BOM树
                var tree = await BuildBomTreeFromProcessSteps(bomInfo, processSteps);

                return ApiResult<List<BomTreeDto>>.Success(tree, ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<List<BomTreeDto>>.Fail($"获取BOM树形结构失败：{ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 递归构建树形结构
        /// </summary>
        /// <param name="bomItems">BOM 项目列表</param>
        /// <param name="parentId">父节点 ID</param>
        /// <returns>树形结构</returns>
        private List<TreeNodeDto> BuildTree(IEnumerable<BomItem> bomItems, Guid? parentId)
        {
            return bomItems
                .Where(item => item.ParentItemId == parentId)
                .Select(item => new TreeNodeDto
                {
                    Id = item.Id,
                    Name = GetNodeName(item),  // 获取节点名称（产品名称或物料名称）
                    NodeType = GetNodeType(item),  // 获取节点类型
                    ProductName = item.Bom?.ProductName,
                    ProductNumber = item.Bom?.BomNumber,
                    MaterialName = item.Material?.MaterialName,
                    MaterialNumber = item.Material?.MaterialNumber,
                    Quantity = item.Quantity,
                    Unit = item.Unit,
                    InOutType = GetInOutTypeName(item.InOutType),
                    Children = BuildTree(bomItems, item.Id)
                })
                .ToList();
        }

        /// <summary>
        /// 构建优化的树形结构（根据BOM组成界面）
        /// </summary>
        /// <param name="bomItems">BOM项目列表</param>
        /// <param name="parentId">父节点ID</param>
        /// <param name="startSequence">起始序号</param>
        /// <returns>树形结构</returns>
        private List<TreeNodeDto> BuildOptimizedTree(IEnumerable<BomItem> bomItems, Guid? parentId, int startSequence)
        {
            var sequence = startSequence;
            return bomItems
                .Where(item => item.ParentItemId == parentId)
                .Select(item => new TreeNodeDto
                {
                    Id = item.Id,
                    Sequence = sequence++,
                    NodeType = GetOptimizedNodeType(item),
                    ProductName = item.Bom?.ProductName,
                    ProductNumber = item.Bom?.BomNumber ?? item.Material?.MaterialNumber ?? "WL025", // 默认产品编号
                    Specification = item.Material.SpecificationModel, // 默认规格型号
                    MaterialName = item.Material?.MaterialName,
                    MaterialNumber = item.Material?.MaterialNumber,
                    Quantity = item.Quantity,
                    Unit = item.Unit ?? "个", // 默认单位
                    BomNumber = item.Bom?.BomNumber,
                    BomVersion = item.Bom?.Version ?? "1.0", // 默认版本
                    UsageQuantity = item.Quantity, // 默认使用量
                    UsageRatio = "20%", // 默认使用比例
                    InOutType = GetInOutTypeName(item.InOutType),
                    IsExpandable = bomItems.Any(child => child.ParentItemId == item.Id),
                    Children = BuildOptimizedTree(bomItems, item.Id, sequence)
                })
                .ToList();
        }

        /// <summary>
        /// 获取优化的节点名称
        /// </summary>
        /// <param name="bomItem">BOM项目</param>
        /// <returns>节点名称</returns>
        private string GetOptimizedNodeName(BomItem bomItem)
        {
            // 优先显示产品名称
            if (bomItem.Bom != null && !string.IsNullOrWhiteSpace(bomItem.Bom.ProductName))
            {
                return bomItem.Bom.ProductName;
            }

            // 其次显示物料名称
            if (bomItem.Material != null && !string.IsNullOrWhiteSpace(bomItem.Material.MaterialName))
            {
                return bomItem.Material.MaterialName;
            }

            // 最后显示BOM编号
            if (bomItem.Bom != null && !string.IsNullOrWhiteSpace(bomItem.Bom.BomNumber))
            {
                return $"BOM: {bomItem.Bom.BomNumber}";
            }

            // 兜底显示
            return $"BOM项目 {bomItem.Id}";
        }

        /// <summary>
        /// 获取优化的节点类型
        /// </summary>
        /// <param name="bomItem">BOM项目</param>
        /// <returns>节点类型</returns>
        private string GetOptimizedNodeType(BomItem bomItem)
        {
            if (bomItem.Bom != null)
            {
                return "产品";
            }
            else if (bomItem.Material != null)
            {
                return bomItem.Material.MaterialType == MaterialTypeEnum.Product ? "产品" : "物料";
            }
            return "未知";
        }

        /// <summary>
        /// 获取节点类型
        /// </summary>
        /// <param name="bomItem">BOM项目</param>
        /// <returns>节点类型</returns>
        private string GetNodeType(BomItem bomItem)
        {
            if (bomItem.Bom != null)
            {
                return "BOM";
            }
            else if (bomItem.Material != null)
            {
                return bomItem.Material.MaterialType == MaterialTypeEnum.Product ? "产品" : "物料";
            }
            return "未知";
        }

        /// <summary>
        /// 获取投入产出类型名称
        /// </summary>
        /// <param name="inOutType">投入产出类型枚举</param>
        /// <returns>类型名称</returns>
        private string GetInOutTypeName(MaterialRelationType inOutType)
        {
            return inOutType switch
            {
                MaterialRelationType.Input => "投入",
                MaterialRelationType.Output => "产出",
                MaterialRelationType.ByProduct => "副产品",
                MaterialRelationType.Scrap => "废料",
                MaterialRelationType.Recycled => "可回收",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取节点名称
        /// 优先显示产品名称，如果没有则显示物料名称
        /// </summary>
        /// <param name="bomItem">BOM项目</param>
        /// <returns>节点名称</returns>
        private string GetNodeName(BomItem bomItem)
        {
            // 优先显示产品名称（来自BomInfo）
            if (bomItem.Bom != null && !string.IsNullOrWhiteSpace(bomItem.Bom.ProductName))
            {
                return $"{bomItem.Bom.ProductName} ({bomItem.Bom.BomNumber})";
            }

            // 其次显示物料名称（来自MaterialEntity）
            if (bomItem.Material != null && !string.IsNullOrWhiteSpace(bomItem.Material.MaterialName))
            {
                var materialInfo = $"{bomItem.Material.MaterialName}";
                if (!string.IsNullOrWhiteSpace(bomItem.Material.MaterialNumber))
                {
                    materialInfo += $" ({bomItem.Material.MaterialNumber})";
                }
                if (bomItem.Quantity > 0)
                {
                    materialInfo += $" - 用量: {bomItem.Quantity}";
                    if (!string.IsNullOrWhiteSpace(bomItem.Unit))
                    {
                        materialInfo += $" {bomItem.Unit}";
                    }
                }
                return materialInfo;
            }

            // 最后显示BOM编号
            if (bomItem.Bom != null && !string.IsNullOrWhiteSpace(bomItem.Bom.BomNumber))
            {
                return $"BOM: {bomItem.Bom.BomNumber}";
            }

            // 兜底显示
            return $"BOM项目 {bomItem.Id}";
        }


        /// <summary>
        /// 构建基于工艺路线和工序的BOM树
        /// </summary>
        /// <param name="bomInfo">BOM信息</param>
        /// <param name="processSteps">工序列表</param>
        /// <returns>树形结构</returns>
        private async Task<List<TreeNodeDto>> BuildProcessBasedBomTree(BomInfo bomInfo, dynamic processSteps)
        {
            var tree = new List<TreeNodeDto>();
            var sequence = 1;

            // 添加BOM根节点
            var bomRootNode = new TreeNodeDto
            {
                Id = bomInfo.Id,
                Sequence = sequence++,
                Name = $"{bomInfo.ProductName} ({bomInfo.BomNumber})",
                NodeType = "BOM",
                ProductName = bomInfo.ProductName,
                ProductNumber = bomInfo.BomNumber,
                BomNumber = bomInfo.BomNumber,
                BomVersion = bomInfo.Version,
                Children = new List<TreeNodeDto>()
            };

            // 为每个工序创建节点
            foreach (var processStep in processSteps)
            {
                var processNode = new TreeNodeDto
                {
                    Id = processStep.Id,
                    Sequence = sequence++,
                    Name = $"工序: {processStep.ProcessStepName} ({processStep.ProcessStepNumber})",
                    NodeType = "工序",
                    Children = new List<TreeNodeDto>()
                };

                // 如果工序有子BOM，递归添加子BOM的内容
                if (processStep.SubBomId != null && processStep.SubBomId != Guid.Empty)
                {
                    var subBomTree = await GetBomTreeDropdownByBomId(processStep.SubBomId);
                    if (subBomTree.IsSuc && subBomTree.Data != null)
                    {
                        processNode.Children.AddRange(subBomTree.Data);
                    }
                    continue;
                }

                // 查询该工序相关的BOM项目
                var bomItems = await bomItemBase.AsQueryable()
                    .Where(bi => bi.BomId == bomInfo.Id)
                    .ToListAsync();

                // 添加BOM项目到工序节点
                foreach (var bomItem in bomItems)
                {
                    var bomItemNode = new TreeNodeDto
                    {
                        Id = bomItem.Id,
                        Sequence = sequence++,
                        Name = $"BOM项目 {bomItem.Id}",
                        NodeType = "BOM项目",
                        Quantity = bomItem.Quantity,
                        Unit = bomItem.Unit,
                        Children = new List<TreeNodeDto>()
                    };
                    processNode.Children.Add(bomItemNode);
                }

                bomRootNode.Children.Add(processNode);
            }

            tree.Add(bomRootNode);
            return tree;
        }

        /// <summary>
        /// 构建简单的BOM树形结构
        /// </summary>
        /// <param name="bomItems">BOM项目列表</param>
        /// <param name="parentId">父节点ID</param>
        /// <returns>树形结构</returns>
        private List<TreeNodeDto> BuildBomTree(List<BomItem> bomItems, Guid? parentId)
        {
            return bomItems
                .Where(item => item.BomId == parentId)
                .Select(item => new TreeNodeDto
                {
                    Id = item.Id,
                    Name = $"BOM项目 {item.Id}",
                    NodeType = "BOM项目",
                    Quantity = item.Quantity,
                    Unit = item.Unit,
                    Children = BuildBomTree(bomItems, item.Id)
                })
                .ToList();
        }

        /// <summary>
        /// 构建基于工艺路线和工序的BOM树
        /// </summary>
        /// <param name="bomInfo">BOM信息</param>
        /// <param name="processSteps">工序列表</param>
        /// <returns>树形结构</returns>
        private async Task<List<BomTreeDto>> BuildProcessBasedBomTree(BomInfo bomInfo, List<dynamic> processSteps)
        {
            var tree = new List<BomTreeDto>();
            var sequence = 1;

            foreach (var processStep in processSteps)
            {
                var node = new BomTreeDto
                {
                    Sequence = sequence++,
                    ProductName = processStep.ProcessStepName,
                    ProductNumber = processStep.ProcessStepNumber,
                    Specification = "工序",
                    Unit = "个",
                    BomNumber = bomInfo.BomNumber,
                    BomVersion = bomInfo.Version ?? "1.0",
                    UsageQuantity = 1,
                    UsageRatio = "100%",
                    IsExpandable = processStep.SubBomId != null && processStep.SubBomId != Guid.Empty,
                    Children = new List<BomTreeDto>()
                };

                // 如果工序有子BOM，递归添加子BOM的内容
                if (node.IsExpandable)
                {
                    var subBomChildren = await GetSubBomTreeNodes(processStep.SubBomId);
                    node.Children.AddRange(subBomChildren);
                }

                tree.Add(node);
            }

            return tree;
        }

        /// <summary>
        /// 获取子BOM的树形节点（新的工具方法）
        /// </summary>
        /// <param name="subBomId">子BOM ID</param>
        /// <returns>子BOM的树形节点列表</returns>
        private async Task<List<BomTreeDto>> GetSubBomTreeNodes(Guid subBomId)
        {
            try
            {
                // 查询子BOM信息
                var subBomInfo = await _db.Queryable<BomInfo>()
                    .Where(b => b.Id == subBomId)
                    .FirstAsync();

                if (subBomInfo == null)
                    return new List<BomTreeDto>();

                // 查询子BOM的工艺路线
                var subProcessRoute = await _db.Queryable<ProcessRouteEntity>()
                    .Where(pr => pr.Id == subBomInfo.ProcessRouteId)
                    .FirstAsync();

                if (subProcessRoute == null)
                    return new List<BomTreeDto>();

                // 查询子BOM的工序
                var subProcessStepsQuery = await _db.Queryable<ProcessStep>()
                    .LeftJoin<ProcessRouteStep>((ps, prs) => ps.Id == prs.ProcessStepId)
                    .Where((ps, prs) => prs.ProcessRouteId == subProcessRoute.Id)
                    .OrderBy((ps, prs) => prs.StepOrder)
                    .Select((ps, prs) => new
                    {
                        ps.Id,
                        ps.ProcessStepName,
                        ps.ProcessStepNumber,
                        ps.SubBomId,
                        prs.StepOrder
                    })
                    .ToListAsync();

                // 转换为dynamic列表
                var subProcessSteps = subProcessStepsQuery.Cast<dynamic>().ToList();

                // 递归构建子BOM的树形结构
                return await BuildBomTreeFromProcessSteps(subBomInfo, subProcessSteps);
            }
            catch (Exception)
            {
                return new List<BomTreeDto>();
            }
        }


        /// <summary>
        /// 从工序步骤构建BOM树形结构（新的工具方法）
        /// </summary>
        /// <param name="bomInfo">BOM信息</param>
        /// <param name="processSteps">工序步骤列表</param>
        /// <returns>树形结构</returns>
        private async Task<List<BomTreeDto>> BuildBomTreeFromProcessSteps(BomInfo bomInfo, List<dynamic> processSteps)
        {
            var tree = new List<BomTreeDto>();
            var sequence = 1;

            foreach (var processStep in processSteps)
            {
                var node = new BomTreeDto
                {
                    Sequence = sequence++,
                    ProductName = processStep.ProcessStepName,
                    ProductNumber = processStep.ProcessStepNumber,
                    Specification = "工序",
                    Unit = "个",
                    BomNumber = bomInfo.BomNumber,
                    BomVersion = bomInfo.Version ?? "1.0",
                    UsageQuantity = 1,
                    UsageRatio = "100%",
                    IsExpandable = processStep.SubBomId != null && processStep.SubBomId != Guid.Empty,
                    Children = new List<BomTreeDto>()
                };

                // 如果工序有子BOM，递归添加子BOM的内容
                if (node.IsExpandable)
                {
                    var subBomChildren = await GetSubBomTreeNodes(processStep.SubBomId);
                    node.Children.AddRange(subBomChildren);
                }

                tree.Add(node);
            }

            return tree;
        }
    }
}

