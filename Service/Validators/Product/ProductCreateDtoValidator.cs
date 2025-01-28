using FluentValidation;
using Service.Helpers.DTOs.Product;

namespace Service.Validators.Product
{
    public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDto>
    {
        public ProductCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotNull().NotEmpty();
            RuleFor(x=>x.Price).NotEmpty().NotNull();
            RuleFor(x=>x.BrandId).NotEmpty().NotNull();
            RuleFor(x=>x.CategoryId).NotEmpty().NotNull();
            RuleFor(x=>x.SubCategoryId).NotEmpty().NotNull();
            RuleFor(x=>x.SizeIds).NotEmpty().NotNull();
        }
    }
}
