using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.LMSServices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.VMS;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Application.Services.LMSSrvices.ApplicantRegistrationService
{
    public class ApplicantService : IApplicantService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IApplicantRepository _applicantRepository;
        private readonly IQuestionService _questionService;
        private readonly IUserService _userService;

        public ApplicantService(IUnitOfWork unitOfWork, IMapper mapper, IApplicantRepository applicantRepository, IUserService userService, IQuestionService questionService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _applicantRepository = applicantRepository;
            _questionService = questionService;
            _userService = userService;
        }
        public async Task<ResultMessageDto> Create(ApplicantDto dto)
        {
            // Check if an applicant with the same FirstName, MiddleName, LastName, and PhoneNumber already exists
            var isUnique = await IsRegistrationNumberUniqueAsync(dto.FirstName, dto.MiddleName, dto.LastName, dto.PhoneNumber, dto.LicenseTypeId);

            if (!isUnique)
            {
                return new ResultMessageDto { Message = "An applicant with the same FUllName And License Type already exists." };
            }

            // Check if an applicant with the same LicenseTypeId already exists
            //var existingApplicant = await _unitOfWork.ApplicantRepository
            //    .FindAsync(a => a.LicenseTypeId == dto.LicenseTypeId);

            //if (existingApplicant != null)
            //{
            //    return new ResultMessageDto { Message = "An applicant with this LicenseTypeId already exists." };
            //}

            // Map the DTO to the Applicant entity and save it
            var applicant = _mapper.Map<Applicant>(dto);
            await _unitOfWork.ApplicantRepository.CreateAsync(applicant);

            return new ResultMessageDto { Message = "Item is created successfully" };
        }
        public async Task<bool> IsRegistrationNumberUniqueAsync(string firstName, string middleName, string lastName, string phoneNumber, int licenseTypeId)
        {
            try
            {
                // Check if there is any applicant with the same FirstName, MiddleName, LastName, and PhoneNumber
                return !await _unitOfWork.ApplicantRepository
                    .AnyAsync(applicant => applicant.FirstName == firstName
                                        && applicant.MiddleName == middleName
                                        && applicant.LastName == lastName
                                        && applicant.PhoneNumber == phoneNumber
                                        && applicant.LicenseTypeId == licenseTypeId);
            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes
                Console.WriteLine($"Error checking uniqueness: {ex.Message}");
                throw; // Rethrow to handle it higher up
            }
        }

        public async Task<ResultMessageDto> Delete(int id)
		{
			var applicant = await _unitOfWork.ApplicantRepository.GetByIdAsync(id);

			if (applicant != null)
			{
				await _unitOfWork.ApplicantRepository.DeleteAsync(applicant);
			}

			return new ResultMessageDto { Message = "Item is deleted successfully", Id = id };
		}

		public async Task<ResultMessageDto> Edit(ApplicantDto dto)
		{
			var applicant = await _unitOfWork.ApplicantRepository.GetByIdAsync(dto.ApplicantId);

			if (applicant != null)
			{
				_mapper.Map(dto, applicant);
				await _unitOfWork.ApplicantRepository.UpdateAsync(applicant);
			}

			return new ResultMessageDto { Message = "Item is updated successfully", Id = applicant?.ApplicantId ?? 0 };
		}

		public async Task<ApiItemResponse<ApplicantDto>> GetAll(Pageable pageable)
		{
			var items = await _unitOfWork.ApplicantRepository.GetPageable(pageable);

			return new ApiItemResponse<ApplicantDto>
			{
				Data = _mapper.Map<List<ApplicantDto>>(items.Content),
				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};
		}


		public async Task<IReadOnlyList<ApplicantDto>> GetList()
        {
            var applicants = await _unitOfWork.ApplicantRepository.GetAsync();
            var sortedApplicants = applicants.AsQueryable().OrderByDescending(x => x.ApplicantId);
            return _mapper.Map<List<ApplicantDto>>(sortedApplicants);
        }

        public async Task<IReadOnlyList<ApplicantDto>> GetScheduedList(List<int> ids)
        {
            var spec = new BaseSpecification<Applicant>(u => ids.Contains(u.ApplicantId));
            var applicants = await _unitOfWork.ApplicantRepository.ListAsync(spec);
            return _mapper.Map<List<ApplicantDto>>(applicants);
        }

        public async Task<ApiDetailResponse<ApplicantDto>> GetById(int id)
        {
            var applicant = await _unitOfWork.ApplicantRepository.GetByIdAsync(id);
            if (applicant == null)
            {
                return new ApiDetailResponse<ApplicantDto>
                {
                    Message = $"Applicant with ID {id} not found.",
                    Data = null
                };
            }

            var data = _mapper.Map<ApplicantDto>(applicant);

            if (!string.IsNullOrEmpty(applicant.CreatedBy))
            {
                var createdBy = await _userService.GetByUserName(applicant.CreatedBy);
                if (createdBy != null)
                {
                    data.RegistredFullName = $"{createdBy.FirstName} {createdBy.MiddleName} {createdBy.LastName}";
                }
                else
                {
                    data.RegistredFullName = " ";
                }
            }
            else
            {
                data.RegistredFullName = " ";
            }

            if (!string.IsNullOrEmpty(applicant.ModifiedBy))
            {
                var createdBy = await _userService.GetByUserName(applicant.ModifiedBy);
                if (createdBy != null)
                {
                    data.VerifiedByFullName = $"{createdBy.FirstName} {createdBy.MiddleName} {createdBy.LastName}";
                }
                else
                {
                    data.VerifiedByFullName = "Unknown Modifier";
                }
            }
            else
            {
                data.VerifiedByFullName = "Unknown Modifier";
            }
            //if (!string.IsNullOrEmpty(applicant.ModifiedBy))
            //{
            //    DateTime ModifiedDate = await _userService.GetByUserName(applicant.ModifiedDate);
            //    if (createdBy != null)
            //    {
            //        data.ModifiedDate= DateTime.Today,
            //    }
            //    else
            //    {
            //        data.VerifiedByFullName = "Unknown Modifier";
            //    }
            //}
            //else
            //{
            //    data.VerifiedByFullName = "Unknown Modifier";
            //}
            return new ApiDetailResponse<ApplicantDto>
            {
                Data = data
            };
        }

        public ExamStartDto StartExam(int applicantId, Language language)
        {
            var applicant = _applicantRepository.GetApplicantById(applicantId);
            if (applicant == null)
            {
                throw new ArgumentException("Invalid Applicant ID");
            }

            return new ExamStartDto
            {
                ApplicantId = applicantId,
                //Language = language
            };
        }

        public static async Task Create(ExamAnswerDto dto)
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<ApplicantDto>> GetListById(int id)
        {
            var list = new List<ApplicantDto>();

            var item = await _unitOfWork.ApplicantRepository.GetByIdAsync(id);
            if (item is not null)
            {
                var data = _mapper.Map<ApplicantDto>(item);
                list.Add(data);
            }
            return list;
        }
        public async Task<IReadOnlyList<ApplicantDto>> GetListS()
        {
            // Get the most recent records from the repository
            var recentApplicants = await _unitOfWork.ApplicantRepository.GetMostRecent();

            // Map the entities to DTOs
            var list = _mapper.Map<IReadOnlyList<ApplicantDto>>(recentApplicants);

            return list;
        }
        public async Task<IReadOnlyList<ApplicantDto>> GetByLicenseTypeId(int licenseTypeid)
        {
            var spec = new BaseSpecification<Applicant>(u =>u.LicenseTypeId==licenseTypeid);
            var applicants = await _unitOfWork.ApplicantRepository.ListAsync(spec);
            var result =  _mapper.Map<List<ApplicantDto>>(applicants);
            return result;
        }
        public async Task<IReadOnlyList<ApplicantDto>> GetByCenterId(int centerid)
        {
            var spec = new BaseSpecification<Applicant>(u => u.TrainingCenterId == centerid);
            var applicants = await _unitOfWork.ApplicantRepository.ListAsync(spec);
            return _mapper.Map<List<ApplicantDto>>(applicants);
        }
        public ExamStartDto StartExam(int applicantId, string language)
        {
            throw new NotImplementedException();
        }
        public async Task<List<ApplicantDto>> GetFiltered(ApplicantSearchDto searchDto)
        {
            // Directly fetch applicants based on the ApplicantId from the searchDto
            var entities = await _applicantRepository.GetFilteredAsync(searchDto);

            // Filter by ApplicantId only and sort
            var sortedApplicant = entities/*.Where(x => x.ApplicantId == searchDto.ApplicantId)*/
                                          .OrderByDescending(x => x.ApplicantId)
                                          .ToList();

            // Map the filtered list to the DTO
            var applicantDtos = _mapper.Map<List<ApplicantDto>>(sortedApplicant);

            return applicantDtos;
        }

    }
}
