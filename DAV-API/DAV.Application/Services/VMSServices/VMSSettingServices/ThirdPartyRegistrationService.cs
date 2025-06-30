using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Repositories.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;


namespace DAV.Application.Services.VMSServices.VMSSettingServices
{
    public class ThirdPartyRegistrationService : IThirdPartyRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IThirdPartyRegistrationRepository _thirdPartyRegistrationRepository;

        public ThirdPartyRegistrationService(IUnitOfWork unitOfWork, IMapper mapper, IThirdPartyRegistrationRepository thirdPartyRegistrationRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _thirdPartyRegistrationRepository = thirdPartyRegistrationRepository;
        }


        public async Task<ResultMessageDto> Create(ThirdPartyRegistrationDto dto)
        {
            var f = _mapper.Map<ThirdPartyRegistration>(dto);
            await _unitOfWork.ThirdPartyRegistrationRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var tr = await _unitOfWork.ThirdPartyRegistrationRepository.GetByIdAsync(id);

            if (tr != null)
            {
                await _unitOfWork.ThirdPartyRegistrationRepository.DeleteAsync(tr);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ThirdPartyRegistrationDto dto)
        {
            var tr = await _unitOfWork.ThirdPartyRegistrationRepository.GetByIdAsync(dto.ThirdPartyRegistrationId);

            if (tr != null)
            {
                _mapper.Map(dto, tr);
                await _unitOfWork.ThirdPartyRegistrationRepository.UpdateAsync(tr);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = tr.ThirdPartyRegistrationId };
        }

        public async Task<ApiItemResponse<ThirdPartyRegistrationDto>> GetAll(Pageable pageable)
        {

            var items = await _thirdPartyRegistrationRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ThirdPartyRegistrationDto>
            {
                Data = _mapper.Map<List<ThirdPartyRegistrationDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ThirdPartyRegistrationDto>> GetList()
        {
            var list = _mapper.Map<List<ThirdPartyRegistrationDto>>(await _unitOfWork.ThirdPartyRegistrationRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<ThirdPartyRegistrationDto>> GetById(int id)
        {
            var item = await _unitOfWork.ThirdPartyRegistrationRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ThirdPartyRegistrationDto>
            {
                Data = _mapper.Map<ThirdPartyRegistrationDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetvehicleRegistrations(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetvehicleRegistrations(language);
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
