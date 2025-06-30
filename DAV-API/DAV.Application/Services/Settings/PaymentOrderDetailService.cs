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
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Specifications;

namespace DAV.Application.Services.Settings
{
	public class PaymentOrderDetailService : IPaymentOrderDetailService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IPaymentOrderDetailRepository _paymentOrderDetailRepository;
		private readonly IPaymentOrderRepository _paymentOrderRepository;

		public PaymentOrderDetailService(IUnitOfWork unitOfWork, IMapper mapper, IPaymentOrderDetailRepository paymentOrderDetailRepository, IPaymentOrderRepository paymentOrderRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_paymentOrderDetailRepository = paymentOrderDetailRepository;
			_paymentOrderRepository = paymentOrderRepository;
		}


		public async Task<ResultMessageDto> Create(PaymentOrderDetailDto dto)
		{
			var f = _mapper.Map<PaymentOrderDetail>(dto);
			await _unitOfWork.PaymentOrderDetailRepository.CreateAsync(f);

			return new ResultMessageDto() { Message = "Item is created successfully" };
		}

		public async Task<ResultMessageDto> Delete(int id)
		{
			var po = await _unitOfWork.PaymentOrderDetailRepository.GetByIdAsync(id);

			if (po != null)
			{
				await _unitOfWork.PaymentOrderDetailRepository.DeleteAsync(po);
			}
			return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
		}

		public async Task<ResultMessageDto> Edit(PaymentOrderDetailDto dto)
		{
			var po = await _unitOfWork.PaymentOrderDetailRepository.GetByIdAsync(dto.PaymentOrderId);

			if (po != null)
			{
				_mapper.Map(dto, po);
				await _unitOfWork.PaymentOrderDetailRepository.UpdateAsync(po);
			}
			return new ResultMessageDto() { Message = "Item is updated successfully", Id = po.PaymentOrderId };
		}

		public async Task<ApiItemResponse<PaymentOrderDetailDto>> GetAll(Pageable pageable)
		{

			var items = await _paymentOrderDetailRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<PaymentOrderDetailDto>
			{
				Data = _mapper.Map<List<PaymentOrderDetailDto>>(items.Content),

				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}

		public async Task<IReadOnlyList<PaymentOrderDetailDto>> GetList()
		{
			var list = _mapper.Map<List<PaymentOrderDetailDto>>(await _unitOfWork.PaymentOrderDetailRepository.GetAsync());
			return list;
		}
		public async Task<IReadOnlyList<PaymentOrderDetailDto>> GetListByPaymentOrderId(int orderId)
		{
			//var spec = new BaseSpecification<PaymentOrderDetail>(od => od.PaymentOrderId == orderId);
			var orderDetails = await _unitOfWork.PaymentOrderDetailRepository.GetByPaymentOrderId(orderId);
			if (!orderDetails.Any())
			{
				return new List<PaymentOrderDetailDto>();
			}
			var typeIds = orderDetails.Select(d => d.PaymentOrderTypeId).ToList();
			var types = await _paymentOrderRepository.GetPaymentOrderTypesById(typeIds);
			var details = (from od in orderDetails
						   join t in types
						   on od.PaymentOrderTypeId equals t.PaymentOrderTypeId
						   select new PaymentOrderDetailDto
						   {
							   PaymentOrderDetailId = od.PaymentOrderDetailId,
							   PaymentOrderTypeId = od.PaymentOrderTypeId,
							   PaymentOrderTypeDescription = t.Description,
							   PaymentOrderTypeLocalDescription = t.LocalLanguageDescription,
							   Amount = od.Amount,
							   PaymentOrderId = od.PaymentOrderId,
						   })
					.ToList();
			//var details = _mapper.Map<List<PaymentOrderDetailDto>>(await _unitOfWork.PaymentOrderDetailRepository.ListAsync(spec));
			return details;
		}

		public async Task<ApiDetailResponse<PaymentOrderDetailDto>> GetById(int id)
		{
			var item = await _unitOfWork.PaymentOrderDetailRepository.GetByIdAsync(id);

			var apiItemResponse = new ApiDetailResponse<PaymentOrderDetailDto>
			{
				Data = _mapper.Map<PaymentOrderDetailDto>(item)
			};

			return apiItemResponse;
		}
		public async Task<PaymentOrderDetail> GetOrderById(int id)
		{
			var item = await _unitOfWork.PaymentOrderDetailRepository.GetByIdAsync(id);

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
