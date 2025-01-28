using FluentValidation;
using Service.Helpers.DTOs.BigSlider;

namespace Service.Validators.BigSlider
{
	public class BigSliderCreateDtoValidator : AbstractValidator<BigSliderCreateDto>
	{
        public BigSliderCreateDtoValidator()
        {
            RuleFor(x=>x.Title).NotEmpty().NotNull();
            RuleFor(x=>x.Description).NotEmpty().NotNull();
            RuleFor(x=>x.CategoryId).NotEmpty().NotNull();
		}
    }
}
