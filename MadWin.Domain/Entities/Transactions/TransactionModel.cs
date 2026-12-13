using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Transactions
{
    /// <summary>
    /// The raw bank-gateway response record for one payment attempt.
    /// </summary>
    [Table("Transactions", Schema = "Payment")]
    public class TransactionModel : BaseEntity
    {
        #region Properties

        [Display(Name = "شناسه ترمینال")]
        [MaxLength(100)]
        public string TerminalId { get; set; }

        [Display(Name = "شناسه فاکتور")]
        public long InvoiceId { get; set; }

        /// <summary>مبلغ تراکنش (به ریال).</summary>
        [Display(Name = "مبلغ")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal Amount { get; set; }

        [Display(Name = "شماره کارت")]
        [MaxLength(30)]
        public string CardNumber { get; set; }

        [Display(Name = "پیلود")]
        [MaxLength(2000)]
        public string Payload { get; set; }

        [Display(Name = "شماره مرجع")]
        [MaxLength(100)]
        public string Rrn { get; set; }

        [Display(Name = "شماره پیگیری")]
        [MaxLength(100)]
        public string TraceNumber { get; set; }

        [Display(Name = "رسید دیجیتال")]
        [MaxLength(2000)]
        public string DigitalReceipt { get; set; }

        [Display(Name = "تاریخ پرداخت")]
        [MaxLength(50)]
        public string DatePaid { get; set; }

        [Display(Name = "کد پاسخ")]
        [MaxLength(10)]
        public string RespCode { get; set; }

        [Display(Name = "پیام پاسخ")]
        [MaxLength(500)]
        public string RespMsg { get; set; }

        [Display(Name = "بانک صادرکننده")]
        [MaxLength(100)]
        public string IssuerBank { get; set; }

        #endregion
    }
}
