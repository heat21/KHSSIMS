using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.VMS.VMSSetting
{
    public interface IVehicleModelRepository : IGenericRepository<VehicleModel>
    {

        Task<Page<VehicleModel>> GetPageable(Pageable pageable);
        Task<int> BatchUpdateRelatedInspection(VehicleModel vehicleModel);
        Task<Page<VehicleModel>> GetPageable(Pageable pageable, int? modelid, string? model);


    }
}
