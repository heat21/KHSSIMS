using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using System.ComponentModel;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public class LicenseTypeService : ILicenseTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILicenseTypeRepository _licenseTypeRepository;



        public LicenseTypeService(IUnitOfWork unitOfWork, IMapper mapper, ILicenseTypeRepository licenseTypeRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _licenseTypeRepository = licenseTypeRepository;
        }


        public async Task<ResultMessageDto> Create(LicenseTypeDto dto)
        {
            var f = _mapper.Map<LicenseType>(dto);
            await _unitOfWork.LicenseTypeRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.LicenseTypeRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.LicenseTypeRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(LicenseTypeDto dto)
        {
            var ac = await _unitOfWork.LicenseTypeRepository.GetByIdAsync(dto.LicenseTypeId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.LicenseTypeRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.LicenseTypeId };
        }

        public async Task<ApiItemResponse<LicenseTypeDto>> GetAll(Pageable pageable)
        {

            var items = await _licenseTypeRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<LicenseTypeDto>
            {
                Data = _mapper.Map<List<LicenseTypeDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<LicenseTypeDto>> GetList()
        {
            var list = _mapper.Map<List<LicenseTypeDto>>(await _unitOfWork.LicenseTypeRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<LicenseTypeDto>> GetById(int id)
        {
            var item = await _unitOfWork.LicenseTypeRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<LicenseTypeDto>
            {
                Data = _mapper.Map<LicenseTypeDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetlicenseTypeCauses(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetlicenseTypeCauses(language);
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
