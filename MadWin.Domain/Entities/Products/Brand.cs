using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MadWin.Domain.Entities.Common;

namespace MadWin.Domain.Entities.Products
{
    /// <summary>
    /// برند محصول (مثلاً نام تولیدکننده یا مجموعهٔ تجاری).
    /// </summary>
    [Table("Brands", Schema = "Production")]
    public class Brand : BaseEntity
    {
        #region Properties

        [Required]
        [MaxLength(200)]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        [MaxLength(200)]
        [Display(Name = "عنوان لاتین")]
        public string? LatinTitle { get; set; }

        /// <summary>نخ آدرس برند در فروشگاه (مثال: madwin-curtains).</summary>
        [Required]
        [MaxLength(250)]
        [Display(Name = "اسلاگ")]
        public string Slug { get; set; }

        [MaxLength(300)]
        [Display(Name = "لوگو")]
        public string? LogoFileName { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; }

        [Display(Name = "فعال / غیرفعال")]
        public bool IsActive { get; set; }

        #endregion

        #region Relationships

        public List<Product> Products { get; set; } = new List<Product>();

        #endregion
    }
}
