using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Users
{
    /// <summary>
    /// Records a user login attempt (for audit and security).
    /// </summary>
    [Table("LoginHistories", Schema = "Users")]
    public class LoginHistory : BaseEntity
    {
        #region Properties

        [Display(Name = "کاربر")]
        public Guid UserId { get; set; }

        [Display(Name = "آدرس صفحه")]
        [MaxLength(500)]
        public string Url { get; set; }

        [Display(Name = "شناسه کوکی")]
        [MaxLength(200)]
        public string CookieId { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        #endregion
    }
}
