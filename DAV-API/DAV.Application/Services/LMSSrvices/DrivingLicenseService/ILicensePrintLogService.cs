using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Models.Settings;
using DAV.Domain.Common;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;

namespace DAV.Application.Services.Settings
{
    public interface ILicensePrintLogService
	{
        Task<ResultMessageDto> Create(LicensePrintLogDto dto);
        Task<ApiItemResponse<LicensePrintLogDto>> GetAll(Pageable pageable);       
        Task<IReadOnlyList<LicensePrintLogDto>> GetList();
        Task<IReadOnlyList<LicensePrintLogDto>> GetListByTypeAndSourceId(PrintableLicenseType type, int sourceId);
        Task<IReadOnlyList<IReadOnlyList<LicensePrintLogDto>>> GetLicensesGroupedByPrintOnAsync();
    }
}