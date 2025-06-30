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
    public class InspectionCheckListService : IInspectionCheckListService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IInspectionCheckListRepository _inspectionCheckListRepository;

        public InspectionCheckListService(IUnitOfWork unitOfWork, IMapper mapper, IInspectionCheckListRepository inspectionCheckListRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _inspectionCheckListRepository = inspectionCheckListRepository;
        }


        public async Task<ResultMessageDto> Create(InspectionCheckListDto dto)
        {
            var f = _mapper.Map<InspectionCheckList>(dto);
            await _unitOfWork.InspectionCheckListRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ic = await _unitOfWork.InspectionCheckListRepository.GetByIdAsync(id);

            if (ic != null)
            {
                await _unitOfWork.InspectionCheckListRepository.DeleteAsync(ic);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(InspectionCheckListDto dto)
        {
            var ic = await _unitOfWork.InspectionCheckListRepository.GetByIdAsync(dto.InspectionCheckListId);

            if (ic != null)
            {
                _mapper.Map(dto, ic);
                await _unitOfWork.InspectionCheckListRepository.UpdateAsync(ic);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ic.InspectionCheckListId };
        }

        public async Task<ApiItemResponse<InspectionCheckListDto>> GetAll(Pageable pageable)
        {

            var items = await _inspectionCheckListRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<InspectionCheckListDto>
            {
                Data = _mapper.Map<List<InspectionCheckListDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<InspectionCheckListDto>> GetList()
        {
            var list = _mapper.Map<List<InspectionCheckListDto>>(await _unitOfWork.InspectionCheckListRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<InspectionCheckListDto>> GetById(int id)
        {
            var item = await _unitOfWork.InspectionCheckListRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<InspectionCheckListDto>
            {
                Data = _mapper.Map<InspectionCheckListDto>(item)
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
