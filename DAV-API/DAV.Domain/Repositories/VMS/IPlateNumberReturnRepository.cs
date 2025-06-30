using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.VMS
{
    public interface IPlateNumberReturnRepository : IGenericRepository<PlateNumberReturn>
    {

        Task<Page<PlateNumberReturn>> GetPageable(Pageable pageable);

    }
}
