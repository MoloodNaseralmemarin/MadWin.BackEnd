using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Products
{
    /// <summary>
    /// Tracks the products a user is interested in / has favourited.
    /// </summary>
    [Table("UserProducts", Schema = "Production")]
    public class UserProduct : BaseEntity
    {
        #region Properties

        public Guid UserId { get; set; }

        public Guid ProductId { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        #endregion
    }
}
