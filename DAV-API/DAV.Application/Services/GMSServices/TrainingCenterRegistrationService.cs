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
    public class TrainingCenterRegistrationService: ITrainingCenterRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ITrainingCenterRegistrationRepository _TrainingCenterRegistrationRepository;

        public TrainingCenterRegistrationService(IUnitOfWork unitOfWork, IMapper mapper, ITrainingCenterRegistrationRepository trainingCenterRegistrationRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _TrainingCenterRegistrationRepository = trainingCenterRegistrationRepository;
        }


        public async Task<ResultMessageDto> Create(TrainingCenterRegistrationDto dto)
        {
            var f = _mapper.Map<TrainingCenterRegistration>(dto);
            await _unitOfWork.TrainingCenterRegistrationRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.TrainingCenterRegistrationRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.TrainingCenterRegistrationRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(TrainingCenterRegistrationDto dto)
        {
            var ac = await _unitOfWork.TrainingCenterRegistrationRepository.GetByIdAsync(dto.TrainingCenterRegistrationId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.TrainingCenterRegistrationRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.TrainingCenterRegistrationId };
        }

        public async Task<ApiItemResponse<TrainingCenterRegistrationDto>> GetAll(Pageable pageable)
        {

            var items = await _TrainingCenterRegistrationRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<TrainingCenterRegistrationDto>
            {
                Data = _mapper.Map<List<TrainingCenterRegistrationDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }
        public async Task<ApiItemResponse<TrainingCenterRegistrationDto>> GetAll(Pageable pageable, string? licencetype, string? phonenumber, string? name)
        {
            var items = await _unitOfWork.TrainingCenterRegistrationRepository.GetPageable(pageable, licencetype, phonenumber, name);
            var ordersDto = items.Content.Select(p => new TrainingCenterRegistrationDto
            {
                AllowedLicenseType = p.AllowedLicenseType,
                LocalLanguageTrainingCenterName = p.LocalLanguageTrainingCenterName,
                TrainingCenterName = p.TrainingCenterName,
                ManPower = p.ManPower,
                Material = p.Material,
                AreaofWork = p.AreaOfWork,
                PhoneNumber1 = p.PhoneNumber1

            })
                .ToList();
            var apiItemResponse = new ApiItemResponse<TrainingCenterRegistrationDto>
            {
                //Data = _mapper.Map<List<PaymentOrderDto>>(items.Content),
                Data = ordersDto,
                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }
        public async Task<IReadOnlyList<TrainingCenterRegistrationDto>> GetList()
        {
            var list = _mapper.Map<List<TrainingCenterRegistrationDto>>(await _unitOfWork.TrainingCenterRegistrationRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<TrainingCenterRegistrationDto>> GetById(int id)
        {
            var item = await _unitOfWork.TrainingCenterRegistrationRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<TrainingCenterRegistrationDto>
            {
                Data = _mapper.Map<TrainingCenterRegistrationDto>(item)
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
