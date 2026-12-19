using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Orders;
using MadWin.Domain.Enums;

namespace MadWin.Domain.Entities.Products
{
    [Table("Categories", Schema = "Production")]
    public class Category : BaseEntity
    {
        #region Properties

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

        [Required]
        [MaxLength(250)]
        [Display(Name = "اسلاگ")]
        public string Slug { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; }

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
