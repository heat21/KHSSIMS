using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Application.Dtos.SIMS.StudentRegistration;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Models.SIMS.StudentRegistration;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using DAV.Infrastructure.Persistence.Repositories.SIMS.StudentBIo;
using System.ComponentModel;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public class StudentRegistrationService : IStudentRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStudentRegistrationRepository _StudentRegistrationRepository;
        private readonly IStudentBioRepository _StudentBioRepository;



        public StudentRegistrationService(IUnitOfWork unitOfWork, IMapper mapper, IStudentRegistrationRepository StudentRegistrationRepository, IStudentBioRepository studentBioRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _StudentRegistrationRepository = StudentRegistrationRepository;
            _StudentBioRepository = studentBioRepository;
        }

        public async Task<ResultMessageDto> Create(StudentRegistrationDto dto)
        {
            try
            {
                // 1. Create the StudentRegistration entity
                var registration = new StudentRegistration
                {
                    FirstName = dto.FirstName,
                    MiddleName = dto.MiddleName,
                    LastName = dto.LastName,
                    BirthDate = dto.BirthDate,
                    PhoneNumber = dto.PhoneNumber,
                    Email = dto.Email,
                    ResidenceAddress = dto.ResidenceAddress,
                    ElementarySchool = dto.ElementarySchool,
                    GuardianName = dto.GuardianName,
                    GuardianContact = dto.GuardianContact,
                    GuardianAdress = dto.GuardianAdress,
                    EconomicStatuses = dto.EconomicStatuses,
                    Approval = dto.Approval,
                    Gender = dto.Gender,
                    AcadamicYear = dto.AcadamicYear,
                    RegistrationDate = DateTime.UtcNow,
                    RegistrationStatus = dto.RegistrationStatus,
                    RegistrationType = dto.RegistrationType,
                    CountryId = dto.CountryId,
                    RegionId = dto.RegionId,
                    ZoneId = dto.ZoneId,
                    WeredaId = dto.WeredaId,
                    KebeleName = dto.KebeleName,
                    GradeLevel = (GradeLevel)dto.GradeLevel,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = dto.CreatedBy,
                    
                };

                await _unitOfWork.StudentRegistrationRepository.CreateAsync(registration);
                

                // 2. If it's a new student, create the StudentBio
                if (dto.RegistrationType == StuRegistrationType.NewStudent)
                {
                    var studentBio = new StudentBio
                    {
                        FirstName = dto.FirstName,
                        MiddleName = dto.MiddleName,
                        LastName = dto.LastName,
                        BirthDate = dto.BirthDate,
                        PhoneNumber = dto.PhoneNumber,
                        Email = dto.Email,
                        ResidenceAddress = dto.ResidenceAddress,
                        ElementarySchool = dto.ElementarySchool,
                        GuardianName = dto.GuardianName,
                        GuardianContact = dto.GuardianContact,
                        GuardianAdress = dto.GuardianAdress,
                        EconomicStatuses = dto.EconomicStatuses,
                        Approval = dto.Approval,
                        Gender = dto.Gender,
                        CountryId = dto.CountryId,
                        RegionId = dto.RegionId,
                        ZoneId = dto.ZoneId,
                        WeredaId = dto.WeredaId,
                        KebeleName = dto.KebeleName,

                        StudentRegistrationId = registration.StudentRegistrationId,
                        StudentStatus = StudentStatus.Active,
                        GradeLevel = dto.GradeLevel,

                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = dto.CreatedBy
                    };

                    await _StudentBioRepository.CreateAsync(studentBio);
                   
                }

                return new ResultMessageDto
                {
                    Message = "Registration created successfully",
                    Id = registration.StudentRegistrationId,
                    IsSuccess = true
                };
            }
            catch (Exception ex)
            {
                return new ResultMessageDto
                {
                    Message = $"Error creating registration: {ex.Message}",
                    IsSuccess = false
                };
            }
        }


        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.StudentRegistrationRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.StudentRegistrationRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(StudentRegistrationDto dto)
        {
            var ac = await _unitOfWork.StudentRegistrationRepository.GetByIdAsync(dto.StudentRegistrationId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.StudentRegistrationRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.StudentRegistrationId };
        }

        // StudentRegistrationService.cs
        public async Task<ApiSingleItemResponse<StudentSearchResultDto>> GetStudentForRegistration(int id)
        {
            try
            {
                var student = await _unitOfWork.StudentRegistrationRepository.GetStudentForRegistration(id);

                if (student == null)
                {
                    return new ApiSingleItemResponse<StudentSearchResultDto>
                    {
                        Success = false,
                        Message = "Student not found",
                        Data = null  // Single null value
                    };
                }

                return new ApiSingleItemResponse<StudentSearchResultDto>
                {
                    Success = true,
                    Message = "Student found",
                    Data = new StudentSearchResultDto  // Single DTO object
                    {
                        StudentRegistrationId = student.StudentRegistrationId,
                        FirstName = student.FirstName,
                        LastName = student.LastName,
                        GradeLevel = (int)student.GradeLevel
                    }
                };
            }
            catch (Exception ex)
            {
                return new ApiSingleItemResponse<StudentSearchResultDto>
                {
                    Success = false,
                    Message = $"Database error: {ex.Message}",
                    Data = null  // Single null value
                };
            }
        }
        //        return new ApiItemResponse<StudentSearchResultDto>
        //        {
        //            Success = true,
        //            Message = "Student found",
        //            Data = new StudentSearchResultDto
        //            {
        //                StudentBioId = student.StudentBioId,
        //                FirstName = student.FirstName,
        //                LastName = student.LastName,
        //                CurrentGradeLevel = student.CurrentGradeLevel
        //            }
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        return new ApiItemResponse<StudentSearchResultDto>
        //        {
        //            Success = false,
        //            Message = $"Database error: {ex.Message}",
        //            Data = null
        //        };
        //    }
        //}
        public async Task<ApiItemResponse<StudentRegistrationDto>> GetAll(Pageable pageable)
        {

            var items = await _StudentRegistrationRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<StudentRegistrationDto>
            {
                Data = _mapper.Map<List<StudentRegistrationDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<StudentRegistrationDto>> GetList()
        {
            var list = _mapper.Map<List<StudentRegistrationDto>>(await _unitOfWork.StudentRegistrationRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<StudentRegistrationDto>> GetById(int id)
        {
            var item = await _unitOfWork.StudentRegistrationRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<StudentRegistrationDto>
            {
                Data = _mapper.Map<StudentRegistrationDto>(item)
            };

            return apiItemResponse;
        }


    }
}
