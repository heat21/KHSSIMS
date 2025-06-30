using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAV.Domain.Models.GMS.InspectionInstitutionRegistration;

namespace DAV.Domain.Repositories.GMS
{
    public interface IGarageFileAttachmentRepository : IGenericRepository<GarageFileAttachment>
    {

        Task<Page<GarageFileAttachment>> GetPageable(Pageable pageable);

    }
}



