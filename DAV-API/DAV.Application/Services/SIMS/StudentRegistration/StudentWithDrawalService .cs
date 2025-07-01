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
using System.ComponentModel;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public class StudentWithDrawalService : IStudentWithDrawalService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStudentWithDrawalRepository _StudentWithDrawalRepository;



        public StudentWithDrawalService(IUnitOfWork unitOfWork, IMapper mapper, IStudentWithDrawalRepository StudentWithDrawalRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _StudentWithDrawalRepository = StudentWithDrawalRepository;
        }


        public async Task<ResultMessageDto> Create(StudentWithDrawalDto dto)
        {
            var f = _mapper.Map<StudentWithDrawal>(dto);
            await _unitOfWork.StudentWithDrawalRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.StudentWithDrawalRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.StudentWithDrawalRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(StudentWithDrawalDto dto)
        {
            var ac = await _unitOfWork.StudentWithDrawalRepository.GetByIdAsync(dto.StudentWithDrawalId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.StudentWithDrawalRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.StudentWithDrawalId };
        }

        public async Task<ApiItemResponse<StudentWithDrawalDto>> GetAll(Pageable pageable)
        {

            var items = await _StudentWithDrawalRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<StudentWithDrawalDto>
            {
                Data = _mapper.Map<List<StudentWithDrawalDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<StudentWithDrawalDto>> GetList()
        {
            var list = _mapper.Map<List<StudentWithDrawalDto>>(await _unitOfWork.StudentWithDrawalRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<StudentWithDrawalDto>> GetById(int id)
        {
            var item = await _unitOfWork.StudentWithDrawalRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<StudentWithDrawalDto>
            {
                Data = _mapper.Map<StudentWithDrawalDto>(item)
            };

            return apiItemResponse;
        }


    }
}
