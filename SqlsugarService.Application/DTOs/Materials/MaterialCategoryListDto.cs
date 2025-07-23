using System;

namespace SqlsugarService.Application.DTOs.Materials
{
    /// <summary>
    /// 物料分类列表项DTO（简化版）
    /// </summary>
    public class MaterialCategoryListDto
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 父级分类ID
        /// </summary>
        public Guid? ParentId { get; set; }
    }
} 