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

        Task<bool> AddAsync(DTO dto);
        Task<(bool Success, Guid Id)> Add(DTO dto);
        Task<bool> UpdateAsync(DTO dto);

        Task<bool> ChangeStatusAsync(Guid id, int status = 1);

        bool Delete(T entity);
    }
}