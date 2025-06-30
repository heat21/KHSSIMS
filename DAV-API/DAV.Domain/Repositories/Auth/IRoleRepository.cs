using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Auth;
using DAV.Domain.ReadModel;
using Microsoft.EntityFrameworkCore;

namespace DAV.Domain.Repositories
{
	public interface IRoleRepository : IGenericRepository<Role>
	{
		Task<Page<RoleReadModel>> GetPageable(Pageable pageable);
		public Task<List<RoleReadModel>> GetAllRolesAsReadModel();
		public Task<List<Role>> GetAllRoles();
		Task<Role> GetRoleById(string id);
		Task<Role> GetRoleByName(string name);
	}
}
