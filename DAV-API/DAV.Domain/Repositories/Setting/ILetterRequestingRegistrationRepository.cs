using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Settings
{
    public interface ILetterRequestingRegistrationRepository : IGenericRepository<LetterRequestingRegistration>
    {
        Task<Page<LetterRequestingRegistration>> GetPageable(Pageable pageable);
    }
}
