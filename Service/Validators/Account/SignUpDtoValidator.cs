using FluentValidation;
using Service.Helpers.DTOs.Account;

namespace Service.Validators.Account
{
	public class SignUpDtoValidator : AbstractValidator<SignUpDto>
	{
        public SignUpDtoValidator()
        {
            RuleFor(x=>x.Email).NotEmpty().NotNull();
			RuleFor(x => x.UserName).NotEmpty().NotNull();
			RuleFor(x => x.PhoneNumber).NotEmpty().NotNull();
			RuleFor(x => x.PostalCode).NotEmpty().NotNull();
			RuleFor(x => x.City).NotEmpty().NotNull();
			RuleFor(x => x.FullName).NotEmpty().NotNull();
			RuleFor(x => x.Password).NotEmpty().NotNull();

		}
	}
}
