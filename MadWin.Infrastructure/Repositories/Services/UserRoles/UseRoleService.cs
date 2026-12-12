

using MadWin.Infrastructure.Context;
using MadWin.Domain.Entities.Users;

namespace MadWin.Infrastructure.Repositories.Services.UserRoles
{
    public class UseRoleService : IUseRoleService
    {
        private readonly MadWinDBContext _context;

        public UseRoleService(MadWinDBContext context)
        {
            _context = context;
        }
        public int AddUseRole(UserRole userRole)
        {
            _context.UserRoles.Add(userRole);
            _context.SaveChanges();
            return userRole.userRoleId;
        }
    }
}
