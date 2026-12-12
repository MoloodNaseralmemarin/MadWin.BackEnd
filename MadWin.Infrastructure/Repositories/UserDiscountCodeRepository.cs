using MadWin.Domain.Entities.Users;
using MadWin.Domain.Interfaces;
using MadWin.Infrastructure.Context;

namespace MadWin.Infrastructure.Repositories
{
    public class UserDiscountCodeRepository:GenericRepository<UserDiscountCode>, IUserDiscountCodeRepository
    {
        private readonly MadWinDBContext _context;
        public UserDiscountCodeRepository(MadWinDBContext context) : base(context)
        {
            _context = context;
        }
    }
}
