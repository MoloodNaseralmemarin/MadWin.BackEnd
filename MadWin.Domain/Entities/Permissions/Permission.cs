using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Permissions
{
    /// <summary>
    /// A permission node; <see cref="ParentId"/> builds the permission tree.
    /// </summary>
    [Table("Permissions", Schema = "Users")]
    public class Permission : BaseEntity
    {
        #region Properties

        [Display(Name = "عنوان دسترسی")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی‌تواند بیشتر از {1} کاراکتر باشد.")]
        public string PermissionTitle { get; set; }

        [Display(Name = "دسته والد")]
        public Guid? ParentId { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(ParentId))]
        public virtual List<Permission> Children { get; set; } = new List<Permission>();

        public virtual List<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

        #endregion
    }
}
