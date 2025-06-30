using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using static DAV.Domain.Models.VMS.VehicleRegistration;

namespace DAV.Application.Services.ApplicantServices
{
    public class ApplicantDocumentService : IApplicantDocumentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IApplicantDocumentRepository _ApplicantDocumentRepository;

        public ApplicantDocumentService(IUnitOfWork unitOfWork, IMapper mapper, IApplicantDocumentRepository ApplicantDocumentRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _ApplicantDocumentRepository = ApplicantDocumentRepository;
        }


        public async Task<ResultMessageDto> Create(ApplicantDocumentDto dto)
        {
            var ad = _mapper.Map<ApplicantDocument>(dto);
            await _unitOfWork.ApplicantDocumentRepository.CreateAsync(ad);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }


        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.ApplicantDocumentRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.ApplicantDocumentRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ApplicantDocumentDto dto)
        {
            var ac = await _unitOfWork.ApplicantDocumentRepository.GetByIdAsync(dto.ApplicantDocumentId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.ApplicantDocumentRepository.UpdateAsync(ac);
            }
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ApplicantDocumentId };
        }

        public async Task<ApiItemResponse<ApplicantDocumentDto>> GetAll(Pageable pageable)
        {

            var items = await _ApplicantDocumentRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ApplicantDocumentDto>
            {
                Data = _mapper.Map<List<ApplicantDocumentDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ApplicantDocumentDto>> GetList()
        {
            var list = _mapper.Map<List<ApplicantDocumentDto>>(await _unitOfWork.ApplicantDocumentRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<ApplicantDocumentDto>> GetById(int id)
        {
            var item = await _unitOfWork.ApplicantDocumentRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ApplicantDocumentDto>
            {
                Data = _mapper.Map<ApplicantDocumentDto>(item)
            };

            return apiItemResponse;
        }
    }
}
