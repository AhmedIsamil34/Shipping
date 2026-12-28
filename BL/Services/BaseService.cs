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
       private readonly IUserService _userService;
        public BaseService(
            IGenericRepository<T> repository,
            IMapper mapper ,IUserService userService)
        {
            _repository = repository;
            _mapper = mapper;
            _userService = userService;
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

        public async Task<bool> AddAsync(DTO dto)
        {
            var entity = _mapper.Map<T>(dto);

            entity.CreatedBy = _userService.GetLoggedInUser();
            entity.CurrentState = 1;

            return await _repository.AddAsync(entity);
        }
        public async Task<(bool Success, Guid Id)> Add(DTO dto)
        {
            var entity = _mapper.Map<T>(dto);

            entity.CreatedBy = _userService.GetLoggedInUser();
            entity.CurrentState = 1;

            var result = await _repository.AddAsync(entity);

            return (result, entity.Id);
        }
        public async Task<bool> UpdateAsync(DTO dto)
        {
            var entity = _mapper.Map<T>(dto);

            entity.UpdatedBy = _userService.GetLoggedInUser();

            return await _repository.Update(entity);
        }

        public async Task<bool> ChangeStatusAsync(
            Guid id,
           
            int status = 1)
        {
            return await _repository.ChangeStatusAsync(id, _userService.GetLoggedInUser(), status);
        }

        public bool Delete(T entity)
        {
            return _repository.Delete(entity);
        }

       
    }
}
   