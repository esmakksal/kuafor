using FluentValidation;
using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Core.Validators;

/// <summary>
/// Authentication DTO validatorları
/// </summary>
public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.UserNameOrEmail)
            .NotEmpty()
            .WithMessage("Kullanıcı adı veya email adresi gereklidir")
            .MinimumLength(3)
            .WithMessage("Kullanıcı adı veya email en az 3 karakter olmalıdır");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Şifre gereklidir")
            .MinimumLength(6)
            .WithMessage("Şifre en az 6 karakter olmalıdır");
    }
}

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("Kullanıcı adı gereklidir")
            .MinimumLength(3)
            .WithMessage("Kullanıcı adı en az 3 karakter olmalıdır")
            .MaximumLength(50)
            .WithMessage("Kullanıcı adı en fazla 50 karakter olabilir")
            .Matches("^[a-zA-Z0-9_]+$")
            .WithMessage("Kullanıcı adı sadece harf, rakam ve alt çizgi içerebilir");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email adresi gereklidir")
            .EmailAddress()
            .WithMessage("Geçerli bir email adresi giriniz")
            .MaximumLength(100)
            .WithMessage("Email adresi en fazla 100 karakter olabilir");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Şifre gereklidir")
            .MinimumLength(6)
            .WithMessage("Şifre en az 6 karakter olmalıdır")
            .MaximumLength(50)
            .WithMessage("Şifre en fazla 50 karakter olabilir")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)")
            .WithMessage("Şifre en az bir küçük harf, bir büyük harf ve bir rakam içermelidir");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .WithMessage("Şifre tekrarı gereklidir")
            .Equal(x => x.Password)
            .WithMessage("Şifreler eşleşmiyor");

        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithMessage("Ad soyad gereklidir")
            .MinimumLength(2)
            .WithMessage("Ad soyad en az 2 karakter olmalıdır")
            .MaximumLength(100)
            .WithMessage("Ad soyad en fazla 100 karakter olabilir");

        RuleFor(x => x.Phone)
            .Matches(@"^(\+90|0)?[5][0-9]{9}$")
            .When(x => !string.IsNullOrEmpty(x.Phone))
            .WithMessage("Geçerli bir telefon numarası giriniz (örn: 05xxxxxxxxx)");

        RuleFor(x => x.Role)
            .NotEmpty()
            .WithMessage("Rol seçimi gereklidir")
            .Must(x => new[] { "SistemAdmin", "IsletmeAdmin", "Kuafor", "Calisan" }.Contains(x))
            .WithMessage("Geçersiz rol seçimi");
    }
}

public class CustomerLoginDtoValidator : AbstractValidator<CustomerLoginDto>
{
    public CustomerLoginDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email adresi gereklidir")
            .EmailAddress()
            .WithMessage("Geçerli bir email adresi giriniz");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Şifre gereklidir")
            .MinimumLength(6)
            .WithMessage("Şifre en az 6 karakter olmalıdır");
    }
}

public class CustomerRegisterDtoValidator : AbstractValidator<CustomerRegisterDto>
{
    public CustomerRegisterDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email adresi gereklidir")
            .EmailAddress()
            .WithMessage("Geçerli bir email adresi giriniz")
            .MaximumLength(100)
            .WithMessage("Email adresi en fazla 100 karakter olabilir");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Şifre gereklidir")
            .MinimumLength(6)
            .WithMessage("Şifre en az 6 karakter olmalıdır")
            .MaximumLength(50)
            .WithMessage("Şifre en fazla 50 karakter olabilir");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .WithMessage("Şifre tekrarı gereklidir")
            .Equal(x => x.Password)
            .WithMessage("Şifreler eşleşmiyor");

        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithMessage("Ad soyad gereklidir")
            .MinimumLength(2)
            .WithMessage("Ad soyad en az 2 karakter olmalıdır")
            .MaximumLength(100)
            .WithMessage("Ad soyad en fazla 100 karakter olabilir");

        RuleFor(x => x.Phone)
            .Matches(@"^(\+90|0)?[5][0-9]{9}$")
            .When(x => !string.IsNullOrEmpty(x.Phone))
            .WithMessage("Geçerli bir telefon numarası giriniz (örn: 05xxxxxxxxx)");

        RuleFor(x => x.BirthDate)
            .LessThan(DateTime.Now.AddYears(-13))
            .When(x => x.BirthDate.HasValue)
            .WithMessage("Yaş 13'ten küçük olamaz");

        RuleFor(x => x.Gender)
            .Must(x => string.IsNullOrEmpty(x) || new[] { "Erkek", "Kadın", "Diğer" }.Contains(x))
            .WithMessage("Geçersiz cinsiyet seçimi");
    }
}

public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordDtoValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .WithMessage("Mevcut şifre gereklidir");

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithMessage("Yeni şifre gereklidir")
            .MinimumLength(6)
            .WithMessage("Yeni şifre en az 6 karakter olmalıdır")
            .MaximumLength(50)
            .WithMessage("Yeni şifre en fazla 50 karakter olabilir")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)")
            .WithMessage("Yeni şifre en az bir küçük harf, bir büyük harf ve bir rakam içermelidir");

        RuleFor(x => x.ConfirmNewPassword)
            .NotEmpty()
            .WithMessage("Yeni şifre tekrarı gereklidir")
            .Equal(x => x.NewPassword)
            .WithMessage("Yeni şifreler eşleşmiyor");
    }
}

public class ForgotPasswordDtoValidator : AbstractValidator<ForgotPasswordDto>
{
    public ForgotPasswordDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email adresi gereklidir")
            .EmailAddress()
            .WithMessage("Geçerli bir email adresi giriniz");
    }
}

public class ResetPasswordDtoValidator : AbstractValidator<ResetPasswordDto>
{
    public ResetPasswordDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email adresi gereklidir")
            .EmailAddress()
            .WithMessage("Geçerli bir email adresi giriniz");

        RuleFor(x => x.ResetToken)
            .NotEmpty()
            .WithMessage("Sıfırlama kodu gereklidir");

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithMessage("Yeni şifre gereklidir")
            .MinimumLength(6)
            .WithMessage("Yeni şifre en az 6 karakter olmalıdır")
            .MaximumLength(50)
            .WithMessage("Yeni şifre en fazla 50 karakter olabilir")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)")
            .WithMessage("Yeni şifre en az bir küçük harf, bir büyük harf ve bir rakam içermelidir");

        RuleFor(x => x.ConfirmNewPassword)
            .NotEmpty()
            .WithMessage("Şifre tekrarı gereklidir")
            .Equal(x => x.NewPassword)
            .WithMessage("Şifreler eşleşmiyor");
    }
}
