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


namespace DAV.Application.Services.Settings
{
    public class LetterTemplatesService : ILetterTemplatesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILetterTemplatesRepository _LetterTemplatesRepository;

        public LetterTemplatesService(IUnitOfWork unitOfWork, IMapper mapper, ILetterTemplatesRepository LetterTemplatesRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _LetterTemplatesRepository = LetterTemplatesRepository;
        }


        public async Task<ResultMessageDto> Create(LetterTemplatesDto dto)
        {
            var f = _mapper.Map<LetterTemplates>(dto);
            await _unitOfWork.LetterTemplatesRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var lt = await _unitOfWork.LetterTemplatesRepository.GetByIdAsync(id);

            if (lt != null)
            {
                await _unitOfWork.LetterTemplatesRepository.DeleteAsync(lt);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(LetterTemplatesDto dto)
        {
            var lt = await _unitOfWork.LetterTemplatesRepository.GetByIdAsync(dto.LetterTemplatesId);

            if (lt != null)
            {
                _mapper.Map(dto, lt);
                await _unitOfWork.LetterTemplatesRepository.UpdateAsync(lt);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = lt.LetterTemplatesId };
        }

        public async Task<ApiItemResponse<LetterTemplatesDto>> GetAll(Pageable pageable)
        {

            var items = await _LetterTemplatesRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<LetterTemplatesDto>
            {
                Data = _mapper.Map<List<LetterTemplatesDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<LetterTemplatesDto>> GetList()
        {
            var list = _mapper.Map<List<LetterTemplatesDto>>(await _unitOfWork.LetterTemplatesRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<LetterTemplatesDto>> GetById(int id)
        {
            var item = await _unitOfWork.LetterTemplatesRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<LetterTemplatesDto>
            {
                Data = _mapper.Map<LetterTemplatesDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetLetterTemplatess(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetLetterTemplatess(language);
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
