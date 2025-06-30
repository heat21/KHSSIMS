using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Repositories.Setting
{
        public interface ILetterHeaderRepository : IGenericRepository<LetterHeader>
        {
            Task<Page<LetterHeader>> GetPageable(Pageable pageable);
        }
}


