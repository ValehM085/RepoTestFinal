using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Category;
using Service.Helpers.Responses;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository repo,
                            IMapper mapper)
        {
            _mapper = mapper;
            _repo = repo;
        }
        public async Task<DataOperationResponse> CreateAsync(CategoryCreateDto category)
        {
            var hasData = await _repo.CheckDataWithExpression(x=>x.Name.ToLower().Trim() == category.Name.ToLower().Trim());
            if (hasData) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            var result = _mapper.Map<Category>(category);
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
                    Message = "There are products associated with this category, delete them first."
                };
            }
            await _repo.DeleteAsync(id);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Deleted"
            };
        }

        public async Task<DataOperationResponse> EditAsync(int id, CategoryEditDto category)
        {
            var data = await _repo.GetByIdAsync(id);
            var hasData = await _repo.CheckDataWithExpression(x => x.Name.ToLower().Trim() == category.Name.ToLower().Trim());
            if (hasData)
                throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            _mapper.Map(category, data);

            await _repo.EditAsync(data);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Updated"
            };
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            return _mapper.Map<IEnumerable<CategoryDto>>(await _repo.GetAllAsync());
        }

        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            return _mapper.Map<CategoryDto>(await _repo.GetByIdAsync(id));
        }
    }
}
