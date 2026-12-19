using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MadWin.Domain.Entities.Common;

namespace MadWin.Domain.Entities.Products
{
    /// <summary>
    /// رنگ قابل انتخاب برای محصول. هر محصول می‌تواند حداکثر دو رنگ داشته باشد.
    /// </summary>
    [Table("Colors", Schema = "Production")]
    public class Color : BaseEntity
    {
        #region Properties

        [Required]
        [MaxLength(100)]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        /// <summary>کد HEX رنگ، مثال: #FFFFFF.</summary>
        [Required]
        [MaxLength(20)]
        [Display(Name = "کد رنگ")]
        public string HexCode { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; }

        [Display(Name = "فعال / غیرفعال")]
        public bool IsActive { get; set; }

        #endregion

        #region Relationships

        public List<ProductColor> ProductColors { get; set; } = new List<ProductColor>();

        #endregion
    }
}
