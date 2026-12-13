using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Users
{
    /// <summary>
    /// Join table between <see cref="User"/> and <see cref="Role"/>.
    /// </summary>
    [Table("UserRoles", Schema = "Users")]
    public class UserRole : BaseEntity
    {
        #region Properties

        public Guid UserId { get; set; }

        public Guid RoleId { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }

        [ForeignKey(nameof(RoleId))]
        public virtual Role Role { get; set; }

        #endregion
    }
}
