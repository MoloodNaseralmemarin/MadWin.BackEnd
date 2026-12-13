using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Products
{
    /// <summary>
    /// One image of a product gallery.
    /// </summary>
    [Table("ProductGalleries", Schema = "Production")]
    public class ProductGallery : BaseEntity
    {
        #region Properties

        [Display(Name = "محصول")]
        public Guid ProductId { get; set; }

        [Display(Name = "تصویر محصول")]
        [Required(ErrorMessage = "نام فایل تصویر را وارد کنید.")]
        [MaxLength(300)]
        public string FileName { get; set; }

        [Display(Name = "عنوان عکس")]
        [MaxLength(200)]
        public string Title { get; set; }

        [Display(Name = "متن جایگزین")]
        [MaxLength(300)]
        public string Alt { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        #endregion
    }
}
