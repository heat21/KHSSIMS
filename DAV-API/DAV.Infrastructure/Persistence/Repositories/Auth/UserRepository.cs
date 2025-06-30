using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories.Auth;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.Auth;
namespace DAV.Infrastructure.Persistence.Repositories.Auth
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly DaVDbContext _context;
        public UserRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<Page<UserReadModel>> GetAllUsersPageable(Pageable pageable)
        {
            try
            {
                var result = await _context.Users
                    .Where(u => !u.IsDeleted)
             .Include(a => a.Roles)
             .Select(u => new UserReadModel
             {
                 UserId = u.UserId,
                 FirstName = u.FirstName,
                 MiddleName = u.MiddleName,
                 LastName = u.LastName,
                 Email = u.Email,
                 PhoneNumber = u.PhoneNumber,
                 UserName = u.UserName,
                 CreatedBy = u.CreatedBy,
                 CreatedDate = u.CreatedDate,
                 IsLocked = u.IsLocked,
                 Permissions = SetPermission(u.Roles)
             }).ToListAsync();
                return result.UsePageable(pageable);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<UserReadModel>> GetAllUsers()
        {
            try
            {
                var result = await _context.Users
                    .Where(u => !u.IsDeleted)
             .Include(a => a.Roles)
             .Select(u => new UserReadModel
             {
                 UserId = u.UserId,
                 FirstName = u.FirstName,
                 MiddleName = u.MiddleName,
                 LastName = u.LastName,
                 Email = u.Email,
                 PhoneNumber = u.PhoneNumber,
                 UserName = u.UserName,
                 CreatedBy = u.CreatedBy,
                 CreatedDate = u.CreatedDate,
                 IsLocked = u.IsLocked,
                 Permissions = SetPermission(u.Roles)
             }).ToListAsync();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private static List<string> SetPermission(ICollection<UserRole> userRoles)
        {
            var result = new List<string>();
            foreach (UserRole userRole in userRoles)
            {
                result.Add(userRole.Role?.Name);
            }
            return result;
        }
        public async Task<User> GetUserById(string id)
        {
            var user = await _context.Users
                .Where(u => u.UserId == id)
                .Include(ur => ur.Roles)
                .FirstOrDefaultAsync();
            return user;
        }
        public async Task<User> GetUserByUsername(string username)
        {
            var u = await _context.Users
                .Where(a => a.UserName == username)
                .Include(a => a.Roles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync();
            //if (u != null)
            //{
            //    return new UserReadModel
            //    {
            //        UserId = u.UserId,
            //        FirstName = u.FirstName,
            //        LastName = u.LastName,
            //        Email = u.Email,
            //        PhoneNumber = u.PhoneNumber,
            //        UserName = u.UserName,
            //        CreatedBy = u.CreatedBy,
            //        CreatedDate = u.CreatedDate,
            //        IsLocked = u.IsLocked,
            //        Permissions = SetPermission(u.Roles)
            //    };
            //}
            return u;
        }
    }
}