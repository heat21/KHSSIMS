using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.Auth;
using DAV.Domain.ReadModel;

namespace DAV.Application.Services.AuthServices
{
    public interface IUserRoleService
	{
        Task<List<UserRole>> GetAll();
        Task<List<UserRole>> GetAllByUserId(string userId);
        Task<List<UserRole>> GetAllByUserName(string userName);
        Task<List<UserRole>> GetAllByRoleId(string roleId);
        Task<List<UserRole>> GetAllByRoleId(string[] roleIds);
        Task<ResultMessageDto> Create(UserRole userRole);
        Task<ResultMessageDto> Create(List<UserRole> userRoles);
        Task<ResultMessageDto> RemoveRolesByUserId(string userId);
        Task<ResultMessageDto> RemoveRolesByUserName(string userName);

		Task<ResultMessageDto> RemoveUsersByRoleId(string userId);
		Task<ResultMessageDto> RemoveUsersByRoleName(string userName);
	}
}
