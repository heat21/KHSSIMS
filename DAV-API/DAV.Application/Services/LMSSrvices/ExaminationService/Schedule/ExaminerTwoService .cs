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
using DAV.Domain.Repositories.LMS.Examination.Schedule;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination.Schedule;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Specifications;
using DAV.Client.Models.LMS.Examination;

namespace DAV.Application.Services.LMSSrvices.ExaminationService.Schedule
{



    public class ExaminerTwoService : IExaminerTwoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IExaminerRepository _examinerRepository;

        public ExaminerTwoService(IUnitOfWork unitOfWork, IMapper mapper, IExaminerRepository examinerRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _examinerRepository = examinerRepository;
        }


        public async Task<ResultMessageDto> Create(ExaminerTwoDto dto)
        {
            var f = _mapper.Map<ExaminerTwo>(dto);
            await _unitOfWork.ExaminerTwoRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ac = await _unitOfWork.ExaminerTwoRepository.GetByIdAsync(id);

            if (ac != null)
            {
                await _unitOfWork.ExaminerTwoRepository.DeleteAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(ExaminerTwoDto dto)
        {
            var ac = await _unitOfWork.ExaminerTwoRepository.GetByIdAsync(dto.ExaminerTwoId);

            if (ac != null)
            {
                _mapper.Map(dto, ac);
                await _unitOfWork.ExaminerTwoRepository.UpdateAsync(ac);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ExaminerTwoId };
        }

        public async Task<ApiItemResponse<ExaminerTwoDto>> GetAll(Pageable pageable)
        {

            var items = await _examinerRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<ExaminerTwoDto>
            {
                Data = _mapper.Map<List<ExaminerTwoDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<ExaminerTwoDto>> GetList()
        {
            var list = _mapper.Map<List<ExaminerTwoDto>>(await _unitOfWork.ExaminerTwoRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<ExaminerTwoDto>> GetById(int id)
        {
            var item = await _unitOfWork.ExaminerRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<ExaminerTwoDto>
            {
                Data = _mapper.Map<ExaminerTwoDto>(item)
            };

            return apiItemResponse;
        }



        //Task<ApiItemResponse<ExamScheduleDto>> IExamScheduleService.GetAll(Pageable pageable)
        //{
        //    throw new NotImplementedException();
        //}

        //public ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetAccidentCauses(language);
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

