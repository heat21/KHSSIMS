using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;

using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Application.Dtos.SIMS.StudentRegistration;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;

using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentRegistration;

using DAV.Domain.Repositories.SIMS.StudentBIo;
using DAV.Infrastructure.Persistence.Repositories.SIMS.StudentBIo;
using System.ComponentModel;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public class StudentReAdmissionService : IStudentReAdmissionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStudentReAdmissionRepository _StudentReAdmissionRepository;



        public StudentReAdmissionService(IUnitOfWork unitOfWork, IMapper mapper, IStudentReAdmissionRepository studentReAdmissionRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _StudentReAdmissionRepository = studentReAdmissionRepository;
        }


        public async Task<ResultMessageDto> Create(StudentReAdmissionDto dto)
        {
            var f = _mapper.Map<StudentReAdmission>(dto);
            await _unitOfWork.StudentReAdmissionRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.StudentReAdmissionRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.StudentReAdmissionRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(StudentReAdmissionDto dto)
        {
            var ac = await _unitOfWork.StudentReAdmissionRepository.GetByIdAsync(dto.StudentReAdmissionId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.StudentReAdmissionRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.StudentReAdmissionId};
        }

        public async Task<ApiItemResponse<StudentReAdmissionDto>> GetAll(Pageable pageable)
        {

            var items = await _StudentReAdmissionRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<StudentReAdmissionDto>
            {
                Data = _mapper.Map<List<StudentReAdmissionDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<StudentReAdmissionDto>> GetList()
        {
            var list = _mapper.Map<List<StudentReAdmissionDto>>(await _unitOfWork.StudentBioRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<StudentReAdmissionDto>> GetById(int id)
        {
            var item = await _unitOfWork.StudentBioRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<StudentReAdmissionDto>
            {
                Data = _mapper.Map<StudentReAdmissionDto>(item)
            };

            return apiItemResponse;
        }


    }
}
