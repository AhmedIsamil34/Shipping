using DAL.Contracts;
using DAL.Exceptions;
using Domins;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DAL.Contracts;

using DAL.Exceptions;

using Domins;

using System.Linq.Expressions;

namespace DAL.Repositories
{
public class ViewRepository<T> : IViewRepository<T>
        where T :class
    {
        protected readonly ShippingContext _context;
        protected readonly DbSet<T> _dbSet;
        private readonly ILogger<ViewRepository<T>> _logger;

        public ViewRepository(
            ShippingContext context,
            ILogger<ViewRepository<T>> logger)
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
                    .AsNoTracking()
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

        public async Task<T> GetByIdAsync(Guid id)
        {
            try
            {
                return await _dbSet
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    ex,
                    ExceptionMessages.GetById<T>(id),
                    _logger);
            }
        }

    
    }
}
