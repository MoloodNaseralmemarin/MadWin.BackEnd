namespace MadWin.Domain.Enums
{
    /// <summary>
    /// Separates ready-made curtains from custom-made curtain categories.
    /// </summary>
    public enum CategoryKind
    {
        /// <summary>دسته پرومنه/آماده (پرده‌های دوخته‌شده با سایز ثابت).</summary>
        Ready = 1,

        /// <summary>دسته سفارش‌دلخواه (پرده‌ای که با اندازه مشتری دوخته می‌شود).</summary>
        Custom = 2,

        /// <summary>ملزومات و اکسسوری پرده.</summary>
        Accessory = 3
    }
}
