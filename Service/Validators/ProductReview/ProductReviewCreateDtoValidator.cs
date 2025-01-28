using FluentValidation;
using Service.Helpers.DTOs.ProductReview;

namespace Service.Validators.ProductReview
{
	public class ProductReviewCreateDtoValidator : AbstractValidator<ProductReviewCreateDto>
	{
        public ProductReviewCreateDtoValidator()
        {
            RuleFor(x=>x.ProductId).NotEmpty().NotNull();
            RuleFor(x=>x.AppUserId).NotEmpty().NotNull();
            RuleFor(x=>x.Text).NotEmpty().NotNull();
            RuleFor(x=>x.Star).NotEmpty().NotNull();
		}
    }
}
