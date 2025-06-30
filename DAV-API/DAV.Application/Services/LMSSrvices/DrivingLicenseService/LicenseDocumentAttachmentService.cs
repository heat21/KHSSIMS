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
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;
using static DAV.Domain.Models.VMS.VehicleRegistration;

namespace DAV.Application.Services.ApplicantServices
{
    public class LicenseDocumentAttachmentService : ILicenseDocumentAttachmentService
	{
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILicenseDocumentAttachmentRepository _LicenseDocumentAttachmentRepository;

        public LicenseDocumentAttachmentService(IUnitOfWork unitOfWork, IMapper mapper, ILicenseDocumentAttachmentRepository LicenseDocumentAttachmentRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
			_LicenseDocumentAttachmentRepository = LicenseDocumentAttachmentRepository;
        }


        public async Task<ResultMessageDto> Create(LicenseDocumentAttachmentDto dto)
        {
            var ad = _mapper.Map<LicenseDocumentAttachment>(dto);
            await _unitOfWork.LicenseDocumentAttachmentRepository.CreateAsync(ad);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }


        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.LicenseDocumentAttachmentRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.LicenseDocumentAttachmentRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(LicenseDocumentAttachmentDto dto)
        {
            var ac = await _unitOfWork.LicenseDocumentAttachmentRepository.GetByIdAsync(dto.LicenseDocumentAttachmentId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.LicenseDocumentAttachmentRepository.UpdateAsync(ac);
            }
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.LicenseDocumentAttachmentId };
        }

        public async Task<ApiItemResponse<LicenseDocumentAttachmentDto>> GetAll(Pageable pageable)
		{

            var items = await _LicenseDocumentAttachmentRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<LicenseDocumentAttachmentDto>
            {
                Data = _mapper.Map<List<LicenseDocumentAttachmentDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<LicenseDocumentAttachmentDto>> GetList()
        {
            var list = _mapper.Map<List<LicenseDocumentAttachmentDto>>(await _unitOfWork.LicenseDocumentAttachmentRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<LicenseDocumentAttachmentDto>> GetById(int id)
        {
            var item = await _unitOfWork.LicenseDocumentAttachmentRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<LicenseDocumentAttachmentDto>
            {
                Data = _mapper.Map<LicenseDocumentAttachmentDto>(item)
            };

            return apiItemResponse;
        }
    }
}
