using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.GMSSetting;
using DAV.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.GMSSetting
{
    
        public interface IAreaofWorkRepository : IGenericRepository<AreaofWork>
        {
            Task<Page<AreaofWork>> GetPageable(Pageable pageable);
        }
    
}
