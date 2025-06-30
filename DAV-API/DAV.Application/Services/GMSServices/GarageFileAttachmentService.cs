using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GMS;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.VMSServices;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.GMS;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.GMS;
using DAV.Infrastructure.Persistence.Repositories.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.GMSServices
{
    public class GarageFileAttachmentService : IGarageFileAttachmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IGarageFileAttachmentRepository _FileAttachmentRepository;

        public GarageFileAttachmentService(IUnitOfWork unitOfWork, IMapper mapper, IGarageFileAttachmentRepository FileAttachmentRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _FileAttachmentRepository = FileAttachmentRepository;
        }


        public async Task<ResultMessageDto> Create(GarageFileAttachmentDto dto)
        {
            var f = _mapper.Map<GarageFileAttachment>(dto);
            await _unitOfWork.GarageFileAttachmentRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ls = await _unitOfWork.GarageFileAttachmentRepository.GetByIdAsync(id);

            if (ls != null)
            {
                await _unitOfWork.GarageFileAttachmentRepository.DeleteAsync(ls);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(GarageFileAttachmentDto dto)
        {
            var ls = await _unitOfWork.GarageFileAttachmentRepository.GetByIdAsync(dto.GarageFileAttachmentId);

            if (ls != null)
            {
                _mapper.Map(dto, ls);
                await _unitOfWork.GarageFileAttachmentRepository.UpdateAsync(ls);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ls.GarageFileAttachmentId };
        }

        public async Task<ApiItemResponse<GarageFileAttachmentDto>> GetAll(Pageable pageable)
        {

            var items = await _FileAttachmentRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<GarageFileAttachmentDto>
            {
                Data = _mapper.Map<List<GarageFileAttachmentDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<GarageFileAttachmentDto>> GetList()
        {
            var list = _mapper.Map<List<GarageFileAttachmentDto>>(await _unitOfWork.GarageFileAttachmentRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<GarageFileAttachmentDto>> GetById(int id)
        {
            var item = await _unitOfWork.GarageFileAttachmentRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<GarageFileAttachmentDto>
            {
                Data = _mapper.Map<GarageFileAttachmentDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetLetterServices(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetLetterServices(language);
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