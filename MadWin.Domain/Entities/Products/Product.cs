using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Factors;
using MadWin.Domain.Entities.Properties;

namespace MadWin.Domain.Entities.Products
{
    /// <summary>
    /// A sellable item: a ready-made curtain, fabric, or accessory.
    /// </summary>
    [Table("Products", Schema = "Production")]
    public class Product : BaseEntity
    {
        #region Properties

        [Required]
        [Display(Name = "دسته‌بندی")]
        public Guid CategoryId { get; set; }

        [Required]
        [MaxLength(300)]
        [Display(Name = "عنوان ( حداقل سه کلمه)")]
        public string Title { get; set; }

        [MaxLength(500)]
        [Display(Name = "توضیح مختصر")]
        public string? ShortDescription { get; set; }

        [MaxLength(4000)]
        [Display(Name = "توضیح کامل")]
        public string? FullDescription { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 0)")]
        [Display(Name = "قیمت")]
        public decimal Price { get; set; }

        [MaxLength(300)]
        [Display(Name = "کلمه کلیدی")]
        public string? Tags { get; set; }

        [Display(Name = "موجود / ناموجود")]
        public bool IsAvailable { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }

        public List<ProductGallery> ProductGalleries { get; set; } = new List<ProductGallery>();

        public List<ProductProperty>? ProductProperties { get; set; }

        public List<PropertyTechnicalProduct>? PropertyTechnicalProducts { get; set; }

        public virtual List<FactorDetail>? FactorDetails { get; set; }

        #endregion
    }
}
