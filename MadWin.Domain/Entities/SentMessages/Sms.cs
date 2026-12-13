using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.SentMessages
{
    /// <summary>
    /// An SMS sent to a customer (order/factor notification, ...).
    /// </summary>
    [Table("Sms", Schema = "Messaging")]
    public class Sms : BaseEntity
    {
        #region Properties

        [Display(Name = "شماره موبایل")]
        [Required(ErrorMessage = "لطفاً شماره موبایل را وارد کنید.")]
        [MaxLength(20)]
        public string PhoneNumber { get; set; }

        [Display(Name = "تعداد پیامک")]
        [Range(1, int.MaxValue, ErrorMessage = "تعداد پیامک باید حداقل ۱ باشد.")]
        public int SmsCount { get; set; } = 2;

        [Display(Name = "متن پیام")]
        [MaxLength(2000)]
        public string Message { get; set; }

        [Display(Name = "گیرنده")]
        [MaxLength(200)]
        public string Contact { get; set; }

        [Display(Name = "سفارش")]
        public Guid? OrderId { get; set; }

        [Display(Name = "فاکتور")]
        public Guid? FactorId { get; set; }

        /// <summary>Sent, Failed, Error, ...</summary>
        [Display(Name = "وضعیت")]
        [MaxLength(50)]
        public string Status { get; set; }

        [Display(Name = "قالب پیام")]
        [MaxLength(200)]
        public string Template { get; set; }

        #endregion
    }
}
