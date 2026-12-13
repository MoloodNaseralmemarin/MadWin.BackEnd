using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Advices
{
    /// <summary>
    /// The response returned by the payment gateway for a transaction attempt.
    /// </summary>
    [Table("Advices", Schema = "Payment")]
    public class Advice : BaseEntity
    {
        #region Properties

        [Display(Name = "وضعیت")]
        [MaxLength(50)]
        public string Status { get; set; }

        [Display(Name = "شناسه بازگشتی درگاه")]
        [MaxLength(100)]
        public string ReturnId { get; set; }

        [Display(Name = "پیام")]
        [MaxLength(1000)]
        public string Message { get; set; }

        #endregion
    }
}
