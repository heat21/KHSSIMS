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

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public class LicenseLevelService : ILicenseLevelService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILicenseLevelRepository _licenseLevelRepository;



        public LicenseLevelService(IUnitOfWork unitOfWork, IMapper mapper, ILicenseLevelRepository licenseLevelRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _licenseLevelRepository = licenseLevelRepository;
        }


        public async Task<ResultMessageDto> Create(LicenseLevelDto dto)
        {
            var f = _mapper.Map<LicenseLevel>(dto);
            await _unitOfWork.LicenseLevelRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.LicenseLevelRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.LicenseLevelRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(LicenseLevelDto dto)
        {
            var ac = await _unitOfWork.LicenseLevelRepository.GetByIdAsync(dto.LicenseLevelId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.LicenseLevelRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.LicenseLevelId };
        }

        public async Task<ApiItemResponse<LicenseLevelDto>> GetAll(Pageable pageable)
        {

            var items = await _licenseLevelRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<LicenseLevelDto>
            {
                Data = _mapper.Map<List<LicenseLevelDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<LicenseLevelDto>> GetList()
        {
            var list = _mapper.Map<List<LicenseLevelDto>>(await _unitOfWork.LicenseLevelRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<LicenseLevelDto>> GetById(int id)
        {
            var item = await _unitOfWork.LicenseLevelRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<LicenseLevelDto>
            {
                Data = _mapper.Map<LicenseLevelDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetAccidentCauses(language);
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
