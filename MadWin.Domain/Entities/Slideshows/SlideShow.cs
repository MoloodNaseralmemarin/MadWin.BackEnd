using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Slideshows
{
    /// <summary>
    /// A homepage slideshow banner with optional link and display window.
    /// </summary>
    [Table("SlideShows", Schema = "Core")]
    public class SlideShow : BaseEntity
    {
        #region Properties

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "لطفاً عنوان را وارد کنید.")]
        [MaxLength(200)]
        public string Title { get; set; }

        [Display(Name = "متن جایگزین")]
        [MaxLength(300)]
        public string Alt { get; set; }

        [Display(Name = "تصویر اسلاید")]
        [Required(ErrorMessage = "تصویر اسلاید را وارد کنید.")]
        [MaxLength(300)]
        public string FileName { get; set; }

        [Display(Name = "مسیر تصویر")]
        [MaxLength(500)]
        public string Path { get; set; }

        [Display(Name = "لینک")]
        [MaxLength(500)]
        public string Link { get; set; }

        [Display(Name = "تاریخ شروع نمایش")]
        public DateTime? StartShowDateTime { get; set; }

        [Display(Name = "تاریخ پایان نمایش")]
        public DateTime? EndShowDateTime { get; set; }

        [Display(Name = "ترتیب نمایش")]
        [Range(0, int.MaxValue, ErrorMessage = "ترتیب نمایش نمی‌تواند منفی باشد.")]
        public int Sort { get; set; }

        [Display(Name = "فعال / غیرفعال")]
        public bool IsActive { get; set; }

        #endregion
    }
}
