using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.Orders
{
    /// <summary>
    /// One width segment of a custom curtain order (when the total width is
    /// split into several parts).
    /// </summary>
    [Table("OrderWidthParts", Schema = "Orders")]
    public class OrderWidthPart : BaseEntity
    {
        [Display(Name = "عرض تکه")]
        [Range(1, int.MaxValue, ErrorMessage = "عرض تکه باید حداقل ۱ باشد.")]
        public int WidthValue { get; set; }

        [Display(Name = "سفارش")]
        public Guid OrderId { get; set; }

        #region Relationships

        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; }

        #endregion
    }
}
