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
using DAV.Domain.Specifications;

namespace DAV.Application.Services.Settings
{
	public class PaymentOrderService : IPaymentOrderService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IPaymentOrderRepository _paymentOrderRepository;
		private readonly IPaymentOrderDetailRepository _paymentOrderDetailRepository;

		public PaymentOrderService(IUnitOfWork unitOfWork, IMapper mapper, IPaymentOrderRepository PaymentOrderRepository, IPaymentOrderDetailRepository paymentOrderDetailRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_paymentOrderRepository = PaymentOrderRepository;
			_paymentOrderDetailRepository = paymentOrderDetailRepository;
		}


		public async Task<ResultMessageDto> Create(PaymentOrderDto dto)
		{
			var f = _mapper.Map<PaymentOrder>(dto);
			var details = _mapper.Map<List<PaymentOrderDetail>>(dto.PaymentOrderDetails);
			//await _unitOfWork.PaymentOrderRepository.CreateAsync(f);
			var entity = await _unitOfWork.PaymentOrderRepository.CreateAndGetAsync(f);

			//if (entity != null && entity.PaymentOrderId != 0)
			//{
			//	foreach (var item in details)
			//	{
			//		item.PaymentOrderId = entity.PaymentOrderId;
			//		await _paymentOrderDetailRepository.CreateAsync(item);
			//	}
			//}

			return new ResultMessageDto() { Message = $"Payment order created successfully. Your order number is {entity?.PaymentOrderId:D7}", Id = entity?.PaymentOrderId ?? 0 };
		}

		public async Task<ResultMessageDto> Delete(int id)
		{
			var po = await _unitOfWork.PaymentOrderRepository.GetByIdAsync(id);

			if (po != null)
			{
				await _unitOfWork.PaymentOrderRepository.DeleteAsync(po);
			}
			return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
		}

		public async Task<ResultMessageDto> Edit(PaymentOrderDto dto)
		{
			var po = await _unitOfWork.PaymentOrderRepository.GetByIdAsync(dto.PaymentOrderId);

			if (po != null)
			{
				_mapper.Map(dto, po);
				await _unitOfWork.PaymentOrderRepository.UpdateAsync(po);
			}
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = po.PaymentOrderId };
		}

		public async Task<ApiItemResponse<PaymentOrderDto>> GetAll(Pageable pageable)
		{

			var items = await _paymentOrderRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<PaymentOrderDto>
			{
				Data = _mapper.Map<List<PaymentOrderDto>>(items.Content),

				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}
		public async Task<ApiItemResponse<PaymentOrderDto>> GetAll(Pageable pageable, PaymentCategory category, int? paymentOrderId, string? paymentReference, DateTime? date)
		{
			var items = await _paymentOrderRepository.GetPageable(pageable, category, paymentOrderId, paymentReference, date);
			var ordersDto = items.Content.Select(p => new PaymentOrderDto
			{
				PaymentReference = p.PaymentReference,
				Amount = p.Amount,
				CreatedBy = p.CreatedBy,
				Date = p.Date,
				ApplicableDateFrom = p.ApplicableDateFrom,
				ApplicableDateTo = p.ApplicableDateTo,
				CreatedDate = p.CreatedDate,
				IsPaid = p.IsPaid,
				ModifiedBy = p.ModifiedBy,
				ModifiedDate = p.ModifiedDate,
				PaymentCategory = p.PaymentCategory,
				PaymentOrderId = p.PaymentOrderId,
				ReceivedBy = p.ReceivedBy,
				ReceivedOn = p.ReceivedOn,
				SourceId = p.SourceId,
				Remark = p.Remark,
				PaymentOrderTypeId = p.PaymentOrderTypeId,
				PaymentOrderTypeDescription = p.PaymentOrderType.Description,
				PaymentOrderTypeLocalDescription = p.PaymentOrderType.LocalLanguageDescription,
				PaymentSubCategory = p.PaymentSubCategory,
				SubSourceId = p.SubSourceId,
			})
				.ToList();
			var apiItemResponse = new ApiItemResponse<PaymentOrderDto>
			{
				//Data = _mapper.Map<List<PaymentOrderDto>>(items.Content),
				Data = ordersDto,
				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}

		public async Task<IReadOnlyList<PaymentOrderDto>> GetList()
		{
			var list = _mapper.Map<List<PaymentOrderDto>>(await _unitOfWork.PaymentOrderRepository.GetAsync())
				.OrderByDescending(p => p.PaymentOrderId)
				.ToList();
			return list;
		}
		public async Task<IReadOnlyList<PaymentOrderDto>> GetListByCategory(PaymentCategory category)
		{
			var spec = new BaseSpecification<PaymentOrder>(o => o.PaymentCategory == category);
			var orders = _mapper.Map<List<PaymentOrderDto>>(await _unitOfWork.PaymentOrderRepository.ListAsync(spec))
				.OrderByDescending(p => p.PaymentOrderId)
				.ToList();
			return orders;
		}
		public async Task<IReadOnlyList<PaymentOrderDto>> GetListByCategoryAndSourceId(PaymentCategory category, int sourceId)
		{
			var spec = new BaseSpecification<PaymentOrder>(o => o.PaymentCategory == category && o.SourceId == sourceId);
			var orders = _mapper.Map<List<PaymentOrderDto>>(await _unitOfWork.PaymentOrderRepository.ListAsync(spec))
				.OrderByDescending(p => p.PaymentOrderId)
				.ToList();
			return orders;
		}

		public async Task<ApiDetailResponse<PaymentOrderDto>> GetById(int id)
		{
			var item = await _unitOfWork.PaymentOrderRepository.GetByIdAsync(id);

			var apiItemResponse = new ApiDetailResponse<PaymentOrderDto>
			{
				Data = _mapper.Map<PaymentOrderDto>(item)
			};

			return apiItemResponse;
		}
		public async Task<PaymentOrder> GetOrderById(int id)
		{
			var item = await _unitOfWork.PaymentOrderRepository.GetByIdAsync(id);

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
