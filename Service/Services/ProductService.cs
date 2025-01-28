using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Helpers;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Product;
using Service.Helpers.Responses;
using Service.Services.Interfaces;

namespace Service.Services
{
	public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly IBrandRepository _brandRepository;
        private readonly ISizeRepository _sizeRepository;
        private readonly ITagRepository _tagRepository;
        private readonly IColorRepository _colorRepository;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly ICounterRepository _counterRepository;

        public ProductService(IProductRepository repo,
                              IMapper mapper,
                              IFileService fileService,
                              ICategoryRepository categoryRepository,
                              ISubCategoryRepository subCategoryRepository,
                              IBrandRepository brandRepository,
                              ISizeRepository sizeRepository,
                              ITagRepository tagRepository,
                              ICounterRepository counterRepository,
                              IColorRepository colorRepository)
        {
            _repo = repo;
            _mapper = mapper;
            _fileService = fileService;
            _categoryRepository = categoryRepository;
            _subCategoryRepository = subCategoryRepository;
            _brandRepository = brandRepository;
            _sizeRepository = sizeRepository;
            _tagRepository = tagRepository;
            _counterRepository = counterRepository;
            _colorRepository = colorRepository;
        }

		public async Task<DataOperationResponse> AddExpireDiscountDateAsync(int productId, string expireDate)
		{
			var result = await _repo.AddExpireDiscountDateAsync(productId, expireDate);
            if(result != "Success")
            {
                return new DataOperationResponse
                {
                    Success = false,
                    Message = "Failed"
                };
            }
			return new DataOperationResponse
			{
				Success = true,
				Message = "Successfully Added"
			};
		}

		public async Task<DataOperationResponse> CreateAsync(ProductCreateDto product)
        {
            if (product.SKU == null) product.SKU = await _counterRepository.GenerateStockCodeAsync();

            var hasProductSKU = await _repo.CheckDataWithExpression(x=>x.SKU.ToLower().Trim() == product.SKU.ToLower().Trim());
            if (hasProductSKU) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);

            var hasProductName = await _repo.CheckDataWithExpression(x=>x.Name.ToLower().Trim() == product.Name.ToLower().Trim());
            if (hasProductName) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);

            var trueCategoryId = await _categoryRepository.CheckDataWithExpression(x => x.Id == product.CategoryId);
            if (!trueCategoryId) throw new NotFoundException("Category Not Found!");

            var trueSubCategoryId = await _subCategoryRepository.CheckDataWithExpression(x => x.Id == product.SubCategoryId);
            if (!trueSubCategoryId) throw new NotFoundException("SubCategory Not Found!");

            var trueBrandId = await _brandRepository.CheckDataWithExpression(x=>x.Id == product.BrandId);
            if (!trueBrandId) throw new NotFoundException("Brand Not Found!");

            foreach (var sizeId in product.SizeIds)
            {
                var trueSizeId = await _sizeRepository.CheckDataWithExpression(x => x.Id == sizeId);
                if (!trueSizeId) throw new NotFoundException("Size Not Found!");
            }

            foreach (var colorId in product.ColorIds)
            {
                var trueColorId = await _colorRepository.CheckDataWithExpression(x => x.Id == colorId);
                if (!trueColorId) throw new NotFoundException("Color Not Found!");
            }

            if (product.TagIds != null)
            {
                foreach (var tagId in product.TagIds)
                {
                    var trueTagId = await _tagRepository.CheckDataWithExpression(x=>x.Id == tagId);
                    if (!trueTagId) throw new NotFoundException("Tag Not Found!");
                }
            }

            var resultData = _mapper.Map<Product>(product);
            resultData.ProductImages = new List<ProductImages>();
            if (product.Images != null)
            {
                foreach (var image in product.Images)
                {
                    if (!_fileService.IsValidImageFormat(image))
                    {
                        return new DataOperationResponse
                        {
                            Success = false,
                            Message = "Invalid Image Format"
                        };
                    }

                    string imageName = Guid.NewGuid().ToString() + "-" + image.FileName;
                    await _fileService.UploadImageAsync(image, imageName);
                    resultData.ProductImages.Add(new ProductImages
                    {
                        Image = imageName
                    });
                }
            }

            await _repo.CreateAsync(resultData);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Created"
            };
        }

        public async Task<DataOperationResponse> DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            foreach (var item in data.ProductImages)
            {
                _fileService.DeleteImageAsync(item.Image);
            }
            await _repo.DeleteAsync(id);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Deleted"
            };
        }

        public async Task<DataOperationResponse> DeleteImageByNameAsync(string imageName)
        {
            var result = await _repo.DeleteImageByNameAsync(imageName);

            if(result == "Count Error")
            {
                return new DataOperationResponse
                {
                    Success = false,
                    Message = "There must be at least one image of the product."
                };
            }

            _fileService.DeleteImageAsync(imageName);

            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Deleted"
            };
        }

        public async Task<DataOperationResponse> EditAsync(int id, ProductEditDto product)
        {
            var data = await _repo.GetByIdAsync(id);
            if(data.Name != product.Name)
            {
                var hasData = await _repo.CheckDataWithExpression(x => x.Name.ToLower().Trim() == product.Name.ToLower().Trim());
                if (hasData) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            }
            if (product.Name == null) product.Name =data.Name;
            if(product.CategoryId == 0) product.CategoryId = data.CategoryId;
            if(product.SubCategoryId == 0) product.SubCategoryId = data.SubCategoryId;
            if(product.BrandId == 0) product.BrandId = data.BrandId;
            if(product.Description == null) product.Description = data.Description;
            if(product.Price == 0) product.Price = data.Price;
            if(product.Discount == 0) product.Discount = data.Discount;
            if(product.DiscountExpireDate == string.Empty) product.DiscountExpireDate = data.DiscountExpireDate;
            
             
            var resultData = _mapper.Map(product, data);

            
            if (product.Images != null)
            {
                foreach (var image in product.Images)
                {
                    if (!_fileService.IsValidImageFormat(image))
                    {
                        return new DataOperationResponse
                        {
                            Success = false,
                            Message = "Invalid Image Format"
                        };
                    }

                    string imageName = Guid.NewGuid().ToString() + "-" + image.FileName;
                    await _fileService.UploadImageAsync(image, imageName);
                    resultData.ProductImages.Add(new ProductImages
                    {
                        Image = imageName
                    });
                }
            }

            await _repo.EditAsync(data);

            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Updated"
            };
        }

        public async Task<IEnumerable<ProductDto>> FilterProductsAsync(Filter filterProperties)
        {
            return _mapper.Map<IEnumerable<ProductDto>>(await _repo.FilterProductsAsync(filterProperties));
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            return _mapper.Map<IEnumerable<ProductDto>>(await _repo.GetAllAsync());
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
            var result = _mapper.Map<ProductDto>(await _repo.GetByIdAsync(id));
            return result;
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByBrandIdAsync(int brandId)
        {
            return _mapper.Map<IEnumerable<ProductDto>>(await _repo.GetProductsByBrandIdAsync(brandId));
        }

        public async Task<ProductDto> GetTopDiscountedProduct()
        {
            return _mapper.Map<ProductDto>(await _repo.GetTopDiscountedProduct());
        }

        public async Task<IEnumerable<ProductDto>> GetTopSellingProductsAsync()
		{
			return _mapper.Map<IEnumerable<ProductDto>>(await _repo.GetTopSellingProductsAsync());
		}

		public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchText)
		{
			return _mapper.Map<IEnumerable<ProductDto>>(await _repo.SearchProductsAsync(searchText));
		}
	}
}
