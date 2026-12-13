using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Orders;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MadWin.Domain.Entities.CurtainComponents
{
    /// <summary>
    /// One priced line of a custom curtain order: a <see cref="CurtainComponent"/>
    /// snapshot with its unit price, quantity and final cost.
    /// </summary>
    [Table("CurtainComponentDetails", Schema = "Catalog")]
    public class CurtainComponentDetail : BaseEntity
    {
        #region Properties

        [Display(Name = "سفارش")]
        public Guid OrderId { get; set; }

        [Display(Name = "جزء پرده")]
        public Guid CurtainComponentId { get; set; }

        /// <summary>قیمت واحد در زمان ثبت سفارش.</summary>
        [Display(Name = "قیمت واحد")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "تعداد")]
        [Range(1, int.MaxValue, ErrorMessage = "تعداد باید حداقل ۱ باشد.")]
        public int Count { get; set; }

        /// <summary>قیمت واحد × تعداد.</summary>
        [Display(Name = "قیمت کل")]
        [Column(TypeName = "decimal(18, 0)")]
        public decimal FinalPrice { get; set; }

        #endregion

        #region Relationships

        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; }

        [ForeignKey(nameof(CurtainComponentId))]
        public CurtainComponent CurtainComponent { get; set; }

        #endregion
    }
}
