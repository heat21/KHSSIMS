using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;
using AutoMapper;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.GMS;
using DAV.Domain.Repositories.GMS;
using DAV.Infrastructure.Persistence.Repositories.GMS;

namespace DAV.Application.Services.GMSServices
{
    public class TrainingCenterFileAttachmentService : ITrainingCenterFileAttachmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ITrainingCenterFileAttachmentRepository _trainingCenterFileAttachmentRepository;

        public TrainingCenterFileAttachmentService(IUnitOfWork unitOfWork, IMapper mapper, ITrainingCenterFileAttachmentRepository trainingCenterFileAttachmentRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _trainingCenterFileAttachmentRepository = trainingCenterFileAttachmentRepository;
        }


        public async Task<ResultMessageDto> Create(TrainingCenterFileAttachmentDto dto)
        {
            var f = _mapper.Map<TrainingCenterFileAttachment>(dto);
            await _unitOfWork.TrainingCenterFileAttachmentRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.TrainingCenterFileAttachmentRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.TrainingCenterFileAttachmentRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(TrainingCenterFileAttachmentDto dto)
        {
            var ac = await _unitOfWork.TrainingCenterFileAttachmentRepository.GetByIdAsync(dto.TrainingCenterRegistrationId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.TrainingCenterFileAttachmentRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.TrainingCenterRegistrationId };
        }

        public async Task<ApiItemResponse<TrainingCenterFileAttachmentDto>> GetAll(Pageable pageable)
        {

            var items = await _trainingCenterFileAttachmentRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<TrainingCenterFileAttachmentDto>
            {
                Data = _mapper.Map<List<TrainingCenterFileAttachmentDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<TrainingCenterFileAttachmentDto>> GetList()
        {
            var list = _mapper.Map<List<TrainingCenterFileAttachmentDto>>(await _trainingCenterFileAttachmentRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<TrainingCenterFileAttachmentDto>> GetById(int id)
        {
            var item = await _unitOfWork.TrainingCenterFileAttachmentRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<TrainingCenterFileAttachmentDto>
            {
                Data = _mapper.Map<TrainingCenterFileAttachmentDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetInspectionInstitutionRegistrations(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetInspectionInstitutionRegistrations(language);
        //        var how = _mapper.Map<List<LookUpReadModel>>(ho);
        //        var apiItemResponse = new ApiDetailResponse<List<LookUpReadModel>>
        //        {
        //            Data = how
        //        };
        //        return apiItemResponse;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw new Exception(ex.Message);
        //    }
        //}
    }
}
