    using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.GMS
{
    public interface ITrainingCenterRegistrationRepository : IGenericRepository<TrainingCenterRegistration>
    {
        Task<Page<TrainingCenterRegistration>> GetPageable(Pageable pageable);
        Task<Page<TrainingCenterRegistration>> GetPageable(Pageable pageable, string? licenctype, string? phonenumber, string? name);

    }
}
