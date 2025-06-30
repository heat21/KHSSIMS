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
using DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting;

namespace DAV.Application.Services.VMSServices.VMSSettingServices
{
    public class InspectionTechnicianService : IInspectionTechnicianService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IInspectionTechnicianRepository _inspectionTechnicianRepository;

        public InspectionTechnicianService(IUnitOfWork unitOfWork, IMapper mapper, IInspectionTechnicianRepository inspectionTechnicianRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _inspectionTechnicianRepository = inspectionTechnicianRepository;
        }


        public async Task<ResultMessageDto> Create(InspectionTechnicianDto dto)
        {
            var cmm = _mapper.Map<InspectionTechnician>(dto);
            await _unitOfWork.InspectionTechnicianRepository.CreateAsync(cmm);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var cmm = await _unitOfWork.InspectionTechnicianRepository.GetByIdAsync(id);

            if (cmm != null)
            {
                await _unitOfWork.InspectionTechnicianRepository.DeleteAsync(cmm);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(InspectionTechnicianDto dto)
        {
            var cmm = await _unitOfWork.InspectionTechnicianRepository.GetByIdAsync(dto.InspectionInstitutionId);

            if (cmm != null)
            {
                _mapper.Map(dto, cmm);
                await _unitOfWork.InspectionTechnicianRepository.UpdateAsync(cmm);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = cmm.InspectionInstitutionId };
        }

        public async Task<ApiItemResponse<InspectionTechnicianDto>> GetAll(Pageable pageable)
        {

            var items = await _inspectionTechnicianRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<InspectionTechnicianDto>
            {
                Data = _mapper.Map<List<InspectionTechnicianDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<InspectionTechnicianDto>> GetList()
        {
            var list = _mapper.Map<List<InspectionTechnicianDto>>(await _unitOfWork.InspectionTechnicianRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<InspectionTechnicianDto>> GetById(int id)
        {
            var item = await _unitOfWork.InspectionTechnicianRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<InspectionTechnicianDto>
            {
                Data = _mapper.Map<InspectionTechnicianDto>(item)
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
