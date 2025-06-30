using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.Auth;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories.Auth;

namespace DAV.Application.Services.AuthServices
{
	public class UserService : IUserService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUserRepository _repository;
		private readonly IUserRoleService _userRoleService;

		public UserService(IUnitOfWork unitOfWork, IMapper mapper, IUserRepository repository, IUserRoleService userRoleService)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_repository = repository;
			_userRoleService = userRoleService;
		}

		public async Task<ApiItemResponse<UserReadModel>> GetAll(Pageable pageable)
		{
			try
			{
				var result = await _repository.GetAllUsersPageable(pageable);

				var apiItemResponse = new ApiItemResponse<UserReadModel>
				{
					Data = result.Content,

					Meta = new Meta
					{
						Pagination = _mapper.Map<Pagination>(result)
					}
				};

				return apiItemResponse;
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
		public async Task<List<UserReadModel>> GetAllRaw()
		{
			var result = await _repository.GetAllUsers();

			return result;
		}
		public async Task<UserReadModel> GetByUserName(string username)
		{
			var result = await _repository.GetUserByUsername(username);
			if(result is null)
			{
				return new UserReadModel { UserId = string.Empty,UserName = username };
			}
			var userRoles = await _userRoleService.GetAllByUserName(username);
			var userReadVm = 
			new UserReadModel
			{
				UserId = result.UserId,
				CreatedBy = result.CreatedBy,
				CreatedDate = result.CreatedDate,
				Email = result.Email,
				FirstName = result.FirstName,
				MiddleName = result.MiddleName,
				LastName = result.LastName,
				IsLocked = result.IsLocked,
				PhoneNumber = result.PhoneNumber,
				UserName = result.UserName,
			};
            foreach (var userRole in userRoles)
            {
				userReadVm.Permissions!.Add(userRole!.Role!.Name);
            }
			return userReadVm;
            //return _mapper.Map<UserReadModel>(result);
        }

		public async Task<ResultMessageDto> Create(UserRegisterDto dto)
		{
			var isUser = await _repository.GetUserByUsername(dto.UserName);
			if (isUser != null)
				throw new Exception(message: "Error: User Name is taken");

			var user = _mapper.Map<User>(dto);
			user.CreatedBy = "";
			user.ModifiedBy = "";
			user.CreatedDate = DateTime.Now;
			user.ModifiedDate = DateTime.Now;
			user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
			user.UserName = dto.UserName;
			var result = await _repository.CreateAsync(user);

			if (result)
			{
				var roleAssignments =
				dto.RoleAssignments!
					.Where(r => r.IsAssigned)
					.Select(r => new UserRole
					{
						UserId = user.UserId,
						RoleId = r.RoleId!
					})
					.ToList();
				await _userRoleService.Create(roleAssignments!);
				return new ResultMessageDto() { Message = "User created successfully" };
			}
			else
				throw new Exception(message: "Error: user not created");
		}

		public async Task<ResultMessageDto> Edit(UserEditDto dto)
		{
			var user = await _repository.GetUserByUsername(dto.UserName);
			if (user != null)
			{
				user.FirstName = dto.FirstName;
				user.MiddleName = dto.MiddleName;
				user.LastName = dto.LastName;
				user.PhoneNumber = dto.PhoneNumber;
				user.Email = dto.Email;
				user.ModifiedDate = DateTime.Now;
				//_mapper.Map(dto, user);
				await _repository.UpdateAsync(user);

				// remove previously assigned roles
				await _userRoleService.RemoveRolesByUserId(user.UserId);

				if(dto.RoleAssignments != null)
				{
					var roleAssignments =
					dto.RoleAssignments!
						.Where(r => r.IsAssigned)
						.Select(r => new UserRole
						{
							UserId = user.UserId,
							RoleId = r.RoleId!
						})
						.ToList();
						// assign the new roles
						await _userRoleService.Create(roleAssignments!);
				}
				

				return new ResultMessageDto() { Message = "User updated successfully" };
			}
			else
				throw new Exception(message: "Not Found!");
		}

		//public async Task<ResultMessageDto> Delete(string username)
		//{
		//	var user = await _repository.GetUserByUsername(username);
		//	if (user != null)
		//	{
		//		user.IsDeleted = true;
		//		await _repository.UpdateAsync(user);
		//		return new ResultMessageDto() { Message = "Item is deleted successfully " };
		//	}
		//	else
		//		throw new Exception("Not Found!");
		//}

		public async Task<ResultMessageDto> Lock(string username)
		{
			var acc = await _repository.GetUserByUsername(username);
			if (acc != null)
			{
				acc.IsLocked = true;
				await _repository.UpdateAsync(acc);
				return new ResultMessageDto() { Message = "User locked successfully" };
			}
			else
				throw new Exception("Not found");
		}
		public async Task<ResultMessageDto> Unlock(string username)
		{
			var acc = await _repository.GetUserByUsername(username);
			if (acc != null)
			{
				acc.IsLocked = false;
				await _repository.UpdateAsync(acc);
				return new ResultMessageDto() { Message = "User unlocked successfully" };
			}
			else
				throw new Exception("Not found");
		}

		public async Task<ResultMessageDto> ChangePassword(string username, string oldPass, string password)
		{
			var acc = await _repository.GetUserByUsername(username);
			if (acc != null)
			{
				bool verified = BCrypt.Net.BCrypt.Verify(oldPass, acc.Password);
				if (!verified)
					throw new Exception("Username or password not correct");

				acc.Password = BCrypt.Net.BCrypt.HashPassword(password);
				await _repository.UpdateAsync(acc);

				return new ResultMessageDto { Message = "Password has successfully changed" };
			}
			else
				throw new Exception("Not found!");
		}
		public async Task<ResultMessageDto> ResetPassword(string username, string newPass)
		{
			var acc = await _repository.GetUserByUsername(username);
			if (acc != null)
			{
				acc.Password = BCrypt.Net.BCrypt.HashPassword(newPass);
				await _repository.UpdateAsync(acc);

				return new ResultMessageDto { Message = "Password has successfully changed" };
			}
			else
				throw new Exception("Not found!");

		}

	}
}
