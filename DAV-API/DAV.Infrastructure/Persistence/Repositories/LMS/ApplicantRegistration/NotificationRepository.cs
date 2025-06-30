using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.ApplicantRegistration;


namespace DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;

public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
{
    private readonly DaVDbContext _context;

    public NotificationRepository(DaVDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Page<Notification>> GetPageable(Pageable pageable)
    {
        var list = new List<Notification>();

        list = await _context.Notifications.ToListAsync();

        return list.UsePageable(pageable);
    }


}
