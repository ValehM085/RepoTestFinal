using AutoMapper;
using Domain.Entities;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.SubCategory;
using Service.Helpers.Responses;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly ISubCategoryRepository _repo;
        private readonly IMapper _mapper;

        public SubCategoryService(ISubCategoryRepository repo,
                            IMapper mapper)
        {
            _mapper = mapper;
            _repo = repo;
        }
        public async Task<DataOperationResponse> CreateAsync(SubCategoryCreateDto subCategory)
        {
            var hasSubCategory = await _repo.CheckSubCategoryInCategoryAsync(subCategory.CategoryId, subCategory.Name);
            var result = _mapper.Map<SubCategory>(subCategory);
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
                    Message = "There are products associated with this subCategory, delete them first."
                };
            }
            await _repo.DeleteAsync(id);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Deleted"
            };
        }

        public async Task<DataOperationResponse> EditAsync(int id, SubCategoryEditDto subCategory)
        {
            var hasSubCategory = await _repo.CheckSubCategoryInCategoryAsync(subCategory.CategoryId, subCategory.Name);
            var data = await _repo.GetByIdAsync(id);
            _mapper.Map(subCategory, data);

            await _repo.EditAsync(data);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Updated"
            };
        }

        public async Task<IEnumerable<SubCategoryDto>> GetAllAsync()
        {
            return _mapper.Map<IEnumerable<SubCategoryDto>>(await _repo.GetAllAsync());
        }

        public async Task<IEnumerable<SubCategoryDto>> GetAllByCategoryIdAsync(int categoryId)
        {
            return _mapper.Map<IEnumerable<SubCategoryDto>>(await _repo.GetAllByCategoryIdAsync(categoryId));
        }

        public async Task<SubCategoryDto> GetByIdAsync(int id)
        {
            return _mapper.Map<SubCategoryDto>(await _repo.GetByIdAsync(id));
        }
    }
}
