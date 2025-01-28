using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Brand;
using Service.Helpers.Responses;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _repo;
        private readonly IMapper _mapper;

        public BrandService(IBrandRepository repo,
                            IMapper mapper)
        {
            _mapper = mapper;
            _repo = repo;
        }
        public async Task<DataOperationResponse> CreateAsync(BrandCreateDto brand)
        {
            var hasData = await _repo.CheckDataWithExpression(x=>x.Name.ToLower().Trim() == brand.Name.ToLower().Trim());
            if (hasData) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            var result = _mapper.Map<Brand>(brand);
            await _repo.CreateAsync(result);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Created"
            };
        }

        public async Task<DataOperationResponse> DeleteAsync(int id)
        {
            var checkProduct = await _repo.CheckProducts(id);
            if (checkProduct)
            {
                return new DataOperationResponse
                {
                    Success = false,
                    Message = "There are products associated with this brand, delete them first."
                };
            }
            await _repo.DeleteAsync(id);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Deleted"
            };
        }

        public async Task<DataOperationResponse> EditAsync(int id, BrandEditDto brand)
        {
            var data = await _repo.GetByIdAsync(id);
            var hasData = await _repo.CheckDataWithExpression(x => x.Name.ToLower().Trim() == brand.Name.ToLower().Trim());
            if (hasData) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);

            _mapper.Map(brand, data);

            await _repo.EditAsync(data);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Updated"
            };
        }

        public async Task<IEnumerable<BrandDto>> GetAllAsync()
        {
            return _mapper.Map<IEnumerable<BrandDto>>(await _repo.GetAllAsync());
        }

        public async Task<BrandDto> GetByIdAsync(int id)
        {
            return _mapper.Map<BrandDto>(await _repo.GetByIdAsync(id));
        }

    }
}
