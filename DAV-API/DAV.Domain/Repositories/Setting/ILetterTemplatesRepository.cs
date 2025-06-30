using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Settings
{
    public interface ILetterTemplatesRepository : IGenericRepository<LetterTemplates>
    {
        Task<Page<LetterTemplates>> GetPageable(Pageable pageable);
    }
}
