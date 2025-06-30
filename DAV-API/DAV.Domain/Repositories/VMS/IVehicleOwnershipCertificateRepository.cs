using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.VMS
{
    public interface IVehicleOwnershipCertificateRepository : IGenericRepository<VehicleOwnershipCertificate>
    {
        Task<bool> AnyAsync(Expression<Func<VehicleOwnershipCertificate, bool>> predicate);
        Task<bool> IsServiceNumberUniqueAsync( int vehicleRegistrationId);

        Task<Page<VehicleOwnershipCertificate>> GetPageable(Pageable pageable);
        Task<VehicleOwnershipCertificate> GetByIdAsync(int id);
        Task<VehicleOwnershipCertificate?> GetByVehicleRegistrationIdAsync(int vehicleRegistrationId);
        Task<Page<VehicleOwnershipCertificate>> GetPageable(Pageable pageable, int? OwnershipNumber, int? VehiclId, string? CreatedBy, DateTime? date);
        Task<List<VehicleOwnershipCertificate>> GetFilteredAsync(VehicleRegistrationSearchDto searchDto);
        Task<IReadOnlyList<VehicleOwnershipCertificate>> GetMostRecent();

    }
}
