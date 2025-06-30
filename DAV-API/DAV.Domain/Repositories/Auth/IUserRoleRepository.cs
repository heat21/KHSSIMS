using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.Auth;
using DAV.Domain.ReadModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.Auth
{
    public interface IUserRoleRepository : IGenericRepository<UserRole>
    {
        //Task<UserRole> GetById(string id);
        Task<List<UserRole>> GetAll();
        Task<List<UserRole>> GetAllByUserId(string userId);
        Task<List<UserRole>> GetAllByUserName(string userName);
        Task<List<UserRole>> GetAllByRoleId(string roleId);
        Task<List<UserRole>> GetAllByRoleId(string[] roleIds);
        Task<List<UserRole>> GetAllByRoleName(string roleName);
    }
}
