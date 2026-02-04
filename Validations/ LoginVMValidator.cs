using FluentValidation;
using LoginAndRegister.Models.ViewModels;

namespace LoginAndRegister.Validations
{
    public class LoginVMValidator : AbstractValidator<LoginVM>
    {
        public LoginVMValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email bos ola bilmez")
                .EmailAddress().WithMessage("Email formati duzgun deyil");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Sifre bos ola bilmez")
                .MinimumLength(6).WithMessage("Sifre minimum 6 simvol olmalidir");
        }
    }
}
