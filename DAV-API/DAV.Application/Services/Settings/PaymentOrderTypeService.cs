using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.VMS;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using DAV.Domain.Repositories.Settings;

namespace DAV.Application.Services.Settings
{
    public class PaymentOrderTypeService : IPaymentOrderTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPaymentOrderTypeRepository _PaymentOrderTypeRepository;
        private readonly IPaymentOrderDetailRepository _PaymentOrderDetailRepository;

        public PaymentOrderTypeService(IUnitOfWork unitOfWork, IMapper mapper, IPaymentOrderTypeRepository PaymentOrderTypeRepository, IPaymentOrderDetailRepository paymentOrderDetailRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _PaymentOrderTypeRepository = PaymentOrderTypeRepository;
            _PaymentOrderDetailRepository = paymentOrderDetailRepository;
        }


        public async Task<ResultMessageDto> Create(PaymentOrderTypeDto dto)
        {
            var f = _mapper.Map<PaymentOrderType>(dto);
            await _unitOfWork.PaymentOrderTypeRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var po = await _unitOfWork.PaymentOrderTypeRepository.GetByIdAsync(id);

            if (po != null)
            {
                await _unitOfWork.PaymentOrderTypeRepository.DeleteAsync(po);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(PaymentOrderTypeDto dto)
        {
            var po = await _unitOfWork.PaymentOrderTypeRepository.GetByIdAsync(dto.PaymentOrderTypeId);

            if (po != null)
            {
                _mapper.Map(dto, po);
                await _unitOfWork.PaymentOrderTypeRepository.UpdateAsync(po);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = po.PaymentOrderTypeId };
        }

        public async Task<ApiItemResponse<PaymentOrderTypeDto>> GetAll(Pageable pageable, string? code, string? description, int paymentCategory = -1)
        {
            var orderDetails = await _PaymentOrderDetailRepository
                .GetAsync();
            var items = await _PaymentOrderTypeRepository.GetPageable(pageable, code, description, paymentCategory);
            var data = items
                .Content
                .Select(pt => new PaymentOrderTypeDto
                {
                    Code = pt.Code,
                    Amount = pt.Amount,
                    Description = pt.Description,
                    IsActive = pt.IsActive,
                    PaymentOrderTypeId = pt.PaymentOrderTypeId,
                    PaymentCategory = pt.PaymentCategory,
                    PaymentSubCategory = pt.PaymentSubCategory,
                    LocalLanguageDescription = pt.LocalLanguageDescription,
                    HasReference = pt.PaymentOrders.Any() || orderDetails.Any(od => od.PaymentOrderTypeId == pt.PaymentOrderTypeId)
                })
                .ToList();
            var apiItemResponse = new ApiItemResponse<PaymentOrderTypeDto>
            {
                //Data = _mapper.Map<List<PaymentOrderTypeDto>>(items.Content),
                Data = data,

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<PaymentOrderTypeDto>> GetList()
        {
            var list = _mapper.Map<List<PaymentOrderTypeDto>>(await _unitOfWork.PaymentOrderTypeRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<PaymentOrderTypeDto>> GetById(int id)
        {
            var item = await _unitOfWork.PaymentOrderTypeRepository.GetById(id);
            var orderDetails = await _PaymentOrderDetailRepository
               .GetByPaymentOrderTypeId(id);
            var dto = _mapper.Map<PaymentOrderTypeDto>(item);
            dto.HasReference = item.PaymentOrders.Any() || orderDetails.Any();

            var apiItemResponse = new ApiDetailResponse<PaymentOrderTypeDto>
            {
                Data  = dto
            };

            return apiItemResponse;
        }
        public async Task<PaymentOrderType> GetOrderTypeById(int id)
        {
            var item = await _unitOfWork.PaymentOrderTypeRepository.GetByIdAsync(id);

            return item;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetPaymentOrders(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetPaymentOrders(language);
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
