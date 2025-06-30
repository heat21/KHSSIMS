using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.DrivingLicense;
using System.ComponentModel;

namespace DAV.Domain.Repositories.LMS.DrivingLicense
{
    public interface IInjunctionTypeRepository : IGenericRepository<InjunctionType>
    {
        Task<Page<InjunctionType>> GetPageable(Pageable pageable);
    }
}

