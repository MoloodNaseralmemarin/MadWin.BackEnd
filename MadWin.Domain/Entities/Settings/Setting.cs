using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Settings
{
    /// <summary>
    /// Site-wide settings (single row table, key/value-free form).
    /// </summary>
    [Table("Settings", Schema = "Core")]
    public class Setting : BaseEntity
    {
        #region Properties

        [Display(Name = "ایمیل")]
        [MaxLength(200)]
        [EmailAddress(ErrorMessage = "ایمیل معتبر نیست.")]
        public string Email { get; set; }

        [Display(Name = "شماره همراه")]
        [MaxLength(20)]
        public string CellPhone { get; set; }

        [Display(Name = "شماره همراه ۲")]
        [MaxLength(20)]
        public string CellPhone2 { get; set; }

        [Display(Name = "شماره ثابت")]
        [MaxLength(20)]
        public string TelPhone { get; set; }

        [Display(Name = "شماره ثابت ۲")]
        [MaxLength(20)]
        public string TelPhone2 { get; set; }

        [Display(Name = "نام لوگو")]
        [MaxLength(300)]
        public string LogoImageName { get; set; }

        [Display(Name = "آدرس")]
        [MaxLength(1000)]
        public string Address { get; set; }

        [Display(Name = "کپی‌رایت")]
        [MaxLength(300)]
        public string Copyright { get; set; }

        [Display(Name = "عنوان سایت (فارسی)")]
        [MaxLength(200)]
        public string SiteTitleFa { get; set; }

        [Display(Name = "عنوان سایت (انگلیسی)")]
        [MaxLength(200)]
        public string SiteTitleEn { get; set; }

        [Display(Name = "توضیحات سایت")]
        [MaxLength(2000)]
        public string SiteDescription { get; set; }

        [Display(Name = "کلمات کلیدی سایت")]
        [MaxLength(500)]
        public string SiteKeywords { get; set; }

        [Display(Name = "آیکون سایت")]
        [MaxLength(300)]
        public string SiteFavIcon { get; set; }

        [Display(Name = "فقط نمایش نظرات تأییدشده")]
        public bool OnlyShowConfirmedComment { get; set; }

        #endregion
    }
}
