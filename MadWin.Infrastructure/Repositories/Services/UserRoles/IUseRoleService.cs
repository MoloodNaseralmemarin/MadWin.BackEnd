using System;
using System.Collections.Generic;
using System.Text;
using MadWin.Domain.Entities.Users;

namespace MadWin.Infrastructure.Repositories.Services.UserRoles
{
     public interface IUseRoleService
    {
        int AddUseRole(UserRole userRole);
    }
}
