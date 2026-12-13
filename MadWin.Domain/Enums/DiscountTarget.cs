namespace MadWin.Domain.Enums
{
    /// <summary>
    /// Determines which kind of order a discount code can be applied to.
    /// </summary>
    public enum DiscountTarget
    {
        /// <summary>سفارش با اندازه دلخواه (پرده دوخته‌شده با اندازه مشتری).</summary>
        CustomOrder = 1,

        /// <summary>سفارش پرده آماده / محصول.</summary>
        ReadyOrder = 2,

        /// <summary>هر دو نوع سفارش.</summary>
        Both = 3
    }
}
