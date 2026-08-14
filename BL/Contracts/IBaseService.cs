using Domins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts
{
    public interface IBaseService<T, DTO>
        where T : BaseTable
    {
        Task<List<DTO>> GetAllAsync();

        Task<DTO?> GetByIdAsync(Guid id);

        Task<bool> AddAsync(DTO dto, Guid userId);

        Task<bool> UpdateAsync(DTO dto, Guid userId);

        Task<bool> ChangeStatusAsync(Guid id, Guid userId, int status = 1);

        bool Delete(T entity);
    }
}