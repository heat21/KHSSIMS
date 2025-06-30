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
//    public class AccidentTypeService : IAccidentTypeService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;
//        private readonly IAccidentTypeRepository _accidentTypeRepository;

//        public AccidentTypeService(IUnitOfWork unitOfWork, IMapper mapper, IAccidentTypeRepository accidentTypeRepository)
//        {
//            _unitOfWork = unitOfWork;
//            _mapper = mapper;
//            _accidentTypeRepository = accidentTypeRepository;
//        }

//        public async Task<ResultMessageDto> Create(AccidentTypeDto dto)
//        {
//            var at = _mapper.Map<AccidentType>(dto);
//            await _unitOfWork.AccidentTypeRepository.CreateAsync(at);

//            return new ResultMessageDto() {IsSuccess = true, Message = "Item is created successfully" };
//        }

//        public async Task<ResultMessageDto> Delete(int id)
//        {
//            var at = await _unitOfWork.AccidentTypeRepository.GetByIdAsync(id);

//            if (at != null)
//            {
//                await _unitOfWork.AccidentTypeRepository.DeleteAsync(at);
//            }
//            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
//        }

//        public async Task<ResultMessageDto> Edit(AccidentTypeDto dto)
//        {
//            var at = await _unitOfWork.AccidentTypeRepository.GetByIdAsync(dto.AccidentTypeId);

//            if (at != null)
//            {
//                _mapper.Map(dto, at);
//                await _unitOfWork.AccidentTypeRepository.UpdateAsync(at);
//            }
//            return new ResultMessageDto() { Message = "Item is updated successfully", Id = at.AccidentTypeId };
//        }

//        public async Task<ApiItemResponse<AccidentTypeDto>> GetAll(Pageable pageable)
//        {

//            var items = await _accidentTypeRepository.GetPageable(pageable);

//            var apiItemResponse = new ApiItemResponse<AccidentTypeDto>
//            {
//                Data = _mapper.Map<List<AccidentTypeDto>>(items.Content),

//                Meta = new Meta
//                {
//                    Pagination = _mapper.Map<Pagination>(items)
//                }
//            };

//            return apiItemResponse;
//        }

//        public async Task<IReadOnlyList<AccidentTypeDto>> GetList()
//        {
//            var list = _mapper.Map<List<AccidentTypeDto>>(await _unitOfWork.AccidentTypeRepository.GetAsync());
//            return list;
//        }

//        public async Task<ApiDetailResponse<AccidentTypeDto>> GetById(int id)
//        {
//            var item = await _unitOfWork.AccidentTypeRepository.GetByIdAsync(id);

//            var apiItemResponse = new ApiDetailResponse<AccidentTypeDto>
//            {
//                Data = _mapper.Map<AccidentTypeDto>(item)
//            };

//            return apiItemResponse;
//        }

//        //public ApiDetailResponse<List<LookUpReadModel>> GetAccidentTypes(string language)
//        //{
//        //    try
//        //    {
//        //        var ho = _lookUpRepository.GetAccidentTypes(language);
//        //        var how = _mapper.Map<List<LookUpReadModel>>(ho);
//        //        var apiItemResponse = new ApiDetailResponse<List<LookUpReadModel>>
//        //        {
//        //            Data = how
//        //        };
//        //        return apiItemResponse;
//        //    }
//        //    catch (Exception ex)
//        //    {

//        //        throw new Exception(ex.Message);
//        //    }
//        //}
//    }
//}
