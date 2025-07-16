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
    public class TeacherCourseAssignService : ITeacherCourseAssignService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ITeacherCourseAssignRepository _TeacherCourseAssignRepository;



        public TeacherCourseAssignService(IUnitOfWork unitOfWork, IMapper mapper, ITeacherCourseAssignRepository TeacherCourseAssignRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _TeacherCourseAssignRepository = TeacherCourseAssignRepository;
        }


        public async Task<ResultMessageDto> Create(TeacherCourseAssignDto dto)
        {
            var f = _mapper.Map<TeacherCourseAssign>(dto);
            await _unitOfWork.TeacherCourseAssignRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.TeacherCourseAssignRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.TeacherCourseAssignRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(TeacherCourseAssignDto dto)
        {
            var ac = await _unitOfWork.TeacherCourseAssignRepository.GetByIdAsync(dto.TeacherId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.TeacherCourseAssignRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.TeacherId };
        }

        public async Task<ApiItemResponse<TeacherCourseAssignDto>> GetAll(Pageable pageable)
        {

            var items = await _TeacherCourseAssignRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<TeacherCourseAssignDto>
            {
                Data = _mapper.Map<List<TeacherCourseAssignDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<TeacherCourseAssignDto>> GetList()
        {
            var list = _mapper.Map<List<TeacherCourseAssignDto>>(await _unitOfWork.TeacherCourseAssignRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<TeacherCourseAssignDto>> GetById(int id)
		{
            var item = await _unitOfWork.TeacherCourseAssignRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<TeacherCourseAssignDto>
            {
                Data = _mapper.Map<TeacherCourseAssignDto>(item)
            };

            return apiItemResponse;
        }


	}
}
