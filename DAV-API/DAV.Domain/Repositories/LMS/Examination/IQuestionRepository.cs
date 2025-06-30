using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.Examination;

namespace DAV.Domain.Repositories.LMS.Examination
{
    public interface IQuestionRepository : IGenericRepository<Question>
    {
        Task<IEnumerable<object>> GetAllAsync();
        Task<Page<Question>> GetPageable(Pageable pageable);
        Task<IEnumerable<object>> GetQuestionsByLanguageAsync(string language);
       
    }
}
