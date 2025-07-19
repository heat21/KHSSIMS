using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;

using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;

using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;

using DAV.Domain.Repositories.SIMS.StudentBIo;
using System.ComponentModel;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public class StudentBioService : IStudentBioService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStudentBioRepository _StudentBioRepository;



        public StudentBioService(IUnitOfWork unitOfWork, IMapper mapper, IStudentBioRepository StudentBioRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _StudentBioRepository = StudentBioRepository;
        }


        public async Task<ResultMessageDto> Create(StudentBioDto dto)
        {
            var f = _mapper.Map<StudentBio>(dto);
            await _unitOfWork.StudentBioRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.StudentBioRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.StudentBioRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(StudentBioDto dto)
        {
            var ac = await _unitOfWork.StudentBioRepository.GetByIdAsync(dto.StudentBioId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.StudentBioRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.StudentBioId };
        }

        public async Task<ApiItemResponse<StudentBioDto>> GetAll(Pageable pageable)
        {

            var items = await _StudentBioRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<StudentBioDto>
            {
                Data = _mapper.Map<List<StudentBioDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<StudentBioDto>> GetList()
        {
            var list = _mapper.Map<List<StudentBioDto>>(await _unitOfWork.StudentBioRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<StudentBioDto>> GetById(int id)
        {
            var item = await _unitOfWork.StudentBioRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<StudentBioDto>
            {
                Data = _mapper.Map<StudentBioDto>(item)
            };

            return apiItemResponse;
        }
        public async Task<IReadOnlyList<StudentBioDto>> GetListById(int id)
        {
            var list = new List<StudentBioDto>();
            var item = await _unitOfWork.StudentBioRepository.GetByIdAsync(id);

            if (item is not null)
            {
                var data = _mapper.Map<StudentBioDto>(item);
                list.Add(data);
            }

            return list;
        }

    }
}
