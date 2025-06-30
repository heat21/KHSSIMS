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
    public class CompanyMadeService : ICompanyMadeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICompanyMadeRepository _companyMadeRepository;

        public CompanyMadeService(IUnitOfWork unitOfWork, IMapper mapper, ICompanyMadeRepository companyMadeRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _companyMadeRepository = companyMadeRepository;
        }


        public async Task<ResultMessageDto> Create(CompanyMadeDto dto)
        {
            var cmm = _mapper.Map<CompanyMade>(dto);
            await _unitOfWork.CompanyMadeRepository.CreateAsync(cmm);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var cmm = await _unitOfWork.CompanyMadeRepository.GetByIdAsync(id);

            if (cmm != null)
            {
                await _unitOfWork.CompanyMadeRepository.DeleteAsync(cmm);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(CompanyMadeDto dto)
        {
            var cmm = await _unitOfWork.CompanyMadeRepository.GetByIdAsync(dto.CompanyMadeId);

            if (cmm != null)
            {
                _mapper.Map(dto, cmm);
                await _unitOfWork.CompanyMadeRepository.UpdateAsync(cmm);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = cmm.CompanyMadeId };
        }

        public async Task<ApiItemResponse<CompanyMadeDto>> GetAll(Pageable pageable)
        {

            var items = await _companyMadeRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<CompanyMadeDto>
            {
                Data = _mapper.Map<List<CompanyMadeDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<CompanyMadeDto>> GetList()
        {
            var list = _mapper.Map<List<CompanyMadeDto>>(await _unitOfWork.CompanyMadeRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<CompanyMadeDto>> GetById(int id)
        {
            var item = await _unitOfWork.CompanyMadeRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<CompanyMadeDto>
            {
                Data = _mapper.Map<CompanyMadeDto>(item)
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
