using FluentValidation;
using Service.Helpers.DTOs.Counter;

namespace Service.Validators.Counter
{
    public class CounterCreateDtoValidator : AbstractValidator<CounterCreateDto>
    {
        public CounterCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().NotNull().WithMessage("Name cannot be empty!");
            RuleFor(x=>x.AddStart).NotEmpty().NotNull().WithMessage("AddStart cannot be empty!");
            RuleFor(x=>x.CounterValue).NotEmpty().NotNull().WithMessage("CounterValue cannot be empty!");
            RuleFor(x=>x.Step).NotEmpty().NotNull().WithMessage("Step cannot be empty!");
        }
    }
}
