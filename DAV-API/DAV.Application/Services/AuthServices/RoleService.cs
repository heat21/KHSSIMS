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
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRoleRepository _repository;
        private readonly IUserRoleService _userRoleService;

        public RoleService(IUnitOfWork unitOfWork, IMapper mapper, IRoleRepository repository, IUserRoleService userRoleService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _repository = repository;
            _userRoleService = userRoleService;
        }

        public async Task<ApiItemResponse<RoleReadModel>> GetAll(Pageable pageable)
        {
            //try
            //{
            var result = await _repository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<RoleReadModel>
            {
                Data = result.Content,

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(result)
                }
            };

            return apiItemResponse;
            //}
            //catch (Exception ex)
            //{
            //	throw new Exception(ex.Message);
            //}
        }
        public async Task<List<RoleReadModel>> GetAllRaw()
        {
            var result = await _repository.GetAllRolesAsReadModel();

            return result;
        }
        public async Task<RoleReadModel> GetByName(string name)
        {
            var result = await _repository.GetRoleByName(name);
            return new RoleReadModel
            {
                Name = result.Name,
                Category = result.Category,
                RoleId = result.RoleId
            };
            //return _mapper.Map<RoleDto>(result);
        }

        public async Task<ResultMessageDto> Create(RoleEditDto dto)
        {
            var isUser = await _repository.GetRoleByName(dto.Name);
            if (isUser != null)
                throw new Exception(message: "Error: Role exists already");

            var user = _mapper.Map<Role>(dto);

            var result = await _repository.CreateAsync(user);

            if (result)
            {
                return new ResultMessageDto() { Message = "Role created successfully" };
            }
            else
                throw new Exception(message: "Error: role not created");
        }
        public async Task<ResultMessageDto> Seed()
        {
            var roles = new List<Role>
            {
					#region Global Operation
				new()
                {
                    Category = RoleCategoryConst.GlobalOperationRolesCategory,
                    Name = GlobalOperationRoles.GlobalOperation,
                },
                #endregion
				#region Vehicle Information
				new()
                {
                    Category = RoleCategoryConst.VehicleInformationRoleCategory,
                    Name = VehicleInformationRoles.VehicleInformation,
                },
				#endregion

				#region Vehicle Management
				new() {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.VehicleRegistration,
                },
                new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.OwnerRegistration,
                },
                new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.SpecialCaseVehicle,
                },
                new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.PlateNumberIssue,
                },
                new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.VehicleInspection,
                },
                new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.VehicleInspectionChecker,
                },
                new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.VehicleInspectionApprover,
                },
                new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.OwnereditName,
                },
                new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.AnnualVehicleInspection,
                },
                 new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.OwnereChange,
                }
                ,new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.OwnershipCertificate,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.VehicleInjunction,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.OwnershipTransfer,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.PriceEstimation,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.LetterService,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.VehicleReport,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.DocumentVerification,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.VehicleRegistrationEdit,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.OwnerEdit,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.PlateNumberIssuanceEdit,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.InspectionEdit,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.InspectorEdit,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.AnualInspectionEdit,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.OwnerShipCertificateEdit,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.InjunctionEdit,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.OwnerShipTransferEdit,
                },new()
                {
                    Category = RoleCategoryConst.VehicleManagementRoleCategory,
                    Name = VehicleManagementRoles.PriceIstimationEdit,
                },
				#endregion

				#region Garage Management
				new()
                {
                    Category = RoleCategoryConst.GarageManagementRoleCategory,
                    Name = GarageManagementRoles.GarageInstitution,
                },
                new()
                {
                    Category = RoleCategoryConst.GlobalRoleCategory,
                    Name = GarageManagementRoles.GMSSetting,
                },
                new()
                {
                    Category = RoleCategoryConst.GarageManagementRoleCategory,
                    Name = GarageManagementRoles.GarageTechnician,
                }
				#endregion
				#region License Management
				,new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.Applicant,
                },
                new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.TrainingCenter,
                },new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.License,
                },new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.LicenseEdit,
                },new() 
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.LicenseExpirationEdit,
                },new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.ApplicantEdit,
                },new() 
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.ExamScheduleEdit,
                },new()  
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.TrainingCenterEdit,
                },new()  
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.PracticalExamEdit,
                },new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.QuestionEdit,
                },new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.LicenseRenewalEdit,
                },new() 
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.AdditionalLicenseEdit,
                },new()  

                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseReportRoles.NewLicenseReport,
                },new()  
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.LicenseInjunctionEdit,
                },new()  
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseReportRoles.LincenseInjunctionReport,
                },new()  
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.ApplicantAddtionlaLicemseEdit,
                },new() 
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseReportRoles.NewLicenseRenewalReport,
                },new()  
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseReportRoles.LicensereportByLevel,
                },new() 
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseReportRoles.AllLicensereportBy,
                },new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.Exam,
                },
                new() 
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.ExamResult,
                },
                new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.Schedule,
                },
                new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.ExamStart,
                },    new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.ExamApproval,
                },
                new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = LicenseManagementRoles.Question,
                },  new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = ExamReportRoles.ExamReportByGender,
                },  new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = ExamReportRoles.ExamReportByTrainingCenter,
                },  new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = ExamReportRoles.ExamReportMonthly,
                },  new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = ExamReportRoles.ExamReportPassAndFail,
                },new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = ExamReportRoles.ExamReportExamFinish,
                },new()
                {
                    Category = RoleCategoryConst.LicenseManagementRoleCategory,
                    Name = ExamReportRoles.ExamReportExamNotFinish,
                },
				#endregion
				#region Traffic Management
				new()
                {
                    Category = RoleCategoryConst.TrafficManagementRoleCategory,
                    Name = TrafficManagementRoles.Incident,
                },
                new()
                {
                    Category = RoleCategoryConst.TrafficManagementRoleCategory,
                    Name = TrafficManagementRoles.Penality,
                },
                new()
                {
                    Category = RoleCategoryConst.TrafficManagementRoleCategory,
                    Name = TrafficManagementRoles.WantedDriver,
                },
                new()
                {
                    Category = RoleCategoryConst.TrafficManagementRoleCategory,
                    Name = TrafficManagementRoles.WantedVehicle,
                },
				#endregion

				#region Global
				new()
                {
                    Category = RoleCategoryConst.GlobalRoleCategory,
                    Name = GlobalRoles.Admin,
                },
                
                new()
                {
                    Category = RoleCategoryConst.GlobalRoleCategory,
                    Name = GlobalRoles.GlobalSetting,
                },
                new()
                {
                    Category = RoleCategoryConst.GlobalRoleCategory,
                    Name = GlobalRoles.VMSSetting,
                },
                new()
                {
                    Category = RoleCategoryConst.GlobalRoleCategory,
                    Name = GlobalRoles.LicenseSetting,
                },
                new()
                {
                    Category = RoleCategoryConst.GlobalRoleCategory,
                    Name = GlobalRoles.ExamSetting,
                },
                new()
                {
                    Category = RoleCategoryConst.GlobalRoleCategory,
                    Name = GlobalRoles.UserSetting,
                },
				#endregion

				#region Payment
				new()
                {
                    Category = RoleCategoryConst.PaymentRoleCategory,
                    Name = PaymentRoles.VehiclePayment,
                }
                ,new()
                {
                    Category = RoleCategoryConst.PaymentRoleCategory,
                    Name = PaymentRoles.DriverPayment,
                }
                ,new()
                {
                    Category = RoleCategoryConst.PaymentRoleCategory,
                    Name = PaymentRoles.LicensePayment,
                } ,new()
                {
                    Category = StudentManagmet.StudentBio,
                    Name = StudentManagmet.StudentBio,
                },
				#endregion
			};
            int addedRolesCount = 0;
            foreach (var role in roles)
            {
                var existingRole = await _repository.GetRoleByName(role.Name);
                if (existingRole == null)
                {
                    if (await _repository.CreateAsync(role))
                    {
                        addedRolesCount++;
                    };
                }
            }
            // TODO: need to be removed after list of valid roles is clearly known
            #region clean old roles - temp
            var validRoleNames = roles.Select(r => r.Name);
            var allExistingRoles = await _repository.GetAllRoles();
            var falseRoles = allExistingRoles
                .Where(r => !validRoleNames.Contains(r.Name))
                .ToList();
            foreach (var role in falseRoles)
            {
                var assignments = await _userRoleService.GetAllByRoleId(role.RoleId);
                await _userRoleService.RemoveUsersByRoleId(role.RoleId);
            }
            await _repository.DeleteAllAsync(falseRoles);
            #endregion
            string message = addedRolesCount > 0 ? $"Operation completed. {addedRolesCount} new roles added" : "Operation completed. No new roles added";
            return new ResultMessageDto() { Message = message, IsSuccess = true };

        }

        public async Task<ResultMessageDto> Edit(RoleEditDto dto)
        {
            var user = await _repository.GetRoleByName(dto.Name);
            if (user != null)
            {
                user.Category = dto.Category;

                //_mapper.Map(dto, user);
                await _repository.UpdateAsync(user);

                //foreach (string p in dto.Roles)
                //{
                //    var urt = new UserRoleTransaction();
                //    urt.User = user;
                //    urt.Permission = p;
                //    await _userTransactionRepository.CreateAsync(urt);
                //}
                return new ResultMessageDto() { Message = "User updated successfully" };
            }
            else
                throw new Exception(message: "Not Found!");
        }

        public async Task<ResultMessageDto> Delete(string name)
        {
            var user = await _repository.GetRoleByName(name);
            if (user != null)
            {
                await _repository.DeleteAsync(user);
                return new ResultMessageDto() { Message = "Item is deleted successfully " };
            }
            else
                throw new Exception("Not Found!");
        }
    }
}
