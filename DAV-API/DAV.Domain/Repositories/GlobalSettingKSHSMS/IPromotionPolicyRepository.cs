using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories
{
    public interface IPromotionPolicyRepository : IGenericRepository<PromotionPolicy>
    {
        Task<Page<PromotionPolicy>> GetPageable(Pageable pageable);
        IQueryable<PromotionPolicy> Queryable();
    }
}
