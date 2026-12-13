using Domins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Contracts
{
    public interface IGenericRepository<T> where T : BaseTable
    {
        Task<List<T>> GetAllAsync();

        Task<T?> GetByIdAsync(Guid id);

        Task<bool> AddAsync(T entity);

        Task<bool> Update(T entity);

        Task<bool> ChangeStatusAsync(Guid id, Guid Userid, int status = 1);

        bool Delete(T entity);

        Task<T?> GetFirstOrDefaultAsync(
     Expression<Func<T, bool>> filter);

        Task<List<T>> GetListAsync(
            Expression<Func<T, bool>> filter);
    }
}
    
