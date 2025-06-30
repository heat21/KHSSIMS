using DAV.Infrastructure.Persistence;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Domain.Models;
using DAV.Domain.Repositories.Auth;

namespace DAV.Infrastructure.Persistence.Repositories.Auth
{
    public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
    {
        private readonly DaVDbContext _context;
        public RefreshTokenRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
