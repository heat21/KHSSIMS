using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAV.Domain.Models.VMS.VehicleRegistration;

namespace DAV.Domain.Repositories.VMS
{
    public interface IFileAttachmentRepository : IGenericRepository<FileAttachment>
    {

        Task<Page<FileAttachment>> GetPageable(Pageable pageable);

    }
}



