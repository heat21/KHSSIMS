using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;

namespace DAV.Application.Services.ApplicantServices
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly INotificationRepository _NotificationRepository;

        public NotificationService(IUnitOfWork unitOfWork, IMapper mapper, INotificationRepository NotificationRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _NotificationRepository = NotificationRepository;
        }


        public async Task<ResultMessageDto> Create(NotificationDto dto, Notification f)
        {
            var n = _mapper.Map<Notification>(dto);
            await _unitOfWork.NotificationRepository.CreateAsync(n);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.NotificationRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.NotificationRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(NotificationDto dto)
        {
            var ac = await _unitOfWork.NotificationRepository.GetByIdAsync(dto.NotificationId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.NotificationRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.NotificationId };
        }

        public async Task<ApiItemResponse<NotificationDto>> GetAll(Pageable pageable)
        {

            var items = await _NotificationRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<NotificationDto>
            {
                Data = _mapper.Map<List<NotificationDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<NotificationDto>> GetList()
        {
            var list = _mapper.Map<List<NotificationDto>>(await _unitOfWork.NotificationRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<NotificationDto>> GetById(int id)
        {
            var item = await _unitOfWork.NotificationRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<NotificationDto>
            {
                Data = _mapper.Map<NotificationDto>(item)
            };

            return apiItemResponse;
        }

        public Task<ResultMessageDto> Create(NotificationDto dto)
        {
            throw new NotImplementedException();
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetNotifications(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetNotifications(language);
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
