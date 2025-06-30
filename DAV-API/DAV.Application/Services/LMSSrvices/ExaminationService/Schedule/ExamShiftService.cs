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
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Common.Pagination;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination.Schedule;

namespace DAV.Application.Services.LMSSrvices.ExaminationService.Schedule
{
   
    

    
        public class ExamShiftService : IExamShiftService
        {
            private readonly IUnitOfWork _unitOfWork;
            private readonly IMapper _mapper;
            private readonly IExamShiftRepository _examShiftRepository;

            public ExamShiftService(IUnitOfWork unitOfWork, IMapper mapper, IExamShiftRepository examShiftRepository)
            {
                _unitOfWork = unitOfWork;
                _mapper = mapper;
            _examShiftRepository =examShiftRepository;
            }



        public async Task<ResultMessageDto> Create(ExamShiftDto dto)
        {
            var f = _mapper.Map<ExamShift>(dto);
            await _unitOfWork.ExamShiftRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
            {
                var ac = await _unitOfWork.ExamShiftRepository.GetByIdAsync(id);

                if (ac != null)
                {
                    await _unitOfWork.ExamShiftRepository.DeleteAsync(ac);
                }
                return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
            }

            public async Task<ResultMessageDto> Edit(ExamShiftDto dto)
            {
                var ac = await _unitOfWork.ExamShiftRepository.GetByIdAsync(dto.ExamShiftId);

                if (ac != null)
                {
                    _mapper.Map(dto, ac);
                    await _unitOfWork.ExamShiftRepository.UpdateAsync(ac);
                }
                return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.ExamShiftId };
            }

            public async Task<ApiItemResponse<ExamShiftDto>> GetAll(Pageable pageable)
        {

                var items = await _examShiftRepository.GetPageable(pageable);

                var apiItemResponse = new ApiItemResponse<ExamShiftDto>
                {
                    Data = _mapper.Map<List<ExamShiftDto>>(items.Content),

                    Meta = new Meta
                    {
                        Pagination = _mapper.Map<Pagination>(items)
                    }
                };

                return apiItemResponse;
            }

            public async Task<IReadOnlyList<ExamShiftDto>> GetList()
            {
                var list = _mapper.Map<List<ExamShiftDto>>(await _unitOfWork.ExamShiftRepository.GetAsync());
                return list;
            }

            public async Task<ApiDetailResponse<ExamShiftDto>> GetById(int id)
            {
                var item = await _unitOfWork.ExamShiftRepository.GetByIdAsync(id);

                var apiItemResponse = new ApiDetailResponse<ExamShiftDto>
                {
                    Data = _mapper.Map<ExamShiftDto>(item)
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



