using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Models.Auth;
using DAV.Domain.ReadModel;

namespace DAV.Infrastructure.Persistence.Repositories
{
	public class RoleRepository : GenericRepository<Role>, IRoleRepository
	{
		private readonly DaVDbContext _context;

		public RoleRepository(DaVDbContext context) : base(context)
		{
			_context = context;
		}

		public async Task<Page<RoleReadModel>> GetPageable(Pageable pageable)
		{
			var roles = await _context.Roles
				.ToListAsync();
			var list = roles.Select(r => new RoleReadModel
			{
				Name = r.Name,
				Category = r.Category,
				RoleId = r.RoleId,
			})
			.ToList();

			return list.UsePageable(pageable);
		}

		public async Task<List<RoleReadModel>> GetAllRolesAsReadModel()
		{
			try
			{
				var result = await _context.Roles
			 //.Include(a => a.Users)
			 .Select(u => new RoleReadModel
			 {
				 RoleId = u.RoleId,
				 Name = u.Name,
				 Category = u.Category,

			 }).ToListAsync();
				return result;
			}
			catch (Exception)
			{
				throw;
			}
		}
		public async Task<List<Role>> GetAllRoles()
		{
			try
			{
				var result = await _context.Roles
				 .Include(a => a.Users)
				 .ToListAsync();
				return result;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public async Task<Role> GetRoleById(string id)
		{
			var role = await _context.Roles
				.Include(r => r.Users)
				.FirstOrDefaultAsync(r => r.RoleId == id);
			return role!;
		}
		public async Task<Role> GetRoleByName(string name)
		{
			var u = await _context.Roles
				.Where(a => a.Name == name)
				.Include(a => a.Users)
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
			return u!;
		}
	}
}
