using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories.LMS.Examination;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAV.Domain.Repositories.LMS.Examination.Schedule;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Specifications;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination.Schedule;
using Microsoft.EntityFrameworkCore;

namespace DAV.Application.Services.LMSServices.ExaminationService.Schedule
{
	public class ApplicantExamScheduleService : IApplicantExamScheduleService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IApplicantExamScheduleRepository _applicantExamScheduleRepository;

		public ApplicantExamScheduleService(IUnitOfWork unitOfWork, IMapper mapper, IApplicantExamScheduleRepository applicantExamScheduleRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_applicantExamScheduleRepository = applicantExamScheduleRepository;
		}

		// Method to check if the applicant can be scheduled
		public async Task<bool> CanScheduleExam(int applicantId, int licenseTypeId)
		{
			// Query the repository to check if the applicant has an existing schedule with the given license type
			var existingSchedules = await _unitOfWork.ApplicantExamScheduleRepository.GetSchedulesByApplicantIdAndLicenseTypeId(applicantId, licenseTypeId);
			return !existingSchedules.Any();
		}

		public async Task<ResultMessageDto> Create(ApplicantExamScheduleDto dto)
		{
			// Check if the applicant can be scheduled
			//bool canSchedule = await CanScheduleExam(dto.ApplicantId, dto.LicenseTypeId);

			//if (!canSchedule)
			//{
			//	// Return a message if the applicant already has a schedule for this license type
			//	return new ResultMessageDto() { Message = "Applicant already has a schedule for this license type." };
			//}

			// Proceed to create the schedule if allowed
			var schedule = _mapper.Map<ApplicantExamSchedule>(dto);
			await _unitOfWork.ApplicantExamScheduleRepository.CreateAsync(schedule);

			return new ResultMessageDto() { Message = "Item is created successfully" };
		}

		public async Task<ResultMessageDto> Delete(int id)
		{
			var ac = await _unitOfWork.ApplicantExamScheduleRepository.GetByIdAsync(id);

			if (ac != null)
			{
				await _unitOfWork.ApplicantExamScheduleRepository.DeleteAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is deleted successfully", Id = id };
		}

		public async Task<ResultMessageDto> Edit(ApplicantExamScheduleDto dto)
		{
			var ac = await _unitOfWork.ApplicantExamScheduleRepository.GetByIdAsync(dto.ApplicantExamScheduleId);

			if (ac != null)
			{
				_mapper.Map(dto, ac);
				await _unitOfWork.ApplicantExamScheduleRepository.UpdateAsync(ac);
			}
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ApplicantExamScheduleId };
		}

		public async Task<ApiItemResponse<ApplicantExamScheduleDto>> GetAll(Pageable pageable)
		{
			var items = await _applicantExamScheduleRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<ApplicantExamScheduleDto>
			{
				Data = _mapper.Map<List<ApplicantExamScheduleDto>>(items.Content),
				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}

		public async Task<IReadOnlyList<ApplicantExamScheduleDto>> GetList()
		{
			var list = _mapper.Map<List<ApplicantExamScheduleDto>>(await _unitOfWork.ApplicantExamScheduleRepository.GetAsync());
			return list;
		}

		public async Task<IReadOnlyList<ApplicantExamScheduleDto>> GetScheduedList(int id)
		{
			var spec = new BaseSpecification<ApplicantExamSchedule>(u => u.ExamScheduleId == id);
			var list = await _unitOfWork.ApplicantExamScheduleRepository.ListAsync(spec);
			return _mapper.Map<List<ApplicantExamScheduleDto>>(list);
		}

        public async Task<IReadOnlyList<ApplicantExamScheduleDto>> GetBySchedulesId(List<int> ids)
        {
            if (ids == null || !ids.Any())
                return new List<ApplicantExamScheduleDto>();

            try
            {
                var spec = new BaseSpecification<ApplicantExamSchedule>(u => ids.Contains(u.ExamScheduleId));
                var list = await _unitOfWork.ApplicantExamScheduleRepository.ListAsync(spec);
                return _mapper.Map<List<ApplicantExamScheduleDto>>(list);
            }
            catch (Exception ex)
            {
                // Log the exception (example logging)
                Console.WriteLine($"Error: {ex.Message}");
                throw new ApplicationException("Failed to fetch schedules.", ex);
            }
        }


        public async Task<IReadOnlyList<ApplicantExamScheduleDto>> GetNoNameList()
		{
			var spec = new BaseSpecification<ApplicantExamSchedule>(u => u.FullName == null);
			var list = await _unitOfWork.ApplicantExamScheduleRepository.ListAsync(spec);
			return _mapper.Map<List<ApplicantExamScheduleDto>>(list);
		}

		public async Task<ApiDetailResponse<ApplicantExamScheduleDto>> GetById(int id)
		{
			var item = await _unitOfWork.ApplicantExamScheduleRepository.GetByIdAsync(id);

			var apiItemResponse = new ApiDetailResponse<ApplicantExamScheduleDto>
			{
				Data = _mapper.Map<ApplicantExamScheduleDto>(item)
			};

			return apiItemResponse;
		}

		public async Task<ApiDetailResponse<ApplicantExamScheduleDto>> GetOpenByApplicantId(int id)
		{
			var spec = new BaseSpecification<ApplicantExamSchedule>(u => u.ApplicantId == id && u.Status == ScheduleStatus.Open);
			var item = await _unitOfWork.ApplicantExamScheduleRepository.GetEntityWithSpec(spec);

			var apiItemResponse = new ApiDetailResponse<ApplicantExamScheduleDto>
			{
				Data = _mapper.Map<ApplicantExamScheduleDto>(item)
			};

			return apiItemResponse;
		}
        public async Task<List<ExamScheduleDto>> GetExamHistory(int applicantId)
        {
            return await _applicantExamScheduleRepository
                .GetAll()
                .Include(e => e.ExamSchedule)
                .Where(e => e.ApplicantId == applicantId)
                .OrderByDescending(e => e.ExamSchedule.ExamDate)
                .Select(e => new ExamScheduleDto
                {
                    ExamScheduleId = e.ExamSchedule.ExamScheduleId,
                    ExamDate = e.ExamSchedule.ExamDate,
                    ExamPlaceId = e.ExamSchedule.ExamPlaceId,
                    ExamShiftId = e.ExamSchedule.ExamShiftId,
                    ExamDay = e.ExamSchedule.ExamDay,
                    ExamMonth = e.ExamSchedule.ExamMonth,
                    ExamYear = e.ExamSchedule.ExamYear,
                    ExamType = e.ExamSchedule.ExamType,
                    // LicenseTypeId is omitted here because it's from ApplicantExamSchedule.
                })
                .ToListAsync();
        }



        public async Task<ApiDetailResponse<ApplicantExamScheduleDto>> GetByPaymentId(int id)
		{
			var spec = new BaseSpecification<ApplicantExamSchedule>(u => u.PaymentOrderId == id);
			var item = await _unitOfWork.ApplicantExamScheduleRepository.GetEntityWithSpec(spec);

			var apiItemResponse = new ApiDetailResponse<ApplicantExamScheduleDto>
			{
				Data = _mapper.Map<ApplicantExamScheduleDto>(item)
			};

			return apiItemResponse;
		}  
		public async Task<ApiDetailResponse<ApplicantExamScheduleDto>> GetByApplicantId(int id)
		{
			var spec = new BaseSpecification<ApplicantExamSchedule>(u => u.ApplicantId == id);
			var item = await _unitOfWork.ApplicantExamScheduleRepository.GetEntityWithSpec(spec);

			var apiItemResponse = new ApiDetailResponse<ApplicantExamScheduleDto>
			{
				Data = _mapper.Map<ApplicantExamScheduleDto>(item)
			};

			return apiItemResponse;
		}
        public async Task<List<Applicant>> GetApplicantsByExamScheduleIdAsync(int examScheduleId)
        {
            var examSchedules = await _unitOfWork.ApplicantExamScheduleRepository
                                                 .GetByExamScheduleIdAsync(examScheduleId);

            return examSchedules.Select(aes => aes.Applicant).ToList();
        }
    }
}
