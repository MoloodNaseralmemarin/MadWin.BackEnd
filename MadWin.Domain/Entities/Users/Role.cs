using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Users
{
    /// <summary>
    /// A role (customer, admin, operator, ...) that can be granted to users.
    /// </summary>
    [Table("Roles", Schema = "Users")]
    public class Role : BaseEntity
    {
        #region Properties

        [Display(Name = "عنوان نقش")]
        [Required(ErrorMessage = "لطفاً عنوان نقش را وارد کنید.")]
        [MaxLength(200)]
        public string RoleTitle { get; set; }

        #endregion

        #region Relationships

        public virtual List<UserRole> UserRoles { get; set; } = new List<UserRole>();

        #endregion
    }
}
