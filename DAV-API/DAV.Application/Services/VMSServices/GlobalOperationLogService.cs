using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models.VMS;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Models.Settings;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Common;
using DAV.Domain.Specifications;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using Modules = DAV.Domain.Models.VMS.Modules;


namespace DAV.Application.Services.VMSServices
{
    public class GlobalOperationLogService : IGlobalOperationLogService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IGlobalOperationLogRepository _GlobalOperationLogRepository;

        public GlobalOperationLogService(IUnitOfWork unitOfWork, IMapper mapper, IGlobalOperationLogRepository GlobalOperationLogRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _GlobalOperationLogRepository = GlobalOperationLogRepository;
        }


        public async Task<ResultMessageDto> Create(GlobalOperationLogDto dto)
        {
            var f = _mapper.Map<GlobalOperationLog>(dto);
            await _unitOfWork.GlobalOperationLogRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ls = await _unitOfWork.GlobalOperationLogRepository.GetByIdAsync(id);

            if (ls != null)
            {
                await _unitOfWork.GlobalOperationLogRepository.DeleteAsync(ls);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(GlobalOperationLogDto dto)
        {
            var ls = await _unitOfWork.GlobalOperationLogRepository.GetByIdAsync(dto.GlobalOperationLogId);

            if (ls != null)
            {
                _mapper.Map(dto, ls);
                await _unitOfWork.GlobalOperationLogRepository.UpdateAsync(ls);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ls.GlobalOperationLogId };
        }

        public async Task<ApiItemResponse<GlobalOperationLogDto>> GetAll(Pageable pageable)
        {

            var items = await _GlobalOperationLogRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<GlobalOperationLogDto>
            {
                Data = _mapper.Map<List<GlobalOperationLogDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        //public async Task<IReadOnlyList<GlobalOperationLogDto>> GetList()
        //{
        //	var list = _mapper.Map<List<GlobalOperationLogDto>>(await _unitOfWork.GlobalOperationLogRepository.GetAsync());
        //	return list;
        //}



        public async Task<ApiItemResponse<GlobalOperationLogDto>> GetAll(Pageable pageable, Modules category, int? id, string? userName, DateTime? date, string? level, string? iPAddress)
        {
            var items = await _unitOfWork.GlobalOperationLogRepository.GetPageable(pageable, category, id, userName, date, level, iPAddress);
            var ordersDto = items.Content
                .Select(p => new GlobalOperationLogDto
                {
                    Description = p.Description,

                    UserName = p.UserName,
                    IpAddress = p.IpAddress,
                    TimeAccessed = p.TimeAccessed,
                    GlobalOperationLogId = p.GlobalOperationLogId,
                    Status = p.Status,
                    Type = p.Type,
                    MacAddress = p.MacAddress,
                    Level = p.Level,
                })
                .ToList();
            var apiItemResponse = new ApiItemResponse<GlobalOperationLogDto>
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

        public async Task<IReadOnlyList<GlobalOperationLogDto>> GetList()
        {
            var list = _mapper.Map<List<GlobalOperationLogDto>>(await _unitOfWork.GlobalOperationLogRepository.GetAsync())
                .OrderByDescending(p => p.GlobalOperationLogId)
                .ToList();
            return list;
        }

        public async Task<IReadOnlyList<GlobalOperationLogDto>> GetListByCategoryAndSourceId(string sourceId)
        {
            var spec = new BaseSpecification<GlobalOperationLog>(o => o.Description == sourceId);
            var orders = _mapper.Map<List<GlobalOperationLogDto>>(await _unitOfWork.GlobalOperationLogRepository.ListAsync(spec))
                .OrderByDescending(p => p.GlobalOperationLogId)
                .ToList();
            return orders;
        }



        public async Task<ApiDetailResponse<GlobalOperationLogDto>> GetById(int id)
        {
            var item = await _unitOfWork.GlobalOperationLogRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<GlobalOperationLogDto>
            {
                Data = _mapper.Map<GlobalOperationLogDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetGlobalOperationLogs(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetGlobalOperationLogs(language);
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
