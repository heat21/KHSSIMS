using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.Auth;
using DAV.Domain.ReadModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.Auth
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> GetUserById(string id);
        Task<Page<UserReadModel>> GetAllUsersPageable(Pageable pageable);
        Task<List<UserReadModel>> GetAllUsers();
        Task<User> GetUserByUsername(string username);
    }
}
