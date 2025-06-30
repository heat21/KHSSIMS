using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories.LMS.Examination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public class ExamCodeService : IExamCodeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IExamCodeRepository _examCodeRepository;

        public ExamCodeService(IUnitOfWork unitOfWork, IMapper mapper, IExamCodeRepository examCodeRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _examCodeRepository = examCodeRepository;
        }


        public async Task<ResultMessageDto> Create(ExamCodeDto dto)
        {
            var f = _mapper.Map<ExamCode>(dto);
            await _unitOfWork.ExamCodeRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.ExamCodeRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.ExamCodeRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ExamCodeDto dto)
        {
            var ac = await _unitOfWork.ExamCodeRepository.GetByIdAsync(dto.ExamCodeId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.ExamCodeRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ExamCodeId };
        }

        public async Task<ApiItemResponse<ExamCodeDto>> GetAll(Pageable pageable)
        {

            var items = await _examCodeRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ExamCodeDto>
            {
                Data = _mapper.Map<List<ExamCodeDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ExamCodeDto>> GetList()
        {
            var list = _mapper.Map<List<ExamCodeDto>>(await _unitOfWork.ExamPlaceRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<ExamCodeDto>> GetById(int id)
        {
            var item = await _unitOfWork.ExamPlaceRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ExamCodeDto>
            {
                Data = _mapper.Map<ExamCodeDto>(item)
            };

            return apiItemResponse;
        }
    }
}
