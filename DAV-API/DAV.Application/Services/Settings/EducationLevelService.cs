using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.VMS;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using DAV.Domain.Repositories.Settings;
using DAV.Infrastructure.Persistence.Repositories.Settings;

namespace DAV.Application.Services.Settings
{
    public class EducationLevelService : IEducationLevelService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IEducationLevelRepository _EducationLevelRepository;

        public EducationLevelService(IUnitOfWork unitOfWork, IMapper mapper, IEducationLevelRepository EducationLevelRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _EducationLevelRepository = EducationLevelRepository;
        }


        public async Task<ResultMessageDto> Create(EducationLevelDto dto)
        {
            // Check if the Index already exists using FirstOrDefaultAsync
            var existingEducationLevel = await _unitOfWork.EducationLevelRepository
                .FindAsync(x => x.Index == dto.Index);

            if (existingEducationLevel != null)
            {
                return new ResultMessageDto()
                {
                    Message = "An Education Level with the same Index already exists."
                };
            }

            var newEducationLevel = _mapper.Map<EducationLevel>(dto);
            await _unitOfWork.EducationLevelRepository.CreateAsync(newEducationLevel);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }


        public async Task<ResultMessageDto> Delete(int id)
        {
            var lt = await _unitOfWork.EducationLevelRepository.GetByIdAsync(id);

            if (lt != null)
            {
                await _unitOfWork.EducationLevelRepository.DeleteAsync(lt);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(EducationLevelDto dto)
        {
            var lt = await _unitOfWork.EducationLevelRepository.GetByIdAsync(dto.EducationLevelId);

            if (lt != null)
            {
                _mapper.Map(dto, lt);
                await _unitOfWork.EducationLevelRepository.UpdateAsync(lt);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = lt.EducationLevelId };
        }

        public async Task<ApiItemResponse<EducationLevelDto>> GetAll(Pageable pageable)
        {

            var items = await _EducationLevelRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<EducationLevelDto>
            {
                Data = _mapper.Map<List<EducationLevelDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<EducationLevelDto>> GetList()
        {
            var list = _mapper.Map<List<EducationLevelDto>>(await _unitOfWork.EducationLevelRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<EducationLevelDto>> GetById(int id)
        {
            var item = await _unitOfWork.EducationLevelRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<EducationLevelDto>
            {
                Data = _mapper.Map<EducationLevelDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetLetterTypes(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetLetterTypes(language);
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
