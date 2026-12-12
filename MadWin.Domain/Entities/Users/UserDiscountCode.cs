using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Discounts;
using MadWin.Domain.Entities.Factors;
using MadWin.Domain.Entities.Orders;

namespace MadWin.Domain.Entities.Users
{
   public class UserDiscountCode : BaseEntity
    {
        public UserDiscountCode()
        {

        }
        public int UserId { get; set; }

        public int? OrderId {  get; set; }
        public int? FactorId { get; set; }
        public int DisCountId { get; set; }

        #region Relationship
        public User User { get; set; }

        public Factor Factor { get; set; }
        public Order Order { get; set; }
        public Discount Discount { get; set; }
        #endregion

    }
}
