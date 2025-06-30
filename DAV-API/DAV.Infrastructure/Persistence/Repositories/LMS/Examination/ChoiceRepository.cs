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
	public class ChoiceRepository : GenericRepository<Choice>, IChoiceRepository
	{
		private readonly DaVDbContext _context;

		public ChoiceRepository(DaVDbContext context) : base(context)
		{
			_context = context;
		}

		public async Task<Page<Choice>> GetPageable(Pageable pageable)
		{
			var list = new List<Choice>();

			list = await _context.Choices.ToListAsync();

			return list.UsePageable(pageable);
		}


	}
}

