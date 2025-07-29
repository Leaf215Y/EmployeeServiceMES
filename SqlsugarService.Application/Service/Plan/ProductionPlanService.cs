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
                dto.PlanNumber = GenerateProductNumberByTime();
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
        /// 获取树形下拉列表（根据BOM组成界面优化）
        /// </summary>
        /// <returns>树形结构的下拉列表</returns>
        public async Task<ApiResult<List<TreeNodeDto>>> GetBomTreeDropdownSimple()
        {
            try
            {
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
                return ApiResult<List<TreeNodeDto>>.Fail($"获取树形下拉失败：{ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 根据BOM ID获取树形下拉列表（根据BOM组成界面优化）
        /// </summary>
        /// <param name="bomId">BOM ID</param>
        /// <returns>树形结构的下拉列表</returns>
        public async Task<ApiResult<List<TreeNodeDto>>> GetBomTreeDropdownByBomId(Guid bomId)
        {
            // 参数校验
            if (bomId == Guid.Empty)
            {
                return ApiResult<List<TreeNodeDto>>.Fail("BOM ID不能为空", ResultCode.Error);
            }

            try
            {
                // 步骤1：查询指定BOM的所有项目基本信息
                var bomItems = await bomItemBase.AsQueryable()
                    .Where(bi => bi.BomId == bomId)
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

                Console.WriteLine($"=== 查询结果 ===");
                Console.WriteLine($"BOM ID: {bomId}");
                Console.WriteLine($"查询到的项目数量: {bomItems.Count}");
                
                // 详细打印每个项目的信息
                foreach (var item in bomItems)
                {
                    Console.WriteLine($"项目ID: {item.Id}, ParentItemId: {item.ParentItemId}, MaterialId: {item.MaterialId}");
                }

                if (!bomItems.Any())
                {
                    return ApiResult<List<TreeNodeDto>>.Success(new List<TreeNodeDto>(), ResultCode.Success);
                }

                // 步骤2：查询BomInfo信息
                var bomInfo = await _db.Queryable<BomInfo>()
                    .Where(bi => bi.Id == bomId)
                    .FirstAsync();

                if (bomInfo == null)
                {
                    return ApiResult<List<TreeNodeDto>>.Fail($"未找到ID为{bomId}的BOM信息", ResultCode.Error);
                }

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
                    Bom = bomInfo,
                    Material = materials.FirstOrDefault(m => m.Id == bi.MaterialId)
                }).ToList();

                Console.WriteLine($"=== 构建BomItem对象后 ===");
                foreach (var item in bomItemsWithNav)
                {
                    Console.WriteLine($"BomItem ID: {item.Id}, ParentItemId: {item.ParentItemId}");
                }

                // 步骤5：分析层级结构
                var rootItems = bomItemsWithNav.Where(item => item.ParentItemId == null).ToList();
                var childItems = bomItemsWithNav.Where(item => item.ParentItemId != null).ToList();
                
                Console.WriteLine($"=== 层级分析 ===");
                Console.WriteLine($"根节点数量: {rootItems.Count}");
                Console.WriteLine($"子节点数量: {childItems.Count}");
                
                // 检查每个根节点的子节点
                foreach (var root in rootItems)
                {
                    Console.WriteLine($"根节点: {root.Id}");
                    var directChildren = childItems.Where(c => c.ParentItemId == root.Id).ToList();
                    Console.WriteLine($"  直接子节点数量: {directChildren.Count}");
                    foreach (var child in directChildren)
                    {
                        Console.WriteLine($"    子节点: {child.Id}");
                    }
                }

                // 步骤6：构建树形结构
                var tree = BuildSimpleTree(bomItemsWithNav);

                Console.WriteLine($"=== 最终树形结构 ===");
                Console.WriteLine($"根节点数量: {tree.Count}");
                foreach (var node in tree)
                {
                    Console.WriteLine($"根节点: {node.Id}, 子节点数量: {node.Children.Count}");
                }

                return ApiResult<List<TreeNodeDto>>.Success(tree, ResultCode.Success);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"异常: {ex.Message}");
                Console.WriteLine($"堆栈: {ex.StackTrace}");
                return ApiResult<List<TreeNodeDto>>.Fail($"获取BOM树形下拉失败：{ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 测试BOM数据结构（调试用）
        /// </summary>
        /// <param name="bomId">BOM ID</param>
        /// <returns>测试结果</returns>
        public async Task<ApiResult<string>> TestBomStructure(Guid bomId)
        {
            try
            {
                // 直接查询数据库
                var allItems = await bomItemBase.AsQueryable()
                    .Where(bi => bi.BomId == bomId)
                    .Select(bi => new { bi.Id, bi.ParentItemId, bi.MaterialId })
                    .ToListAsync();

                var result = new System.Text.StringBuilder();
                result.AppendLine($"=== BOM结构测试 ===");
                result.AppendLine($"BOM ID: {bomId}");
                result.AppendLine($"总项目数: {allItems.Count}");

                // 分析层级结构
                var rootItems = allItems.Where(item => item.ParentItemId == null).ToList();
                var childItems = allItems.Where(item => item.ParentItemId != null).ToList();

                result.AppendLine($"根节点数: {rootItems.Count}");
                result.AppendLine($"子节点数: {childItems.Count}");

                foreach (var root in rootItems)
                {
                    result.AppendLine($"根节点: {root.Id}");
                    var children = childItems.Where(c => c.ParentItemId == root.Id).ToList();
                    result.AppendLine($"  直接子节点数: {children.Count}");
                    
                    foreach (var child in children)
                    {
                        result.AppendLine($"    子节点: {child.Id}");
                        var grandChildren = childItems.Where(gc => gc.ParentItemId == child.Id).ToList();
                        result.AppendLine($"      孙节点数: {grandChildren.Count}");
                    }
                }

                // 检查孤立节点
                var orphanItems = childItems.Where(item => !allItems.Any(p => p.Id == item.ParentItemId)).ToList();
                if (orphanItems.Any())
                {
                    result.AppendLine($"警告：发现孤立节点 {orphanItems.Count} 个");
                    foreach (var orphan in orphanItems)
                    {
                        result.AppendLine($"  孤立节点: {orphan.Id}, 父节点: {orphan.ParentItemId}");
                    }
                }

                return ApiResult<string>.Success(result.ToString(), ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<string>.Fail($"测试失败：{ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 构建优化的树形结构（根据BOM组成界面）
        /// </summary>
        /// <param name="bomItems">BOM项目列表</param>
        /// <param name="parentId">父节点ID</param>
        /// <param name="startSequence">起始序号</param>
        /// <param name="maxDepth">最大深度限制，防止无限递归</param>
        /// <param name="currentDepth">当前深度</param>
        /// <returns>树形结构</returns>
        private List<TreeNodeDto> BuildOptimizedTree(IEnumerable<BomItem> bomItems, Guid? parentId, int startSequence, int maxDepth = 10, int currentDepth = 0)
        {
            // 防止无限递归
            if (currentDepth >= maxDepth)
            {
                Console.WriteLine($"达到最大深度限制: {maxDepth}");
                return new List<TreeNodeDto>();
            }

            var sequence = startSequence;
            var result = new List<TreeNodeDto>();

            // 获取当前层级的节点
            var currentLevelItems = bomItems.Where(item => item.ParentItemId == parentId).ToList();

            Console.WriteLine($"BuildOptimizedTree - 深度: {currentDepth}, 父节点ID: {parentId}, 当前层级项目数量: {currentLevelItems.Count}");

            foreach (var item in currentLevelItems)
            {
                // 检查是否有子节点
                var hasChildren = bomItems.Any(child => child.ParentItemId == item.Id);
                
                Console.WriteLine($"处理项目: {item.Id}, 父节点: {item.ParentItemId}, 有子节点: {hasChildren}");
                
                // 构建当前节点
                var node = new TreeNodeDto
                {
                    Id = item.Id,
                    Sequence = sequence++,
                    Name = GetNodeName(item),
                    NodeType = GetOptimizedNodeType(item),
                    ProductName = GetProductName(item),
                    ProductNumber = GetProductNumber(item),
                    Specification = GetSpecification(item),
                    MaterialName = item.Material?.MaterialName,
                    MaterialNumber = item.Material?.MaterialNumber,
                    Quantity = item.Quantity,
                    Unit = GetUnit(item),
                    BomNumber = GetBomNumber(item),
                    BomVersion = GetBomVersion(item),
                    UsageQuantity = item.Quantity,
                    UsageRatio = CalculateUsageRatio(item, bomItems),
                    InOutType = GetInOutTypeName(item.InOutType),
                    IsExpandable = hasChildren,
                    Level = currentDepth,
                    ParentId = parentId,
                    Children = hasChildren ? BuildOptimizedTree(bomItems, item.Id, 1, maxDepth, currentDepth + 1) : new List<TreeNodeDto>()
                };

                Console.WriteLine($"创建节点: {node.Id}, 子节点数量: {node.Children.Count}");
                result.Add(node);
            }

            Console.WriteLine($"BuildOptimizedTree - 深度: {currentDepth}, 返回节点数量: {result.Count}");
            return result;
        }

        /// <summary>
        /// 构建树形结构
        /// </summary>
        /// <param name="bomItems">BOM项目列表</param>
        /// <returns>树形结构</returns>
        private List<TreeNodeDto> BuildTreeStructure(List<BomItem> bomItems)
        {
            var result = new List<TreeNodeDto>();
            var itemDict = new Dictionary<Guid, TreeNodeDto>();

            // 第一步：创建所有节点
            foreach (var item in bomItems)
            {
                var node = new TreeNodeDto
                {
                    Id = item.Id,
                    Sequence = 0, // 稍后设置
                    Name = GetNodeName(item),
                    NodeType = GetOptimizedNodeType(item),
                    ProductName = GetProductName(item),
                    ProductNumber = GetProductNumber(item),
                    Specification = GetSpecification(item),
                    MaterialName = item.Material?.MaterialName,
                    MaterialNumber = item.Material?.MaterialNumber,
                    Quantity = item.Quantity,
                    Unit = GetUnit(item),
                    BomNumber = GetBomNumber(item),
                    BomVersion = GetBomVersion(item),
                    UsageQuantity = item.Quantity,
                    UsageRatio = CalculateUsageRatio(item, bomItems),
                    InOutType = GetInOutTypeName(item.InOutType),
                    IsExpandable = false, // 稍后设置
                    Level = 0, // 稍后设置
                    ParentId = item.ParentItemId,
                    Children = new List<TreeNodeDto>()
                };

                itemDict[item.Id] = node;
            }

            // 第二步：建立父子关系
            foreach (var item in bomItems)
            {
                var node = itemDict[item.Id];
                
                if (item.ParentItemId.HasValue && itemDict.ContainsKey(item.ParentItemId.Value))
                {
                    // 有父节点，添加到父节点的子节点列表中
                    var parentNode = itemDict[item.ParentItemId.Value];
                    parentNode.Children.Add(node);
                    parentNode.IsExpandable = true;
                    
                    // 设置层级
                    node.Level = parentNode.Level + 1;
                }
                else
                {
                    // 没有父节点，作为根节点
                    result.Add(node);
                    node.Level = 0;
                }
            }

            // 第三步：设置序号和检查可展开性
            var sequence = 1;
            foreach (var rootNode in result)
            {
                SetSequenceAndExpandable(rootNode, ref sequence);
            }

            return result;
        }

        /// <summary>
        /// 设置序号和可展开性
        /// </summary>
        /// <param name="node">节点</param>
        /// <param name="sequence">序号</param>
        private void SetSequenceAndExpandable(TreeNodeDto node, ref int sequence)
        {
            node.Sequence = sequence++;
            
            // 检查是否有子节点
            if (node.Children.Any())
            {
                node.IsExpandable = true;
                foreach (var child in node.Children)
                {
                    SetSequenceAndExpandable(child, ref sequence);
                }
            }
            else
            {
                node.IsExpandable = false;
            }
        }

        /// <summary>
        /// 计算使用比例
        /// </summary>
        /// <param name="item">当前BOM项目</param>
        /// <param name="allItems">所有BOM项目</param>
        /// <returns>使用比例字符串</returns>
        private string CalculateUsageRatio(BomItem item, IEnumerable<BomItem> allItems)
        {
            try
            {
                // 获取同级项目
                var siblings = allItems.Where(x => x.ParentItemId == item.ParentItemId).ToList();
                
                if (!siblings.Any() || item.Quantity <= 0)
                {
                    return "0%";
                }

                // 计算同级项目的总数量
                var totalQuantity = siblings.Sum(x => x.Quantity);
                
                if (totalQuantity <= 0)
                {
                    return "0%";
                }

                // 计算当前项目的比例
                var ratio = (item.Quantity / totalQuantity) * 100;
                return $"{ratio:F1}%";
            }
            catch
            {
                return "0%";
            }
        }

        /// <summary>
        /// 获取产品名称
        /// </summary>
        private string? GetProductName(BomItem bomItem)
        {
            if (bomItem.Bom != null && !string.IsNullOrWhiteSpace(bomItem.Bom.ProductName) && bomItem.Bom.ProductName != "string")
            {
                return bomItem.Bom.ProductName;
            }
            return bomItem.Material?.MaterialName;
        }

        /// <summary>
        /// 获取产品编号
        /// </summary>
        private string GetProductNumber(BomItem bomItem)
        {
            if (bomItem.Bom != null && bomItem.MaterialId!=null)
            {
                return bomItem.MaterialId.ToString();
            }
            
            if (bomItem.Material != null && !string.IsNullOrWhiteSpace(bomItem.Material.MaterialNumber))
            {
                return bomItem.Material.MaterialNumber;
            }
            
            return "WL025";
        }

        /// <summary>
        /// 获取规格型号
        /// </summary>
        private string GetSpecification(BomItem bomItem)
        {
            if (bomItem.Material != null && !string.IsNullOrWhiteSpace(bomItem.Material.SpecificationModel))
            {
                return bomItem.Material.SpecificationModel;
            }
            return "蓝色";
        }

        /// <summary>
        /// 获取单位
        /// </summary>
        private string GetUnit(BomItem bomItem)
        {
            if (!string.IsNullOrWhiteSpace(bomItem.Unit) && bomItem.Unit != "string")
            {
                return bomItem.Unit;
            }
            return "个";
        }

        /// <summary>
        /// 获取BOM编号
        /// </summary>
        private string? GetBomNumber(BomItem bomItem)
        {
            if (bomItem.Bom != null && !string.IsNullOrWhiteSpace(bomItem.Bom.BomNumber) && bomItem.Bom.BomNumber != "string")
            {
                return bomItem.Bom.BomNumber;
            }
            return null;
        }

        /// <summary>
        /// 获取BOM版本
        /// </summary>
        private string GetBomVersion(BomItem bomItem)
        {
            if (bomItem.Bom != null && !string.IsNullOrWhiteSpace(bomItem.Bom.Version) && bomItem.Bom.Version != "string")
            {
                return bomItem.Bom.Version;
            }
            return "1.0";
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
                return $"{bomItem.Bom.ProductName}";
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
        /// 打印树形结构（调试用）
        /// </summary>
        /// <param name="node">节点</param>
        /// <param name="level">层级</param>
        private void PrintTreeStructure(TreeNodeDto node, int level)
        {
            var indent = new string(' ', level * 2);
            Console.WriteLine($"{indent}节点: {node.Id}, 名称: {node.Name}");
            
            foreach (var child in node.Children)
            {
                PrintTreeStructure(child, level + 1);
            }
        }

        /// <summary>
        /// 构建简单的树形结构
        /// </summary>
        /// <param name="bomItems">BOM项目列表</param>
        /// <returns>树形结构</returns>
        private List<TreeNodeDto> BuildSimpleTree(List<BomItem> bomItems)
        {
            var result = new List<TreeNodeDto>();
            var itemDict = new Dictionary<Guid, TreeNodeDto>();

            // 第一步：创建所有节点
            foreach (var item in bomItems)
            {
                var node = new TreeNodeDto
                {
                    Id = item.Id,
                    Sequence = 0,
                    Name = GetNodeName(item),
                    NodeType = GetOptimizedNodeType(item),
                    ProductName = GetProductName(item),
                    ProductNumber = GetProductNumber(item),
                    Specification = GetSpecification(item),
                    MaterialName = item.Material?.MaterialName,
                    MaterialNumber = item.Material?.MaterialNumber,
                    Quantity = item.Quantity,
                    Unit = GetUnit(item),
                    BomNumber = GetBomNumber(item),
                    BomVersion = GetBomVersion(item),
                    UsageQuantity = item.Quantity,
                    UsageRatio = CalculateUsageRatio(item, bomItems),
                    InOutType = GetInOutTypeName(item.InOutType),
                    IsExpandable = false,
                    Level = 0,
                    ParentId = item.ParentItemId,
                    Children = new List<TreeNodeDto>()
                };

                itemDict[item.Id] = node;
            }

            // 第二步：建立父子关系
            foreach (var item in bomItems)
            {
                var node = itemDict[item.Id];
                
                if (item.ParentItemId.HasValue && itemDict.ContainsKey(item.ParentItemId.Value))
                {
                    // 有父节点，添加到父节点的子节点列表中
                    var parentNode = itemDict[item.ParentItemId.Value];
                    parentNode.Children.Add(node);
                    parentNode.IsExpandable = true;
                    node.Level = parentNode.Level + 1;
                }
                else
                {
                    // 没有父节点，作为根节点
                    result.Add(node);
                    node.Level = 0;
                }
            }

            // 第三步：设置序号
            var sequence = 1;
            foreach (var rootNode in result)
            {
                SetSequenceRecursive(rootNode, ref sequence);
            }

            return result;
        }

        /// <summary>
        /// 递归设置序号
        /// </summary>
        /// <param name="node">节点</param>
        /// <param name="sequence">序号</param>
        private void SetSequenceRecursive(TreeNodeDto node, ref int sequence)
        {
            node.Sequence = sequence++;
            
            foreach (var child in node.Children)
            {
                SetSequenceRecursive(child, ref sequence);
            }
        }
    }
}
