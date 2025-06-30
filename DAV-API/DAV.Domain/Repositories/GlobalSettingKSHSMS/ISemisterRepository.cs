    using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.GlobalSettingKSHSMS
{
    public interface ISemesterRepository : IGenericRepository<Semester>
    {
        Task<Page<Semester>> GetPageable(Pageable pageable);

    }

}
