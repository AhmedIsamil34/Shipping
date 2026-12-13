using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using BL.Mapping;
using DAL.Contracts;

using Domins;
using AutoMapper;
namespace BL.Services
{
    public class CityService : BaseService<TbCity, CityDto>, ICity
    {
      
       // AutoMapper.IMapper _mapper;
        private readonly IMapper _mapper;
        IViewRepository<VwCities> _viewRepository;
        public CityService(IGenericRepository<TbCity> repository,AutoMapper. IMapper mapper, IUserService userService,
            IViewRepository<VwCities> viewRepository
          )
            : base(repository, mapper, userService)
        {

       
            _mapper = mapper;
            _viewRepository = viewRepository;
        }

    
        public async Task<List<CityDto>> GetAllCititesAsync()
        {
            var cities = await _viewRepository.GetAllAsync();
            return _mapper.Map<List<CityDto>>(cities);
        }

    }
}
