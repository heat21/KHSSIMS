using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Common.Pagination;

namespace DAV.Application.Services.LMSSrvices.DrivingLicenseService
{
    public interface ILicenseRenewalService
    {

        Task<ResultMessageDto> Create(LicenseRenewalDto dto);
        Task<ApiItemResponse<LicenseRenewalDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<LicenseRenewalDto>> GetById(int id);
        Task<ApiDetailResponse<LicenseRenewalDto>> GetByPaymentId(int id);
        Task<ResultMessageDto> Edit(LicenseRenewalDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<LicenseRenewalDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}

