using System;
using System.Collections.Generic;

namespace SqlsugarService.Application.DTOs.LMZWorkSchedule
{
    /// <summary>
    /// LMZ质检系统列表显示DTO
    /// </summary>
    public class LMZWorkScheduleListDto
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int SequenceNumber { get; set; }

        /// <summary>
        /// 检验编号（任务编号）
        /// </summary>
        public string TaskNumber { get; set; } = string.Empty;

        /// <summary>
        /// 检验号码（检验单号）
        /// </summary>
        public string InspectionCode { get; set; } = string.Empty;

        /// <summary>
        /// 工序名称
        /// </summary>
        public string ProcessName { get; set; } = string.Empty;

        /// <summary>
        /// 当工时间（计划开始时间）
        /// </summary>
        public DateTime PlanStartTime { get; set; }

        /// <summary>
        /// 检验时间
        /// </summary>
        public DateTime? InspectionTime { get; set; }

        /// <summary>
        /// 检验类型
        /// </summary>
        public string InspectionType { get; set; } = string.Empty;

        /// <summary>
        /// 检验结果
        /// </summary>
        public string OverallResult { get; set; } = string.Empty;

        /// <summary>
        /// 检验人
        /// </summary>
        public string InspectorName { get; set; } = string.Empty;

        /// <summary>
        /// 检验数量
        /// </summary>
        public int? TestedQuantity { get; set; }

        /// <summary>
        /// 合格数量
        /// </summary>
        public int? QualifiedQuantity { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// LMZ质检系统详细信息DTO
    /// </summary>
    public class LMZWorkScheduleDetailDto
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int SequenceNumber { get; set; }

        /// <summary>
        /// 检验编号（任务编号）
        /// </summary>
        public string TaskNumber { get; set; } = string.Empty;

        /// <summary>
        /// 检验号码（检验单号）
        /// </summary>
        public string InspectionCode { get; set; } = string.Empty;

        /// <summary>
        /// 工单名称
        /// </summary>
        public string OrderName { get; set; } = string.Empty;

        /// <summary>
        /// 任务名称
        /// </summary>
        public string TaskName { get; set; } = string.Empty;

        /// <summary>
        /// 站点名称
        /// </summary>
        public string StationName { get; set; } = string.Empty;

        /// <summary>
        /// 工序名称
        /// </summary>
        public string ProcessName { get; set; } = string.Empty;

        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// 产品编号
        /// </summary>
        public string ProductNumber { get; set; } = string.Empty;

        /// <summary>
        /// 班组名称
        /// </summary>
        public string TeamName { get; set; } = string.Empty;

        /// <summary>
        /// 任务负责人
        /// </summary>
        public string ResponsiblePerson { get; set; } = string.Empty;

        /// <summary>
        /// 员工人员（检验人）
        /// </summary>
        public string InspectorName { get; set; } = string.Empty;

        /// <summary>
        /// 质检（计划数量）
        /// </summary>
        public decimal PlanQuantity { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// LMZ质检系统查询参数DTO
    /// </summary>
    public class LMZWorkScheduleQueryDto
    {
        /// <summary>
        /// 工单名称
        /// </summary>
        public string? OrderName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string? Status { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; } = 20;
    }
}