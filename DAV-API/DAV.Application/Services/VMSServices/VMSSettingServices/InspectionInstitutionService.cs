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
    public class InspectionInstitutionService : IInspectionInstitutionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IInspectionInstitutionRepository _inspectionInstitutionRepository;

        public InspectionInstitutionService(IUnitOfWork unitOfWork, IMapper mapper, IInspectionInstitutionRepository inspectionInstitutionRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _inspectionInstitutionRepository = inspectionInstitutionRepository;
        }


        public async Task<ResultMessageDto> Create(InspectionInstitutionDto dto)
        {
            var cmm = _mapper.Map<InspectionInstitution>(dto);
            await _unitOfWork.InspectionInstitutionRepository.CreateAsync(cmm);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var cmm = await _unitOfWork.InspectionInstitutionRepository.GetByIdAsync(id);

            if (cmm != null)
            {
                await _unitOfWork.InspectionInstitutionRepository.DeleteAsync(cmm);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(InspectionInstitutionDto dto)
        {
            var cmm = await _unitOfWork.InspectionInstitutionRepository.GetByIdAsync(dto.InspectionInstitutionId);

            if (cmm != null)
            {
                _mapper.Map(dto, cmm);
                await _unitOfWork.InspectionInstitutionRepository.UpdateAsync(cmm);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = cmm.InspectionInstitutionId };
        }

        public async Task<ApiItemResponse<InspectionInstitutionDto>> GetAll(Pageable pageable)
        {

            var items = await _inspectionInstitutionRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<InspectionInstitutionDto>
            {
                Data = _mapper.Map<List<InspectionInstitutionDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<InspectionInstitutionDto>> GetList()
        {
            // Ensure that UnitOfWork and Repository are not null
            if (_unitOfWork == null || _unitOfWork.InspectionInstitutionRepository == null)
            {
                throw new NullReferenceException("UnitOfWork or InspectionInstitutionRepository is null.");
            }

            // Fetch data from the repository
            var entities = await _unitOfWork.InspectionInstitutionRepository.GetAsync();

            // Check if the result is null or empty
            if (entities == null)
            {
                throw new Exception("No data found in InspectionInstitutionRepository.");
            }

            // Map the entities to DTOs
            var list = _mapper.Map<List<InspectionInstitutionDto>>(entities);

            return list;
        }


        public async Task<ApiDetailResponse<InspectionInstitutionDto>> GetById(int id)
        {
            var item = await _unitOfWork.InspectionInstitutionRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<InspectionInstitutionDto>
            {
                Data = _mapper.Map<InspectionInstitutionDto>(item)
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
