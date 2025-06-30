using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.VMS.VMSSetting
{
    public interface IServiceTypeRepository : IGenericRepository<ServiceType>
    {

        Task<Page<ServiceType>> GetPageable(Pageable pageable);

    }
}
