using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Orders;
using MadWin.Domain.Enums;

namespace MadWin.Domain.Entities.Products
{
    /// <summary>
    /// Self-referencing category tree. <see cref="Kind"/> separates ready-made
    /// curtain categories from custom-made curtain categories.
    /// </summary>
    [Table("Categories", Schema = "Production")]
    public class Category : BaseEntity
    {
        #region Properties

        /// <summary>
        /// READY: finished curtains with fixed sizes. CUSTOM: made-to-measure curtains.
        /// ACCESSORY: curtain supplies.
        /// </summary>
        [Required]
        [Display(Name = "نوع دسته")]
        public CategoryKind Kind { get; set; }

        [Display(Name = "دسته والد")]
        public Guid? ParentId { get; set; }

        [Required]
        [MaxLength(200)]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        [MaxLength(200)]
        [Display(Name = "عنوان لاتین")]
        public string? LatinTitle { get; set; }

        [Display(Name = "فعال / غیرفعال")]
        public bool IsActive { get; set; }

        [Display(Name = "نمایش در منو")]
        public bool ShowInMenu { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(ParentId))]
        public Category? Parent { get; set; }

        public List<Category> Children { get; set; } = new List<Category>();

        [InverseProperty(nameof(Product.Category))]
        public List<Product> Products { get; set; } = new List<Product>();

        [InverseProperty(nameof(Order.Category))]
        public List<Order> OrdersAsCategory { get; set; } = new List<Order>();

        [InverseProperty(nameof(Order.SubCategory))]
        public List<Order> OrdersAsSubCategory { get; set; } = new List<Order>();

        #endregion
    }
}
