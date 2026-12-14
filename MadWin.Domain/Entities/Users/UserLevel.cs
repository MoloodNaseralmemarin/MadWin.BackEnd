using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Users
{
    /// <summary>
    /// A customer loyalty level with its discount percentage.
    /// </summary>
    [Table("UserLevels", Schema = "Users")]
    public class UserLevel : BaseEntity
    {
        #region Properties

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "لطفاً عنوان را وارد کنید.")]
        [MaxLength(200)]
        public string Title { get; set; }

        [Display(Name = "درصد")]
        [Required(ErrorMessage = "لطفاً درصدمر وارد کنید.")]
        [Range(0, 100, ErrorMessage = "درصد باید بین ۰ تا ۱۰۰ باشد.")]
        public int LevelPercent { get; set; }

        #endregion
    }
}
