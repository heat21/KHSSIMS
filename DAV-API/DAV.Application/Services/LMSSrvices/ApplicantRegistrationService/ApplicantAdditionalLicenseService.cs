using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;
using static DAV.Domain.Models.VMS.VehicleRegistration;

namespace DAV.Application.Services.ApplicantServices
{
    public class ApplicantAdditionalLicenseService : IApplicantAdditionalLicenseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IApplicantAdditionalLicenseRepository _applicantAdditionalLicenseRepository;

        public ApplicantAdditionalLicenseService(IUnitOfWork unitOfWork, IMapper mapper, IApplicantAdditionalLicenseRepository ApplicantAdditionalLicenseRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _applicantAdditionalLicenseRepository = ApplicantAdditionalLicenseRepository;
        }


		public async Task<ResultMessageDto> Create(ApplicantAdditionalLicenseDto dto)
		{
			// Check if the license type is unique for the applicant
			var isUnique = await IsRegistrationNumberUniqueAsync(dto.ApplicantId, dto.LicenseTypeId);

			if (!isUnique)
			{
				return new ResultMessageDto
				{
					Message = "An applicant with the same License Type already exists."
				};
			}

			// Map DTO to the domain model and create the entry
			var additionalLicense = _mapper.Map<ApplicantAdditionalLicense>(dto);
			await _unitOfWork.ApplicantAdditionalLicenseRepository.CreateAsync(additionalLicense);

			return new ResultMessageDto
			{
				Message = "Item is created successfully."
			};
		}

		public async Task<bool> IsRegistrationNumberUniqueAsync(int applicantId, int licenseTypeId)
		{
			try
			{
				return !await _unitOfWork.ApplicantAdditionalLicenseRepository
					.AnyAsync(a => a.ApplicantId == applicantId && a.LicenseTypeId == licenseTypeId);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error checking uniqueness: {ex.Message}");
				throw;
			}
		}




		public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.ApplicantAdditionalLicenseRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.ApplicantAdditionalLicenseRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ApplicantAdditionalLicenseDto dto)
        {
            var ac = await _unitOfWork.ApplicantAdditionalLicenseRepository.GetByIdAsync(dto.ApplicantAdditionalLicenseId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.ApplicantAdditionalLicenseRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ApplicantAdditionalLicenseId };
        }

        public async Task<ApiItemResponse<ApplicantAdditionalLicenseDto>> GetAll(Pageable pageable)
        {

            var items = await _applicantAdditionalLicenseRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ApplicantAdditionalLicenseDto>
            {
                Data = _mapper.Map<List<ApplicantAdditionalLicenseDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }
		public async Task<IReadOnlyList<ApplicantAdditionalLicenseDto>> GetAllByLicenseTypeId(int applicantId)
		{
			var items = await _applicantAdditionalLicenseRepository.GetAllByLicenseTypeId(applicantId);
			var list = _mapper.Map<List<ApplicantAdditionalLicenseDto>>(items);
			return list;
		}
		public async Task<IReadOnlyList<ApplicantAdditionalLicenseDto>> GetList()
        {
            var list = _mapper.Map<List<ApplicantAdditionalLicenseDto>>(await _unitOfWork.ApplicantAdditionalLicenseRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<ApplicantAdditionalLicenseDto>> GetById(int id)
        {
            var item = await _unitOfWork.ApplicantAdditionalLicenseRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ApplicantAdditionalLicenseDto>
            {
                Data = _mapper.Map<ApplicantAdditionalLicenseDto>(item)
            };

            return apiItemResponse;
        }
        public async Task<IReadOnlyList<ApplicantAdditionalLicenseDto>> GetListS()
        {
            // Get the most recent records from the repository
            var recentApplicants = await _unitOfWork.ApplicantAdditionalLicenseRepository.GetMostRecent();

            // Map the entities to DTOs
            var list = _mapper.Map<IReadOnlyList<ApplicantAdditionalLicenseDto>>(recentApplicants);

            return list;
        }
        public async Task<List<ApplicantAdditionalLicenseDto>> GetFiltered(ApplicantAddLicenseSearchDto searchDto)
        {
            // Directly fetch applicants based on the ApplicantId from the searchDto
            var entities = await _applicantAdditionalLicenseRepository.GetFilteredAsync(searchDto);

            // Filter by ApplicantId only and sort
            var sortedApplicant = entities/*.Where(x => x.ApplicantId == searchDto.ApplicantId)*/
                                          .OrderByDescending(x => x.ApplicantId)
                                          .ToList();

            // Map the filtered list to the DTO
            var applicantDtos = _mapper.Map<List<ApplicantAdditionalLicenseDto>>(sortedApplicant);

            return applicantDtos;
        }

        public async Task<List<ApplicantAdditionalLicenseDto>> GetApplicantAdditionalLicenses(int applicantId)
        {
            var applicantAddLicense = await _unitOfWork.ApplicantAdditionalLicenseRepository.GetAsync();
            var sortedExams = applicantAddLicense.AsQueryable().OrderBy(x=>x.ApplicantAdditionalLicenseId).Where(y => y.ApplicantId==applicantId);
            return _mapper.Map<List<ApplicantAdditionalLicenseDto>>(sortedExams);
        }
    }
}
