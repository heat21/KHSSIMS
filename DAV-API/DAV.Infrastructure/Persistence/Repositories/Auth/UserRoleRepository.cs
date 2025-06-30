using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories.Auth;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.Auth;
namespace DAV.Infrastructure.Persistence.Repositories.Auth
{
    public class UserRoleRepository : GenericRepository<UserRole>, IUserRoleRepository
    {
        private readonly DaVDbContext _context;
        public UserRoleRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        
        public async Task<List<UserRole>> GetAll()
        {
            try
            {
                var result = await _context.UserRoles
                    .AsNoTracking()
					.Include(ur => ur.User)
					.Include(ur => ur.Role)
                    .ToListAsync();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }  
        public async Task<List<UserRole>> GetAllByUserId(string userId)
        {
            try
            {
                var result = await _context.UserRoles
                    //.AsNoTracking()
					.Include(ur => ur.User)
					.Include(ur => ur.Role)
					.Where(ur => ur.UserId == userId)
                    .ToListAsync();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        } 
        public async Task<List<UserRole>> GetAllByUserName(string userName)
        {
            try
            {
                var result = await _context.UserRoles
                    //.AsNoTracking()
                    .Include(ur => ur.User)
                    .Include(ur => ur.Role)
                    .Where(ur => ur.User!.UserName == userName)
                    .ToListAsync();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<UserRole>> GetAllByRoleId(string roleId)
        {
            try
            {
                var result = await _context.UserRoles
                    //.AsNoTracking()
					.Include(ur => ur.User)
					.Include(ur => ur.Role)
					.Where(ur => ur.RoleId == roleId)
                    .ToListAsync();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        } 
        public async Task<List<UserRole>> GetAllByRoleId(string[] roleIds)
        {
            try
            {
                var result = await _context.UserRoles
                    //.AsNoTracking()
					.Include(ur => ur.User)
					.Include(ur => ur.Role)
					.Where(ur => roleIds.Contains( ur.RoleId))
                    .ToListAsync();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
		public async Task<List<UserRole>> GetAllByRoleName(string roleName)
		{
			try
			{
				var result = await _context.UserRoles
                    //.AsNoTracking()
					.Include(ur => ur.User)
					.Include(ur => ur.Role)
					.Where(ur => ur.Role!.Name == roleName)
					.ToListAsync();
				return result;
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
	}
}