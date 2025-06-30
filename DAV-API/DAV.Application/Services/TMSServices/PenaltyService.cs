using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Domain;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Application.Dtos.TMS;
using DAV.Domain.Repositories.TMS;
using DAV.Domain.Models.TMS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Application.Services.TMSServices
{
    public class PenaltyService : IPenaltyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPenaltyRepository _penaltyRepository;

        public PenaltyService(IUnitOfWork unitOfWork, IMapper mapper, IPenaltyRepository penaltyRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _penaltyRepository = penaltyRepository;
        }

        public async Task<ResultMessageDto> Create(PenaltyDto dto)
        {
            try
            {
                var penalty = _mapper.Map<Penalty>(dto);
                await _unitOfWork.PenaltyRepository.CreateAsync(penalty);
                return new ResultMessageDto() { Message = "Item is created successfully" };
            }
            catch (Exception ex)
            {
                return new ResultMessageDto() { Message = $"Error creating item: {ex.Message}" };
            }
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            try
            {
                var penalty = await _unitOfWork.PenaltyRepository.GetByIdAsync(id);
                if (penalty != null)
                {
                    await _unitOfWork.PenaltyRepository.DeleteAsync(penalty);
                    return new ResultMessageDto() { Message = "Item is deleted successfully", Id = id };
                }
                return new ResultMessageDto() { Message = "Item not found", Id = id };
            }
            catch (Exception ex)
            {
                return new ResultMessageDto() { Message = $"Error deleting item: {ex.Message}", Id = id };
            }
        }

        public async Task<ResultMessageDto> Edit(PenaltyDto dto)
        {
            try
            {
                var penalty = await _unitOfWork.PenaltyRepository.GetByIdAsync(dto.PenaltyId);
                if (penalty != null)
                {
                    _mapper.Map(dto, penalty);
                    await _unitOfWork.PenaltyRepository.UpdateAsync(penalty);
                    return new ResultMessageDto() { Message = "Item is updated successfully", Id = penalty.PenaltyId };
                }
                return new ResultMessageDto() { Message = "Item not found", Id = dto.PenaltyId };
            }
            catch (Exception ex)
            {
                return new ResultMessageDto() { Message = $"Error updating item: {ex.Message}", Id = dto.PenaltyId };
            }
        }

        public async Task<ApiItemResponse<PenaltyDto>> GetAll(Pageable pageable)
        {
            try
            {
                var items = await _penaltyRepository.GetPageable(pageable);
                var apiItemResponse = new ApiItemResponse<PenaltyDto>
                {
                    Data = _mapper.Map<List<PenaltyDto>>(items.Content),
                    Meta = new Meta
                    {
                        Pagination = _mapper.Map<Pagination>(items)
                    }
                };
                return apiItemResponse;
            }
            catch (Exception ex)
            {
                return new ApiItemResponse<PenaltyDto>
                {
                    //ErrorMessage = $"Error fetching items: {ex.Message}"
                };
            }
        }

        public async Task<IReadOnlyList<PenaltyDto>> GetList()
        {
            try
            {
                var list = _mapper.Map<List<PenaltyDto>>(await _unitOfWork.PenaltyRepository.GetAsync());
                return list;
            }
            catch (Exception ex)
            {
                // Returning an empty list to handle the exception gracefully
                return new List<PenaltyDto>();
            }
        }

        public async Task<ApiDetailResponse<PenaltyDto>> GetById(int id)
        {
            try
            {
                var item = await _unitOfWork.PenaltyRepository.GetByIdAsync(id);
                var apiItemResponse = new ApiDetailResponse<PenaltyDto>
                {
                    Data = _mapper.Map<PenaltyDto>(item)
                };
                return apiItemResponse;
            }
            catch (Exception ex)
            {
                return new ApiDetailResponse<PenaltyDto>
                {
                    //ErrorMessage = $"Error fetching item: {ex.Message}"
                };
            }
        }
    }
}
