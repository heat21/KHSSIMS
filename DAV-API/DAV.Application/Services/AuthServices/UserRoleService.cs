using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.Auth;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.Auth;

namespace DAV.Application.Services.AuthServices
{
	public class UserRoleService : IUserRoleService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUserRoleRepository _repository;

		public UserRoleService(IUnitOfWork unitOfWork, IMapper mapper, IUserRoleRepository repository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_repository = repository;
		}

		
		public async Task<List<UserRole>> GetAll()
		{
			var result = await _repository.GetAll();

			return result!;
		}
		public async Task<List<UserRole>> GetAllByUserId(string userId)
		{
			var result = await _repository.GetAllByUserId(userId);

			return result!;
		}
		public async Task<List<UserRole>> GetAllByUserName(string userName)
		{
			var result = await _repository.GetAllByUserName(userName);

			return result!;
		}
		public async Task<List<UserRole>> GetAllByRoleId(string roleId)
		{
			var result = await _repository.GetAllByRoleId(roleId);

			return result!;
		}
		public async Task<List<UserRole>> GetAllByRoleId(string[] roleIds)
		{
			var result = await _repository.GetAllByRoleId(roleIds);

			return result!;
		}
		
		public async Task<ResultMessageDto> Create(UserRole dto)
		{

			var result = await _repository.CreateAsync(dto);
			if (result)
			{
				return new ResultMessageDto() { Message = "User Role created successfully" };
			}
			else
				throw new Exception(message: "Error: User role not created");
		}
		public async Task<ResultMessageDto> Create(List<UserRole> dto)
		{

			var result = await _repository.CreateAsync(dto);
			if (result)
			{
				return new ResultMessageDto() { Message = "User Roles created successfully" };
			}
			else
				throw new Exception(message: "Error: User roles not created");
		}
		
		public async Task<ResultMessageDto> RemoveRolesByUserId(string userId)
		{
			var userRoles = await _repository.GetAllByUserId(userId);
			if (userRoles != null)
			{
				await _repository.DeleteAllAsync(userRoles);
				return new ResultMessageDto() { Message = "Roles deleted successfully " };
			}
			else
				throw new Exception("Not Found!");
		}
		public async Task<ResultMessageDto> RemoveRolesByUserName(string userName)
		{
			var userRoles = await _repository.GetAllByUserName(userName);
			if (userRoles != null)
			{
				await _repository.DeleteAllAsync(userRoles);
				return new ResultMessageDto() { Message = "Roles deleted successfully " };
			}
			else
				throw new Exception("Not Found!");
		}

		public async Task<ResultMessageDto> RemoveUsersByRoleId(string roleId)
		{
			var userRoles = await _repository.GetAllByRoleId(roleId);
			if (userRoles != null)
			{
				await _repository.DeleteAllAsync(userRoles);
				return new ResultMessageDto() { Message = "User Roles deleted successfully " };
			}
			else
				throw new Exception("Not Found!");
		}
		public async Task<ResultMessageDto> RemoveUsersByRoleName(string userName)
		{
			var userRoles = await _repository.GetAllByRoleId(userName);
			if (userRoles != null)
			{
				await _repository.DeleteAllAsync(userRoles);
				return new ResultMessageDto() { Message = "Roles deleted successfully " };
			}
			else
				throw new Exception("Not Found!");
		}
	}
}
