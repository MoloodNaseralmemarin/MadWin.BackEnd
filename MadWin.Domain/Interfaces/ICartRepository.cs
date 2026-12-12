using MadWin.Domain.Entities.CartItems;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadWin.Domain.Interfaces
{
    public interface ICartRepository
    {
        List<CartItem> GetCart(ISession session);
        void SaveCart(ISession session, List<CartItem> cart);
    }
}
