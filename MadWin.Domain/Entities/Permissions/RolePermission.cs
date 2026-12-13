using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Permissions
{
    /// <summary>
    /// Join table between <see cref="Role"/> and <see cref="Permission"/>.
    /// </summary>
    [Table("RolePermissions", Schema = "Users")]
    public class RolePermission : BaseEntity
    {
        #region Properties

        public Guid RoleId { get; set; }

        public Guid PermissionId { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(RoleId))]
        public virtual Role Role { get; set; }

        [ForeignKey(nameof(PermissionId))]
        public virtual Permission Permission { get; set; }

        #endregion
    }
}
