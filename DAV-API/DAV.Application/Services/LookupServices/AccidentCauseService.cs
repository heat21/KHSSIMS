//using AutoMapper;
//using DAV.Application.Common;
//using DAV.Application.Common.ApiResponse;
//using DAV.Application.Dtos;
//using DAV.Domain.Common;
//using DAV.Domain.Common.Pagination;
//using DAV.Domain.Common.UnitOfWork;
//using DAV.Domain.Models;
//using DAV.Domain.ReadModel;
//using DAV.Domain.Repositories;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DAV.Application.Services.LookupServices
//{
//    public class AccidentCauseService : IAccidentCauseService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;
//        private readonly IAccidentCauseRepository _accidentCauseRepository;

//        public AccidentCauseService(IUnitOfWork unitOfWork, IMapper mapper, IAccidentCauseRepository accidentCauseRepository)
//        {
//            _unitOfWork = unitOfWork;
//            _mapper = mapper;
//            _accidentCauseRepository = accidentCauseRepository;
//        }


//        public async Task<ResultMessageDto> Create(AccidentCauseDto dto)
//        {
//            var f = _mapper.Map<AccidentCause>(dto);
//            await _unitOfWork.AccidentCauseRepository.CreateAsync(f);

//            return new ResultMessageDto() { Message = "Item is created successfully" };
//        }

//        public async Task<ResultMessageDto> Delete(int id)
//        {
//            var ac = await _unitOfWork.AccidentCauseRepository.GetByIdAsync(id);

//            if (ac != null)
//            {
//                await _unitOfWork.AccidentCauseRepository.DeleteAsync(ac);
//            }
//            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
//        }

//        public async Task<ResultMessageDto> Edit(AccidentCauseDto dto)
//        {
//            var ac = await _unitOfWork.AccidentCauseRepository.GetByIdAsync(dto.AccidentCauseId);

//            if (ac != null)
//            {
//                _mapper.Map(dto, ac);
//                await _unitOfWork.AccidentCauseRepository.UpdateAsync(ac);
//            }
//            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ac.AccidentCauseId };
//        }

//        public async Task<ApiItemResponse<AccidentCauseDto>> GetAll(Pageable pageable)
//        {

//            var items = await _accidentCauseRepository.GetPageable(pageable);

//            var apiItemResponse = new ApiItemResponse<AccidentCauseDto>
//            {
//                Data = _mapper.Map<List<AccidentCauseDto>>(items.Content),

//                Meta = new Meta
//                {
//                    Pagination = _mapper.Map<Pagination>(items)
//                }
//            };

//            return apiItemResponse;
//        }

//        public async Task<IReadOnlyList<AccidentCauseDto>> GetList()
//        {
//            var list = _mapper.Map<List<AccidentCauseDto>>(await _unitOfWork.AccidentCauseRepository.GetAsync());
//            return list;
//        }

//        public async Task<ApiDetailResponse<AccidentCauseDto>> GetById(int id)
//        {
//            var item = await _unitOfWork.AccidentCauseRepository.GetByIdAsync(id);

//            var apiItemResponse = new ApiDetailResponse<AccidentCauseDto>
//            {
//                Data = _mapper.Map<AccidentCauseDto>(item)
//            };

//            return apiItemResponse;
//        }

//        public ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language)
//        {
//            try
//            {
//                var ho = _lookUpRepository.GetAccidentCauses(language);
//                var how = _mapper.Map<List<LookUpReadModel>>(ho);
//                var apiItemResponse = new ApiDetailResponse<List<LookUpReadModel>>
//                {
//                    Data = how
//                };
//                return apiItemResponse;
//            }
//            catch (Exception ex)
//            {

//                throw new Exception(ex.Message);
//            }
//        }
//    }
//}
