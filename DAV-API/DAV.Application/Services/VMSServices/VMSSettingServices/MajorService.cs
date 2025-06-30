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
using Microsoft.EntityFrameworkCore;
using DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting;

namespace DAV.Application.Services.VMSServices.VMSSettingServices
{
    public class MajorService : IMajorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMajorRepository _MajorRepository;

        public MajorService(IUnitOfWork unitOfWork, IMapper mapper, IMajorRepository MajorRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _MajorRepository = MajorRepository;
        }


        public async Task<ResultMessageDto> Create(MajorDto dto)
        {
            var f = _mapper.Map<Major>(dto);
            await _unitOfWork.MajorRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var vm = await _unitOfWork.MajorRepository.GetByIdAsync(id);

            if (vm != null)
            {
                await _unitOfWork.MajorRepository.DeleteAsync(vm);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }
        public async Task<int?> GetMajorIdByCodeAsync(string majorCode)
        {
            return await _unitOfWork.MajorRepository.GetMajorIdByCodeAsync(majorCode);
        }
        public async Task<ResultMessageDto> Edit(MajorDto dto)
        {
            var vm = await _unitOfWork.MajorRepository.GetByIdAsync(dto.MajorId);

            if (vm != null)
            {
                _mapper.Map(dto, vm);
                await _unitOfWork.MajorRepository.UpdateAsync(vm);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = vm.MajorId };
        }

        public async Task<ApiItemResponse<MajorDto>> GetAll(Pageable pageable)
        {

            var items = await _MajorRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<MajorDto>
            {
                Data = _mapper.Map<List<MajorDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<MajorDto>> GetList()
        {
            var list = _mapper.Map<List<MajorDto>>(await _unitOfWork.MajorRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<MajorDto>> GetById(int id)
        {
            var item = await _unitOfWork.MajorRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<MajorDto>
            {
                Data = _mapper.Map<MajorDto>(item)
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
