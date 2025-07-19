using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Specifications;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Infrastructure.Persistence;
using DAV.Domain.Repositories;
using DAV.Domain.Models;
using DAV.Domain.Common;

namespace DAV.Infrastructure.Persistence.Repositories
{

    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly DaVDbContext _context;
        private decimal recordId = 0345;

        public GenericRepository(DaVDbContext context)
        {
            _context = context;

        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
        public async Task<T> GetByIdAsyncDecimal(decimal id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task<IReadOnlyList<T>> ListAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }
        
        public async Task<T> GetEntityWithSpec(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).FirstOrDefaultAsync();
        }

        public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).ToListAsync();
        }
        public async Task<IReadOnlyList<T>> ListsAsync(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).ToListAsync();
        }
        public async Task<int> CountAsync(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).CountAsync();
        }
        private IQueryable<T> ApplySpecification(ISpecification<T> spec)
        {
            return SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec);
        }
        
        public async Task<bool> CreateAsync(T entity)
        {
            try
            {
                var entry = await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<bool> CreateAsync(IEnumerable<T> entity)
        {
            try
            {
                await _context.AddRangeAsync(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
		public async Task<T> CreateAndGetAsync(T entity)
		{
			try
			{
				var entityEntry = await _context.AddAsync(entity);
				await _context.SaveChangesAsync();
				return entityEntry.Entity;
			}
			catch (Exception)
			{
				throw;
			}
		}
		public async Task UpdateAsync(T entity)
        {
            try
            {
                _context.Entry(entity).State = EntityState.Modified;
                _context.Update(entity);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(T entity)
        {
            _context.Remove(entity);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(List<T> entity)
        {
            _context.RemoveRange(entity);
            await _context.SaveChangesAsync();
        }
        // TODO: 
        public async Task AddAudit(decimal accidentId)
        {
            //Random rnd = new Random();
            //this.recordId = rnd.Next();
            //await _context.AddAsync(new AuditTrailTransaction { RecordId = this.recordId.ToString(), UserId = UserClaims.UserId, DateTimeAudit = DateTime.Now, ActivityId = 2, AccidentId = accidentId });
            //await _context.SaveChangesAsync();
        }
        public async Task<IReadOnlyList<T>> GetAsync()
        {
            return await _context.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task DeleteAllAsync(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
            {
                _context.Set<T>().Remove(entity);
            }
            await _context.SaveChangesAsync();
        }
    }
}