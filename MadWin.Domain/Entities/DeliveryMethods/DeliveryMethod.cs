using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Factors;
using MadWin.Domain.Entities.Orders;
using MadWin.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.DeliveryMethods
{
    /// <summary>
    /// A postal/delivery option with its shipping cost.
    /// </summary>
    [Table("DeliveryMethods", Schema = "Delivery")]
    public class DeliveryMethod : BaseEntity
    {
        #region Properties

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = ErrorMessage.Required)]
        [MaxLength(200, ErrorMessage = ErrorMessage.MaxLength)]
        public string Name { get; set; }

        /// <summary>هزینه ارسال (به ریال).</summary>
        [Display(Name = "هزینه ارسال")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal Cost { get; set; }

        [Display(Name = "فعال / غیرفعال")]
        public bool IsActive { get; set; }

        #endregion

        #region Relationships

        public virtual List<Factor> Factors { get; set; } = new List<Factor>();

        public virtual List<Order> Orders { get; set; } = new List<Order>();

        #endregion
    }
}
