using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.SIMS.Assessment;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Repositories.SIMS.Assessment;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using System.ComponentModel;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public class TeacherService : ITeacherService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ITeacherRepository _TeacherRepository;



        public TeacherService(IUnitOfWork unitOfWork, IMapper mapper, ITeacherRepository TeacherRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _TeacherRepository = TeacherRepository;
        }


        public async Task<ResultMessageDto> Create(TeacherDto dto)
        {
            var f = _mapper.Map<Teacher>(dto);
            await _unitOfWork.TeacherRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.TeacherRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.TeacherRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(TeacherDto dto)
        {
            var ac = await _unitOfWork.TeacherRepository.GetByIdAsync(dto.TeacherId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.TeacherRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.TeacherId };
        }

        public async Task<ApiItemResponse<TeacherDto>> GetAll(Pageable pageable)
        {

            var items = await _TeacherRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<TeacherDto>
            {
                Data = _mapper.Map<List<TeacherDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<TeacherDto>> GetList()
        {
            var list = _mapper.Map<List<TeacherDto>>(await _unitOfWork.TeacherRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<TeacherDto>> GetById(int id)
		{
            var item = await _unitOfWork.TeacherRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<TeacherDto>
            {
                Data = _mapper.Map<TeacherDto>(item)
            };

            return apiItemResponse;
        }


	}
}
