using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Models.VMS;
using static DAV.Domain.Models.VMS.VehicleRegistration;



namespace DAV.Infrastructure.Persistence.Repositories.VMS

{
    public class FileAttachmentRepository : GenericRepository<FileAttachment>, IFileAttachmentRepository
    {
        private readonly DaVDbContext _context;

        public FileAttachmentRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<FileAttachment>> GetPageable(Pageable pageable)
        {
            var list = new List<FileAttachment>();

            list = await _context.FileAttachments.ToListAsync();

            return list.UsePageable(pageable);

        }

        //public async Task<Page<FileAttachment>> Read(Pageable pageable)
        //{
           // var list = new List<FileAttachment>();

            //list = await _context.FileAttachments.ToListAsync();

            //return list.UsePageable(pageable);

        //}
    }
}
