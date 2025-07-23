using SqlsugarService.Domain.Materials;
using System;
using System.ComponentModel.DataAnnotations;

namespace SqlsugarService.Application.DTOs.Materials
{
    /// <summary>
    /// 物料数据传输对象
    /// </summary>
    public class MaterialDto
    {
        /// <summary>
        /// 物料编号
        /// </summary>
        [Required(ErrorMessage = "物料编号不能为空")]
        [StringLength(30, ErrorMessage = "物料编号长度不能超过30个字符")]
        public string MaterialNumber { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        [Required(ErrorMessage = "物料名称不能为空")]
        [StringLength(100, ErrorMessage = "物料名称长度不能超过100个字符")]
        public string MaterialName { get; set; }

        /// <summary>
        /// 规格型号
        /// </summary>
        [StringLength(100, ErrorMessage = "规格型号长度不能超过100个字符")]
        public string? SpecificationModel { get; set; }

        /// <summary>
        /// 单位【个、箱、件、套、台、米、条】
        /// </summary>
        [StringLength(20, ErrorMessage = "单位长度不能超过20个字符")]
        public string? Unit { get; set; }

        /// <summary>
        /// 物料类型
        /// </summary>
        public MaterialTypeEnum? MaterialType { get; set; }

        /// <summary>
        /// 物料属性 【自制、委外、外购、其他】
        /// </summary>
        [StringLength(20, ErrorMessage = "物料属性长度不能超过20个字符")]
        public string? MaterialProperty { get; set; }

        /// <summary>
        /// 物料分类Id
        /// </summary>
        [Required(ErrorMessage = "物料分类不能为空")]
        public Guid MaterialCategoryId { get; set; }

        /// <summary>
        /// 状态 【启用、禁用】
        /// </summary>
        [StringLength(10, ErrorMessage = "状态长度不能超过10个字符")]
        public string? Status { get; set; }

        /// <summary>
        /// 采购价格
        /// </summary>
        public decimal? PurchasePrice { get; set; }

        /// <summary>
        /// 销售价格
        /// </summary>
        public decimal? SalesPrice { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(500, ErrorMessage = "备注长度不能超过500个字符")]
        public string? Remarks { get; set; }
    }
} 