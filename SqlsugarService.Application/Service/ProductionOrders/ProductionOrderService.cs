using SqlsugarService.Application.DTOs.ProductionOrderDto;
using SqlsugarService.Application.IService.ProductionOrders;
using SqlsugarService.Application.Until;
using SqlsugarService.Domain.Plan;
using SqlsugarService.Infrastructure.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using SqlsugarService.Application.IService.Plan;
using SqlsugarService.Application.DTOs.PlanDto;
using SqlsugarService.Application.IService.Process.BomManagement;
using SqlsugarService.Application.DTOs.Process;

namespace SqlsugarService.Application.Service.ProductionOrders
{
    public class ProductionOrderService: IProductionOrderService
    {
        private readonly IBaseRepository<ProductionOrder> productionorderbase;
        private readonly IBaseRepository<ProductionPlan> productionPlanRepository;
        private readonly IProductionPlanService _productionPlanService;
        private readonly IMapper _mapper;
        private readonly IBomService _bomService;

        public ProductionOrderService(
            IBaseRepository<ProductionOrder> productionorderbase, 
            IBaseRepository<ProductionPlan> productionPlanRepository,
            IProductionPlanService productionPlanService,
            IMapper mapper,
            IBomService bomService)
        {
            this.productionorderbase = productionorderbase;
            this.productionPlanRepository = productionPlanRepository;
            this._productionPlanService = productionPlanService;
            this._mapper = mapper;
            this._bomService = bomService;
        }
        
        /// <summary>
        /// 获取生产工单分页列表
        /// </summary>
        /// <param name="search">搜索条件</param>
        /// <returns>分页结果</returns>
        public async Task<ApiResult<PageResult<List<GetProductionOrderDto>>>> GetProductionOrderList(GetProductionOrderSearchDto search)
        { 
            try
            {
                // 获取所有生产工单数据
                var query = await productionorderbase.GetAllAsync();
                
                // 根据搜索条件进行过滤
                if (!string.IsNullOrEmpty(search.OrderNumber))
                {
                    query = query.Where(x => x.OrderNumber.Contains(search.OrderNumber) || 
                                           x.OrderName.Contains(search.OrderNumber)).ToList();
                }
                
                if (!string.IsNullOrEmpty(search.ProductName))
                {
                    query = query.Where(x => x.ProductName.Contains(search.ProductName) || 
                                           x.ProductNumber.Contains(search.ProductName)).ToList();
                }
                
                if (!string.IsNullOrEmpty(search.Status))
                {
                    query = query.Where(x => x.Status == search.Status).ToList();
                }

                // 计算总数和总页数
                var totalCount = query.Count();
                var totalPage = (int)Math.Ceiling(totalCount * 1.0 / search.PageSize);

                // 分页查询
                var productionOrders = query
                    .OrderByDescending(x => x.CreatedAt) // 按创建时间倒序排列
                    .Skip((search.PageIndex - 1) * search.PageSize)
                    .Take(search.PageSize)
                    .ToList();

                // 映射为DTO
                var result = _mapper.Map<List<GetProductionOrderDto>>(productionOrders);

                // 返回分页结果
                return ApiResult<PageResult<List<GetProductionOrderDto>>>.Success(
                    new PageResult<List<GetProductionOrderDto>>
                    {
                        TotalCount = totalCount,
                        TotalPage = totalPage,
                        Data = result
                    },
                    ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<PageResult<List<GetProductionOrderDto>>>.Fail($"获取生产工单列表失败：{ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 根据生产工单列表获取物料信息
        /// </summary>
        /// <param name="search">搜索条件</param>
        /// <returns>包含物料信息的生产工单列表</returns>
        public async Task<ApiResult<PageResult<List<GetProductionOrderWithMaterialsDto>>>> GetProductionOrderListWithMaterials(GetProductionOrderSearchDto search)
        {
            try
            {
                // 1. 获取生产工单列表
                var orderListResult = await GetProductionOrderList(search);
                if (!orderListResult.IsSuc)
                {
                    return ApiResult<PageResult<List<GetProductionOrderWithMaterialsDto>>>.Fail(orderListResult.Msg, ResultCode.Error);
                }

                var productionOrders = orderListResult.Data.Data;
                var result = new List<GetProductionOrderWithMaterialsDto>();

                // 2. 遍历生产工单，获取每个工单对应的生产计划
                foreach (var order in productionOrders)
                {
                    var orderWithMaterials = new GetProductionOrderWithMaterialsDto
                    {
                        // 复制生产工单基本信息
                        Id = order.Id,
                        OrderNumber = order.OrderNumber,
                        OrderName = order.OrderName,
                        ProductionPlanId = order.ProductionPlanId,
                        ProductId = order.ProductId,
                        ProductName = order.ProductName,
                        ProductNumber = order.ProductNumber,
                        Specification = order.Specification,
                        Unit = order.Unit,
                        PlanQuantity = order.PlanQuantity,
                        ActualQuantity = order.ActualQuantity,
                        PlanStartTime = order.PlanStartTime,
                        PlanEndTime = order.PlanEndTime,
                        Status = order.Status,
                        CreatedAt = order.CreatedAt,
                        UpdatedAt = order.UpdatedAt,
                        CreatedBy = order.CreatedBy,
                        UpdatedBy = order.UpdatedBy,
                        
                        // 初始化物料信息
                        Materials = new List<MaterialListItemDto>(),
                        BomId = Guid.Empty,
                        PlanName = "",
                        PlanNumber = "",
                        TotalMaterialQuantity = 0
                    };

                    // 3. 根据生产计划ID获取生产计划信息
                    if (order.ProductionPlanId != Guid.Empty)
                    {
                        var productionPlan = await productionPlanRepository.AsQueryable()
                            .Where(pp => pp.Id == order.ProductionPlanId && !pp.IsDeleted)
                            .FirstAsync();

                        if (productionPlan != null)
                        {
                            orderWithMaterials.BomId = productionPlan.BomId;
                            orderWithMaterials.PlanName = productionPlan.PlanName;
                            orderWithMaterials.PlanNumber = productionPlan.PlanNumber;

                            // 4. 根据BOM ID获取物料信息
                            if (productionPlan.BomId != Guid.Empty)
                            {
                                var materialsResult = await _productionPlanService.GetBomTreeStructure(productionPlan.BomId);
                                if (materialsResult.IsSuc && materialsResult.Data != null)
                                {
                                    // 5. 转换BOM树形结构为物料清单格式
                                    var materialList = ConvertBomTreeToMaterialList(materialsResult.Data, order.PlanQuantity);
                                    orderWithMaterials.Materials = materialList;
                                    
                                    // 6. 计算物料总量
                                    orderWithMaterials.TotalMaterialQuantity = materialList.Sum(m => m.EstimatedUsage);
                                }
                            }
                        }
                    }

                    result.Add(orderWithMaterials);
                }

                // 7. 返回结果
                return ApiResult<PageResult<List<GetProductionOrderWithMaterialsDto>>>.Success(
                    new PageResult<List<GetProductionOrderWithMaterialsDto>>
                    {
                        TotalCount = orderListResult.Data.TotalCount,
                        TotalPage = orderListResult.Data.TotalPage,
                        Data = result
                    },
                    ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<PageResult<List<GetProductionOrderWithMaterialsDto>>>.Fail($"获取生产工单物料信息失败：{ex.Message}", ResultCode.Error);
            }
        }

        /// <summary>
        /// 将BOM树形结构转换为物料清单格式
        /// </summary>
        /// <param name="bomTree">BOM树形结构</param>
        /// <param name="planQuantity">计划数量</param>
        /// <returns>物料清单列表</returns>
        private List<MaterialListItemDto> ConvertBomTreeToMaterialList(List<BomTreeStructureDto> bomTree, decimal planQuantity)
        {
            var materialList = new List<MaterialListItemDto>();
            var sequence = 1;

            // 递归处理BOM树形结构
            ProcessBomTreeNodes(bomTree, planQuantity, materialList, ref sequence);

            return materialList;
        }

        /// <summary>
        /// 递归处理BOM树节点
        /// </summary>
        /// <param name="nodes">BOM节点列表</param>
        /// <param name="parentQuantity">父级数量</param>
        /// <param name="materialList">物料清单列表</param>
        /// <param name="sequence">序号</param>
        private void ProcessBomTreeNodes(List<BomTreeStructureDto> nodes, decimal parentQuantity, List<MaterialListItemDto> materialList, ref int sequence)
        {
            foreach (var node in nodes)
            {
                // 计算实际使用量
                var actualQuantity = node.UsageQuantity * parentQuantity;

                // 创建物料清单项目
                var materialItem = new MaterialListItemDto
                {
                    Sequence = sequence++,
                    MaterialNumber = node.DisplayProductNumber ?? node.MaterialNumber ?? "未知编号",
                    MaterialName = node.DisplayName ?? node.MaterialName ?? "未知物料",
                    Specification = node.DisplaySpecification ?? node.MaterialSpecification ?? "未知规格",
                    Unit = node.Unit ?? "个",
                    EstimatedUsage = actualQuantity,
                    MaterialRatio = CalculateMaterialRatio(node, parentQuantity),
                    MaterialId = node.MaterialId,
                    Level = node.Level,
                    ParentItemId = node.ParentItemId
                };

                materialList.Add(materialItem);

                // 递归处理子节点
                if (node.Children != null && node.Children.Any())
                {
                    ProcessBomTreeNodes(node.Children, actualQuantity, materialList, ref sequence);
                }
            }
        }

        /// <summary>
        /// 计算用料比例
        /// </summary>
        /// <param name="node">BOM节点</param>
        /// <param name="parentQuantity">父级数量</param>
        /// <returns>用料比例字符串</returns>
        private string CalculateMaterialRatio(BomTreeStructureDto node, decimal parentQuantity)
        {
            try
            {
                // 计算比例：当前节点用量 / 父级数量 * 100%
                if (parentQuantity > 0)
                {
                    var ratio = (node.UsageQuantity / parentQuantity) * 100;
                    return $"{ratio:F1}%";
                }
                return "0%";
            }
            catch
            {
                return "0%";
            }
        }

        /// <summary>
        /// 获取生产工单的物料清单
        /// </summary>
        /// <param name="productionOrderId">生产工单ID</param>
        /// <returns>物料清单信息</returns>
        public async Task<ApiResult<MaterialListResultDto>> GetProductionOrderMaterialList(Guid productionOrderId)
        {
            try
            {
                // 1. 获取生产工单信息
                var productionOrder = await productionorderbase.AsQueryable()
                    .Where(po => po.Id == productionOrderId && !po.IsDeleted)
                    .FirstAsync();

                if (productionOrder == null)
                {
                    return ApiResult<MaterialListResultDto>.Fail("生产工单不存在或已被删除", ResultCode.Error);
                }

                // 2. 获取生产计划信息
                var productionPlan = await productionPlanRepository.AsQueryable()
                    .Where(pp => pp.Id == productionOrder.ProductionPlanId && !pp.IsDeleted)
                    .FirstAsync();

                if (productionPlan == null)
                {
                    return ApiResult<MaterialListResultDto>.Fail("关联的生产计划不存在或已被删除", ResultCode.Error);
                }

                // 3. 获取BOM物料信息
                var materialsResult = await _productionPlanService.GetBomTreeStructure(productionPlan.BomId);
                if (!materialsResult.IsSuc || materialsResult.Data == null)
                {
                    return ApiResult<MaterialListResultDto>.Fail("获取BOM物料信息失败", ResultCode.Error);
                }

                // 4. 转换BOM树形结构为物料清单格式
                var materialList = ConvertBomTreeToMaterialList(materialsResult.Data, productionOrder.PlanQuantity);

                // 5. 构建结果
                var result = new MaterialListResultDto
                {
                    ProductionOrderId = productionOrderId,
                    OrderNumber = productionOrder.OrderNumber,
                    OrderName = productionOrder.OrderName,
                    ProductName = productionOrder.ProductName,
                    ProductNumber = productionOrder.ProductNumber,
                    PlanQuantity = productionOrder.PlanQuantity,
                    Unit = productionOrder.Unit,
                    Materials = materialList,
                    TotalMaterialQuantity = materialList.Sum(m => m.EstimatedUsage)
                };

                return ApiResult<MaterialListResultDto>.Success(result, ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<MaterialListResultDto>.Fail($"获取物料清单失败：{ex.Message}", ResultCode.Error);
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
            return $"GDBH{timePart}";
        }

        /// <summary>
        /// 根据生产工单ID获取工艺路线信息
        /// </summary>
        /// <param name="productionOrderId">生产工单ID</param>
        /// <param name="includeDeleted">是否包含已删除的工单，默认true</param>
        /// <returns>工艺路线信息</returns>
        public async Task<ApiResult<GetRoutingDto>> GetProductionOrderRouting(Guid productionOrderId, bool includeDeleted = true)
        {
            try
            {
                // 1. 根据生产工单ID获取生产工单信息
                var query = productionorderbase.AsQueryable().Where(po => po.Id == productionOrderId);
                
                // 如果不包含已删除的工单，则添加删除过滤条件
                if (!includeDeleted)
                {
                    query = query.Where(po => !po.IsDeleted);
                }
                
                var productionOrder = await query.FirstAsync();

                if (productionOrder == null)
                {
                    var message = includeDeleted ? 
                        $"生产工单不存在，ID: {productionOrderId}" : 
                        $"生产工单不存在或已被删除，ID: {productionOrderId}";
                    return ApiResult<GetRoutingDto>.Fail(message, ResultCode.Error);
                }

                // 2. 根据生产工单中的计划ID获取生产计划信息
                if (productionOrder.ProductionPlanId == Guid.Empty)
                {
                    return ApiResult<GetRoutingDto>.Fail("生产工单未关联生产计划", ResultCode.Error);
                }

                var productionPlan = await productionPlanRepository.AsQueryable()
                    .Where(pp => pp.Id == productionOrder.ProductionPlanId && !pp.IsDeleted)
                    .FirstAsync();

                if (productionPlan == null)
                {
                    return ApiResult<GetRoutingDto>.Fail($"关联的生产计划不存在，计划ID: {productionOrder.ProductionPlanId}", ResultCode.Error);
                }

                // 3. 根据生产计划中的BOM ID获取工艺路线信息
                if (productionPlan.BomId == Guid.Empty)
                {
                    return ApiResult<GetRoutingDto>.Fail("生产计划未关联BOM", ResultCode.Error);
                }

                var routingResult = await _bomService.GetRoutingByBomIdAsync(productionPlan.BomId);
                if (!routingResult.IsSuc)
                {
                    return ApiResult<GetRoutingDto>.Fail(routingResult.Msg ?? "获取工艺路线信息失败", routingResult.Code);
                }

                return ApiResult<GetRoutingDto>.Success(routingResult.Data, ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<GetRoutingDto>.Fail($"获取生产工单工艺路线失败：{ex.Message}", ResultCode.Error);
            }
        }
    }
}
