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
    public class LetterRequestingRegistrationService : ILetterRequestingRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILetterRequestingRegistrationRepository _LetterRequestingRegistrationRepository;

        public LetterRequestingRegistrationService(IUnitOfWork unitOfWork, IMapper mapper, ILetterRequestingRegistrationRepository LetterRequestingRegistrationRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _LetterRequestingRegistrationRepository = LetterRequestingRegistrationRepository;
        }


        public async Task<ResultMessageDto> Create(LetterRequestingRegistrationDto dto)
        {
            var f = _mapper.Map<LetterRequestingRegistration>(dto);
            await _unitOfWork.LetterRequestingRegistrationRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var lrr = await _unitOfWork.LetterRequestingRegistrationRepository.GetByIdAsync(id);

            if (lrr != null)
            {
                await _unitOfWork.LetterRequestingRegistrationRepository.DeleteAsync(lrr);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(LetterRequestingRegistrationDto dto)
        {
            var lrr = await _unitOfWork.LetterRequestingRegistrationRepository.GetByIdAsync(dto.LetterRequestingRegistrationId);

            if (lrr != null)
            {
                _mapper.Map(dto, lrr);
                await _unitOfWork.LetterRequestingRegistrationRepository.UpdateAsync(lrr);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = lrr.LetterRequestingRegistrationId };
        }

        public async Task<ApiItemResponse<LetterRequestingRegistrationDto>> GetAll(Pageable pageable)
        {

            var items = await _LetterRequestingRegistrationRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<LetterRequestingRegistrationDto>
            {
                Data = _mapper.Map<List<LetterRequestingRegistrationDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<LetterRequestingRegistrationDto>> GetList()
        {
            var list = _mapper.Map<List<LetterRequestingRegistrationDto>>(await _unitOfWork.LetterRequestingRegistrationRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<LetterRequestingRegistrationDto>> GetById(int id)
        {
            var item = await _unitOfWork.LetterRequestingRegistrationRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<LetterRequestingRegistrationDto>
            {
                Data = _mapper.Map<LetterRequestingRegistrationDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetLetterRequestingRegistrations(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetLetterRequestingRegistrations(language);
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
