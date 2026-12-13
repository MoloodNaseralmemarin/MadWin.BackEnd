using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Factors;
using MadWin.Domain.Entities.Orders;
using System.ComponentModel.DataAnnotations;

namespace MadWin.Domain.Entities.Users
{
    /// <summary>
    /// A registered customer or staff member of the shop.
    /// </summary>
    public class User : BaseEntity
    {
        #region Properties

        [Display(Name = "نام")]
        [Required(ErrorMessage = "لطفاً نام را وارد کنید.")]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "لطفاً نام خانوادگی را وارد کنید.")]
        [MaxLength(150)]
        public string LastName { get; set; }

        [Display(Name = "شماره همراه")]
        [Required(ErrorMessage = "لطفاً شماره همراه را وارد کنید.")]
        [MaxLength(20)]
        public string CellPhone { get; set; }

        [Display(Name = "شماره ثابت")]
        [MaxLength(20)]
        public string TelPhone { get; set; } = string.Empty;

        [Display(Name = "نام کاربری")]
        [MaxLength(100)]
        public string? UserName { get; set; }

        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "لطفاً کلمه عبور را وارد کنید.")]
        [MaxLength(300)]
        public string Password { get; set; }

        [Display(Name = "آدرس پستی")]
        [MaxLength(1000)]
        public string Address { get; set; }

        #endregion

        #region Relationships

        public virtual List<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public virtual List<Factor> Factors { get; set; } = new List<Factor>();
        public virtual List<Order> Orders { get; set; } = new List<Order>();
        public virtual List<LoginHistory> LoginHistories { get; set; } = new List<LoginHistory>();

        #endregion
    }
}
