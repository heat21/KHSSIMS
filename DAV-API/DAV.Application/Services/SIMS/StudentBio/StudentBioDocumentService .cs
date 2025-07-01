using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Application.Services.VMSServices;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;

using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories;

using DAV.Domain.Repositories.SIMS.StudentBIo;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.GMSServices
{
    public class StudentBioDocumentService : IStudentBioDocumentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStudentBioDocumentRepository _StudentBioDocumentRepository;

        public StudentBioDocumentService(IUnitOfWork unitOfWork, IMapper mapper, IStudentBioDocumentRepository StudentBioDocumentRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _StudentBioDocumentRepository = StudentBioDocumentRepository;
        }


        public async Task<ResultMessageDto> Create(StudentBioDocumentDto dto)
        {
            var f = _mapper.Map<StudentBioDocument>(dto);
            await _unitOfWork.StudentBioDocumentRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ls = await _unitOfWork.StudentBioDocumentRepository.GetByIdAsync(id);

            if (ls != null)
            {
                await _unitOfWork.StudentBioDocumentRepository.DeleteAsync(ls);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(StudentBioDocumentDto dto)
        {
            var ls = await _unitOfWork.StudentBioDocumentRepository.GetByIdAsync(dto.StudentBioDocumentId);

            if (ls != null)
            {
                _mapper.Map(dto, ls);
                await _unitOfWork.StudentBioDocumentRepository.UpdateAsync(ls);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ls.StudentBioDocumentId };
        }

        public async Task<ApiItemResponse<StudentBioDocumentDto>> GetAll(Pageable pageable)
        {

            var items = await _StudentBioDocumentRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<StudentBioDocumentDto>
            {
                Data = _mapper.Map<List<StudentBioDocumentDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<StudentBioDocumentDto>> GetList()
        {
            var list = _mapper.Map<List<StudentBioDocumentDto>>(await _unitOfWork.StudentBioDocumentRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<StudentBioDocumentDto>> GetById(int id)
        {
            var item = await _unitOfWork.StudentBioDocumentRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<StudentBioDocumentDto>
            {
                Data = _mapper.Map<StudentBioDocumentDto>(item)
            };

            return apiItemResponse;
        }

      
    }
}