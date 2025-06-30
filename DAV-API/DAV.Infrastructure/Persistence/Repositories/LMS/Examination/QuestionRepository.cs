using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.Examination
{
    public class QuestionRepository : GenericRepository<Question>, IQuestionRepository
    {
        private readonly DaVDbContext _context;

        public QuestionRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public Task<IEnumerable<object>> GetAllAsync()
        {
            throw new NotImplementedException();
        }
     

        public async Task<Page<Question>> GetPageable(Pageable pageable)
        {
            var list = new List<Question>();

            list = await _context.Questions.ToListAsync();

            return list.UsePageable(pageable);
        }
        Task<IEnumerable<object>> IQuestionRepository.GetQuestionsByLanguageAsync(string language)
        {
            throw new NotImplementedException();
        }
    }
}

