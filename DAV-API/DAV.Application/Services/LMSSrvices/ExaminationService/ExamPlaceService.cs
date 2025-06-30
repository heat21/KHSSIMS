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
    public class ExamPlaceService: IExamPlaceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IExamPlaceRepository _examPlaceRepository;

        public ExamPlaceService(IUnitOfWork unitOfWork, IMapper mapper, IExamPlaceRepository examPlaceRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _examPlaceRepository = examPlaceRepository;
        }


        public async Task<ResultMessageDto> Create(ExamPlaceDto dto)
        {
            var f = _mapper.Map<ExamPlace>(dto);
            await _unitOfWork.ExamPlaceRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.ExamPlaceRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.ExamPlaceRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ExamPlaceDto dto)
        {
            var ac = await _unitOfWork.ExamPlaceRepository.GetByIdAsync(dto.ExamPlaceId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.ExamPlaceRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ExamPlaceId };
        }

        public async Task<ApiItemResponse<ExamPlaceDto>> GetAll(Pageable pageable)
        {

            var items = await _examPlaceRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ExamPlaceDto>
            {
                Data = _mapper.Map<List<ExamPlaceDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ExamPlaceDto>> GetList()
        {
            var list = _mapper.Map<List<ExamPlaceDto>>(await _unitOfWork.ExamPlaceRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<ExamPlaceDto>> GetById(int id)
        {
            var item = await _unitOfWork.ExamPlaceRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ExamPlaceDto>
            {
                Data = _mapper.Map<ExamPlaceDto>(item)
            };

            return apiItemResponse;
        }
    }
}
