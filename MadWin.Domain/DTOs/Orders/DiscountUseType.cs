using System;
using System.Collections.Generic;
using System.Text;

namespace MadWin.Domain.DTOs.Orders
{
    public enum DiscountUseType
    {
        Success ,
        ExpirationDate,
        NotFound,
        Finished,
        UserUsed
    }
}
