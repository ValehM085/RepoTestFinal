using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Brand;
using Service.Helpers.DTOs.Color;
using Service.Helpers.Responses;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class ColorService : IColorService
    {
        private readonly IColorRepository _repo;
        private readonly IMapper _mapper;

        public ColorService(IColorRepository repo,
                            IMapper mapper)
        {
            _mapper = mapper;
            _repo = repo;
        }
        public async Task<DataOperationResponse> CreateAsync(ColorCreateDto color)
        {
            var hasData = await _repo.CheckDataWithExpression(x => x.Name.ToLower().Trim() == color.Name.ToLower().Trim());
            if (hasData) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            var result = _mapper.Map<Color>(color);
            await _repo.CreateAsync(result);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Created"
            };
        }

        public async Task<DataOperationResponse> DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Deleted"
            };
        }

        public async Task<DataOperationResponse> EditAsync(int id, ColorEditDto color)
        {
            var data = await _repo.GetByIdAsync(id);
            if(color.Name != data.Name)
            {
                var hasData = await _repo.CheckDataWithExpression(x => x.Name.ToLower().Trim() == color.Name.ToLower().Trim());
                if (hasData) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            }
            _mapper.Map(color, data);

            await _repo.EditAsync(data);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Updated"
            };
        }

        public async Task<IEnumerable<ColorDto>> GetAllAsync()
        {
            return _mapper.Map<IEnumerable<ColorDto>>(await _repo.GetAllAsync());
        }

        public async Task<ColorDto> GetByIdAsync(int id)
        {
            return _mapper.Map<ColorDto>(await _repo.GetByIdAsync(id));
        }
    }
}
