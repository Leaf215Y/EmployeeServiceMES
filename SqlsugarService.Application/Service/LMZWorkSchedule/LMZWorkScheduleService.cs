using SqlSugar;
using SqlsugarService.Application.DTOs.LMZWorkSchedule;
using SqlsugarService.Application.IService.LMZWorkSchedule;
using SqlsugarService.Application.Until;
using SqlsugarService.Domain;
using SqlsugarService.Domain.Craftsmanship;
using SqlsugarService.Domain.Plan;
using SqlsugarService.Domain.QualityInspection;
using SqlsugarService.Domain.Station;
using SqlsugarService.Domain.Team;
using SqlsugarService.Infrastructure.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SqlsugarService.Application.Service.LMZWorkSchedule
{
    /// <summary>
    /// LMZ质检系统服务实现类
    /// </summary>
    public class LMZWorkScheduleService : ILMZWorkScheduleService
    {
        #region 依赖注入

        private readonly SqlSugarDbContext _dbContext;

        public LMZWorkScheduleService(SqlSugarDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        #endregion

        #region LMZ质检系统基础列表

        /// <summary>
        /// 分页获取质检系统基础列表
        /// </summary>
        /// <param name="queryDto">查询参数</param>
        /// <returns>分页的质检列表</returns>
        public async Task<ApiResult<PageResult<List<LMZWorkScheduleListDto>>>> LMZGetWorkSchedulePagedAsync(LMZWorkScheduleQueryDto queryDto)
        {
            try
            {
                // 参数验证
                if (queryDto.PageIndex < 1)
                {
                    return ApiResult<PageResult<List<LMZWorkScheduleListDto>>>.Fail(
                        "页码必须大于0", ResultCode.ValidationError);
                }

                if (queryDto.PageSize < 1 || queryDto.PageSize > 1000)
                {
                    return ApiResult<PageResult<List<LMZWorkScheduleListDto>>>.Fail(
                        "每页大小必须在1-1000之间", ResultCode.ValidationError);
                }

                // 构建查询 - 关联工单任务表和质检表
                var query = _dbContext.Db.Queryable<WorkOrderTaskEntity>()
                    .LeftJoin<ProductionOrder>((wot, po) => wot.ProductionOrderId == po.Id)
                    .LeftJoin<WorkReportInspectionEntity>((wot, po, wri) => wot.ProcessStepId == wri.ProcessStepId)
                    .LeftJoin<Users>((wot, po, wri, u) => wri.InspectorId == u.Id);

                // 添加过滤条件
                if (!string.IsNullOrWhiteSpace(queryDto.OrderName))
                {
                    query = query.Where((wot, po, wri, u) => po.OrderName.Contains(queryDto.OrderName.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(queryDto.Status))
                {
                    query = query.Where((wot, po, wri, u) => wot.Status == queryDto.Status.Trim());
                }

                // 获取总数
                var totalCount = await query.CountAsync();

                // 查询数据并直接映射到DTO
                var data = await query
                    .OrderBy("wot.PlanStartTime desc")
                    .Skip((queryDto.PageIndex - 1) * queryDto.PageSize)
                    .Take(queryDto.PageSize)
                    .Select<LMZWorkScheduleListDto>("wot.SequenceNumber, wot.TaskNumber, wri.InspectionCode, wot.ProcessName, wot.PlanStartTime, wri.InspectionTime, wri.InspectionType, wri.OverallResult, u.DisplayName as InspectorName, wri.TestedQuantity, wri.QualifiedQuantity, wot.Status")
                    .ToListAsync();

                var pageResult = new PageResult<List<LMZWorkScheduleListDto>>
                {
                    Data = data,
                    TotalCount = totalCount,
                    TotalPage = (int)Math.Ceiling(totalCount * 1.0 / queryDto.PageSize)
                };

                return ApiResult<PageResult<List<LMZWorkScheduleListDto>>>.Success(pageResult, ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<PageResult<List<LMZWorkScheduleListDto>>>.Fail(
                    $"获取质检列表失败: {ex.Message}", ResultCode.Error);
            }
        }

        #endregion

        #region LMZ质检系统详细列表

        /// <summary>
        /// 分页获取质检系统详细列表
        /// </summary>
        /// <param name="queryDto">查询参数</param>
        /// <returns>分页的质检详细列表</returns>
        public async Task<ApiResult<PageResult<List<LMZWorkScheduleDetailDto>>>> LMZGetWorkScheduleDetailPagedAsync(LMZWorkScheduleQueryDto queryDto)
        {
            try
            {
                // 参数验证
                if (queryDto.PageIndex < 1)
                {
                    return ApiResult<PageResult<List<LMZWorkScheduleDetailDto>>>.Fail(
                        "页码必须大于0", ResultCode.ValidationError);
                }

                if (queryDto.PageSize < 1 || queryDto.PageSize > 1000)
                {
                    return ApiResult<PageResult<List<LMZWorkScheduleDetailDto>>>.Fail(
                        "每页大小必须在1-1000之间", ResultCode.ValidationError);
                }

                // 构建复杂查询 - 关联多个表
                var query = _dbContext.Db.Queryable<WorkOrderTaskEntity>()
                    .LeftJoin<ProductionOrder>((wot, po) => wot.ProductionOrderId == po.Id)
                    .LeftJoin<WorkReportInspectionEntity>((wot, po, wri) => wot.ProcessStepId == wri.ProcessStepId)
                    .LeftJoin<StationEntity>((wot, po, wri, s) => wot.StationName == s.StationName)
                    .LeftJoin<TeamEntity>((wot, po, wri, s, t) => wri.TeamId == t.Id)
                    .LeftJoin<Users>((wot, po, wri, s, t, u) => wri.InspectorId == u.Id);

                // 添加过滤条件
                if (!string.IsNullOrWhiteSpace(queryDto.OrderName))
                {
                    query = query.Where((wot, po, wri, s, t, u) => po.OrderName.Contains(queryDto.OrderName.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(queryDto.Status))
                {
                    query = query.Where((wot, po, wri, s, t, u) => wot.Status == queryDto.Status.Trim());
                }

                // 获取总数
                var totalCount = await query.CountAsync();

                // 查询数据并直接映射到DTO
                var data = await query
                    .OrderBy("wot.PlanStartTime desc")
                    .Skip((queryDto.PageIndex - 1) * queryDto.PageSize)
                    .Take(queryDto.PageSize)
                    .Select<LMZWorkScheduleDetailDto>("wot.SequenceNumber, wot.TaskNumber, wri.InspectionCode, po.OrderName, wot.TaskName, wot.StationName, wot.ProcessName, po.ProductName, po.ProductNumber, t.TeamName, '' as ResponsiblePerson, u.DisplayName as InspectorName, wot.PlanQuantity, wot.Status")
                    .ToListAsync();

                var pageResult = new PageResult<List<LMZWorkScheduleDetailDto>>
                {
                    Data = data,
                    TotalCount = totalCount,
                    TotalPage = (int)Math.Ceiling(totalCount * 1.0 / queryDto.PageSize)
                };

                return ApiResult<PageResult<List<LMZWorkScheduleDetailDto>>>.Success(pageResult, ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<PageResult<List<LMZWorkScheduleDetailDto>>>.Fail(
                    $"获取质检详细列表失败: {ex.Message}", ResultCode.Error);
            }
        }

        #endregion

        #region LMZ质检详情

        /// <summary>
        /// 根据ID获取质检详情
        /// </summary>
        /// <param name="taskId">任务ID</param>
        /// <returns>质检详情</returns>
        public async Task<ApiResult<LMZWorkScheduleDetailDto>> LMZGetWorkScheduleByIdAsync(Guid taskId)
        {
            try
            {
                // 查询单个任务的详细信息
                var queryResult = await _dbContext.Db.Queryable<WorkOrderTaskEntity>()
                    .LeftJoin<ProductionOrder>((wot, po) => wot.ProductionOrderId == po.Id)
                    .LeftJoin<WorkReportInspectionEntity>((wot, po, wri) => wot.ProcessStepId == wri.ProcessStepId)
                    .LeftJoin<StationEntity>((wot, po, wri, s) => wot.StationName == s.StationName)
                    .LeftJoin<TeamEntity>((wot, po, wri, s, t) => wri.TeamId == t.Id)
                    .LeftJoin<Users>((wot, po, wri, s, t, u) => wri.InspectorId == u.Id)
                    .Where((wot, po, wri, s, t, u) => wot.Id == taskId)
                    .Select((wot, po, wri, s, t, u) => new
                    {
                        SequenceNumber = wot.SequenceNumber,
                        TaskNumber = wot.TaskNumber,
                        InspectionCode = wri.InspectionCode,
                        OrderName = po.OrderName,
                        TaskName = wot.TaskName,
                        StationName = wot.StationName,
                        ProcessName = wot.ProcessName,
                        ProductName = po.ProductName,
                        ProductNumber = po.ProductNumber,
                        TeamName = t.TeamName,
                        ResponsiblePerson = string.Empty, // 暂时设为空，因为WorkOrderTaskEntity中没有ResponsiblePersonId字段
                        InspectorName = u.DisplayName ?? u.Username,
                        PlanQuantity = wot.PlanQuantity,
                        Status = wot.Status
                    })
                    .FirstAsync();

                if (queryResult == null)
                {
                    return ApiResult<LMZWorkScheduleDetailDto>.Fail("质检任务不存在", ResultCode.NotFound);
                }

                // 转换为DTO
                var result = new LMZWorkScheduleDetailDto
                {
                    SequenceNumber = queryResult.SequenceNumber,
                    TaskNumber = queryResult.TaskNumber ?? string.Empty,
                    InspectionCode = queryResult.InspectionCode ?? string.Empty,
                    OrderName = queryResult.OrderName ?? string.Empty,
                    TaskName = queryResult.TaskName ?? string.Empty,
                    StationName = queryResult.StationName ?? string.Empty,
                    ProcessName = queryResult.ProcessName ?? string.Empty,
                    ProductName = queryResult.ProductName ?? string.Empty,
                    ProductNumber = queryResult.ProductNumber ?? string.Empty,
                    TeamName = queryResult.TeamName ?? string.Empty,
                    ResponsiblePerson = queryResult.ResponsiblePerson ?? string.Empty,
                    InspectorName = queryResult.InspectorName ?? string.Empty,
                    PlanQuantity = queryResult.PlanQuantity,
                    Status = queryResult.Status ?? string.Empty
                };



                return ApiResult<LMZWorkScheduleDetailDto>.Success(result, ResultCode.Success);
            }
            catch (Exception ex)
            {
                return ApiResult<LMZWorkScheduleDetailDto>.Fail(
                    $"获取质检详情失败: {ex.Message}", ResultCode.Error);
            }
        }

        #endregion
    }
}