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
    public class MinorService : IMinorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMinorRepository _MinorRepository;

        public MinorService(IUnitOfWork unitOfWork, IMapper mapper, IMinorRepository MinorRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _MinorRepository = MinorRepository;
        }


        public async Task<ResultMessageDto> Create(MinorDto dto)
        {
            var f = _mapper.Map<Minor>(dto);
            await _unitOfWork.MinorRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var vm = await _unitOfWork.MinorRepository.GetByIdAsync(id);

            if (vm != null)
            {
                await _unitOfWork.MinorRepository.DeleteAsync(vm);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(MinorDto dto)
        {
            var vm = await _unitOfWork.MinorRepository.GetByIdAsync(dto.MinorId);

            if (vm != null)
            {
                _mapper.Map(dto, vm);
                await _unitOfWork.MinorRepository.UpdateAsync(vm);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = vm.MinorId };
        }

        public async Task<ApiItemResponse<MinorDto>> GetAll(Pageable pageable)
        {

            var items = await _MinorRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<MinorDto>
            {
                Data = _mapper.Map<List<MinorDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<MinorDto>> GetList()
        {
            var list = _mapper.Map<List<MinorDto>>(await _unitOfWork.MinorRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<MinorDto>> GetById(int id)
        {
            var item = await _unitOfWork.MinorRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<MinorDto>
            {
                Data = _mapper.Map<MinorDto>(item)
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
