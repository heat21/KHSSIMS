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
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Domain.Models.LMS.DrivingLicense;

namespace DAV.Application.Services.Settings
{
	public class LicensePrintLogService : ILicensePrintLogService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly ILicensePrintLogRepository _licensePrintLogRepository;

		public LicensePrintLogService(IUnitOfWork unitOfWork, IMapper mapper, ILicensePrintLogRepository licensePrintLogRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_licensePrintLogRepository = licensePrintLogRepository;
		}


		public async Task<ResultMessageDto> Create(LicensePrintLogDto dto)
		{
			var f = _mapper.Map<LicensePrintLog>(dto);
			//await _unitOfWork.LicensePrintLogRepository.CreateAsync(f);
			var entity = await _unitOfWork.LicensePrintLogRepository.CreateAndGetAsync(f);

			return new ResultMessageDto() {IsSuccess = true, Message = $"Print Log created successfully."};
		}

		
		public async Task<ApiItemResponse<LicensePrintLogDto>> GetAll(Pageable pageable)
		{

			var items = await _licensePrintLogRepository.GetPageable(pageable);

			var apiItemResponse = new ApiItemResponse<LicensePrintLogDto>
			{
				Data = _mapper.Map<List<LicensePrintLogDto>>(items.Content),

				Meta = new Meta
				{
					Pagination = _mapper.Map<Pagination>(items)
				}
			};

			return apiItemResponse;
		}
		
		public async Task<IReadOnlyList<LicensePrintLogDto>> GetList()
		{
			var list = _mapper.Map<List<LicensePrintLogDto>>(await _unitOfWork.LicensePrintLogRepository.GetAsync())
				.OrderByDescending(p => p.PrintedOn)
				.ToList();
			return list;
		}
		
		public async Task<IReadOnlyList<LicensePrintLogDto>> GetListByTypeAndSourceId(PrintableLicenseType type, int sourceId)
		{
			var spec = new BaseSpecification<LicensePrintLog>(o => o.PrintableLicenseType == type && o.LicenseId == sourceId);
			var data = _mapper.Map<List<LicensePrintLogDto>>(await _unitOfWork.LicensePrintLogRepository.ListAsync(spec))
				.OrderByDescending(p => p.PrintedOn)
				.ToList();
			return data;
		}
        // Implementation of the new method
        public async Task<IReadOnlyList<IReadOnlyList<LicensePrintLogDto>>> GetLicensesGroupedByPrintOnAsync()
        {
            // Fetch all license print logs
            var allLogs = await _unitOfWork.LicensePrintLogRepository.GetAsync();

            // Group logs by PrintOn DateTime
            var groupedLogs = allLogs
                .GroupBy(log => log.PrintedOn.Date) // Group by date (ignoring time)
                .Select(group => group.ToList())
                .ToList();

            // Map the grouped logs to DTOs
            var result = groupedLogs
                .Select(group => _mapper.Map<List<LicensePrintLogDto>>(group))
                .ToList();

            return result;
        }
    }

}
