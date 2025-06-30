using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.GMS
{
    public interface ITrainingCenterFileAttachmentRepository:IGenericRepository<TrainingCenterFileAttachment>
    {
        Task<Page<TrainingCenterFileAttachment>> GetPageable(Pageable pageable);
    }
}
