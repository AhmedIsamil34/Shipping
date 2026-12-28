using DAL.Contracts;

using DAL.Exceptions;

using Domins;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace DAL.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T>
        where T : BaseTable
    {
        protected readonly ShippingContext _context;
        protected readonly DbSet<T> _dbSet;
        private readonly ILogger<GenericRepository<T>> _logger;

        public GenericRepository(
            ShippingContext context,
            ILogger<GenericRepository<T>> logger)
        {
            _context = context;
            _dbSet = context.Set<T>();
            _logger = logger;
        }

        public async Task<List<T>> GetAllAsync()
        {
            try
            {
                return await _dbSet
                    .Where(x => x.CurrentState > 0)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    ex,
                    ExceptionMessages.GetAll<T>(),
                    _logger);
            }
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _dbSet
                    .FirstOrDefaultAsync(x => x.Id == id);
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    ex,
                    ExceptionMessages.GetById<T>(id),
                    _logger);
            }
        }

        public async Task<bool> AddAsync(T entity)
        {
            try
            {
                entity.CreatedDate = DateTime.UtcNow;
                entity.CurrentState = 1;

             await     _dbSet.AddAsync(entity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    ex,
                    ExceptionMessages.Add<T>(),
                    _logger);
            }
        }

        public async Task<bool> Update(T entity)
        {
            try
            {
                var dbData = await GetByIdAsync(entity.Id);

                if (dbData == null)
                    return false;
                entity.CurrentState = dbData.CurrentState;

                entity.CreatedBy = dbData.CreatedBy;
                entity.CreatedDate = dbData.CreatedDate;
                entity.UpdatedDate = DateTime.UtcNow;

                _context.Entry(dbData).CurrentValues.SetValues(entity);

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    ex,
                    ExceptionMessages.Update<T>(entity.Id),
                    _logger);
            }
        }

        public async Task<bool> ChangeStatusAsync(Guid id, Guid UserId , int status = 1)
        {
            try
            {
                var entity = await GetByIdAsync(id);

                if (entity == null)
                    return false;

                entity.CurrentState = status;
                entity.UpdatedDate = DateTime.UtcNow;
                entity.CreatedBy = UserId;
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    ex,
                    ExceptionMessages.ChangeStatus<T>(id),
                    _logger);
            }
        }

        public bool Delete(T entity)
        {
            try
            {
                var dbEntity = _dbSet.FirstOrDefault(x => x.Id == entity.Id);

                if (dbEntity == null)
                    return false;

                _dbSet.Remove(dbEntity);
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    ex,
                    ExceptionMessages.Delete<T>(entity.Id),
                    _logger);
            }
        }


        public async Task<T?> GetFirstOrDefaultAsync(
    Expression<Func<T, bool>> filter)
        {
            try
            {
                return await _dbSet
                  
                    .AsNoTracking()
                    .FirstOrDefaultAsync(filter);
            }
            catch (Exception ex)
            {
                throw new DataAccessException(ex, "", _logger);
            }
        }

        public async Task<List<T>> GetListAsync(
            Expression<Func<T, bool>> filter)
        {
            try
            {
                return await _dbSet
                    .Where(filter)
                  
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new DataAccessException(ex, "", _logger);
            }
        }
    }
}