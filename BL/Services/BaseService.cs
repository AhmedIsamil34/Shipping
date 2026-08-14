using BL.Contracts;
using Domins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Contracts;
using AutoMapper;

namespace BL.Services
{
    public class BaseService<T, DTO> : IBaseService<T, DTO>
    where T : BaseTable
    {
        private readonly IGenericRepository<T> _repository;
        private readonly IMapper _mapper;

        public BaseService(
            IGenericRepository<T> repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<DTO>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<List<DTO>>(entities);
        }

        public async Task<DTO?> GetByIdAsync(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
                return default;

            return _mapper.Map<DTO>(entity);
        }

        public async Task<bool> AddAsync(DTO dto, Guid userId)
        {
            var entity = _mapper.Map<T>(dto);

            entity.CreatedBy = userId;

            return await _repository.AddAsync(entity);
        }

        public async Task<bool> UpdateAsync(DTO dto, Guid userId)
        {
            var entity = _mapper.Map<T>(dto);

            entity.UpdatedBy = userId;

            return await _repository.Update(entity);
        }

        public async Task<bool> ChangeStatusAsync(
            Guid id,
            Guid userId,
            int status = 1)
        {
            return await _repository.ChangeStatusAsync(id, status);
        }

        public bool Delete(T entity)
        {
            return _repository.Delete(entity);
        }
    }
}
   