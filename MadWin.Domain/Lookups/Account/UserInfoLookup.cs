using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadWin.Domain.Lookups.Account
{
    public class UserInfoLookup
    {
        public int UserId { get; set; }
        public string UserName { get; set; }

        public string Password { get; set; }
    }
}
