using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.LMS.ApplicantRegistration
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        Task<Page<Notification>> GetPageable(Pageable pageable);
    }
}



