using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Discounts;
using MadWin.Domain.Entities.Factors;
using MadWin.Domain.Entities.Orders;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Users
{
    /// <summary>
    /// Tracks which user used which discount code on which order/factor.
    /// </summary>
    [Table("UserDiscountCodes", Schema = "Users")]
    public class UserDiscountCode : BaseEntity
    {
        #region Properties

        public Guid UserId { get; set; }

        public Guid? OrderId { get; set; }

        public Guid? FactorId { get; set; }

        public Guid DiscountId { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        [ForeignKey(nameof(FactorId))]
        public Factor Factor { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; }

        [ForeignKey(nameof(DiscountId))]
        public Discount Discount { get; set; }

        #endregion
    }
}
