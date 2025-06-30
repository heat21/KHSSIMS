using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Settings
{
    public interface ILetterTypeRepository : IGenericRepository<LetterType>
    {
        Task<Page<LetterType>> GetPageable(Pageable pageable);
    }
}
