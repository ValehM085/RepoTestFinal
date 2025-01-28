using AutoMapper;
using Domain.Entities;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.ProductReview;
using Service.Helpers.Responses;
using Service.Services.Interfaces;

namespace Service.Services
{
	public class ProductReviewService : IProductReviewService
	{
		private readonly IProductReviewRepository _repo;
		private readonly IMapper _mapper;

        public ProductReviewService(IProductReviewRepository repo,
			                        IMapper mapper)
        {
            _repo = repo;
			_mapper = mapper;
        }

        public async Task ConfirmProductReviewAsync(int id)
        {
            await _repo.ConfirmProductReviewAsync(id);
        }

        public async Task<DataOperationResponse> CreateAsync(ProductReviewCreateDto review)
		{
			var result = _mapper.Map<ProductReview>(review);
			await _repo.CreateAsync(result);
			return new DataOperationResponse
			{
				Success = true,
				Message = "Successfully Created"
			};
		}

        public async Task DeclineProductReviewAsync(int id)
        {
            await _repo.DeclineProductReviewAsync(id);
        }

        public async Task<IEnumerable<ProductReviewDto>> GetAllReviews()
		{
			return _mapper.Map<IEnumerable<ProductReviewDto>>(await _repo.GetAllAsync());
		}

		public async Task<IEnumerable<ProductReviewDto>> GetProductReviewsAsync(int productId)
		{
			return _mapper.Map<IEnumerable<ProductReviewDto>>(await _repo.GetProductReviewsAsync(productId));
		}
	}
}
