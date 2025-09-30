using System.ComponentModel.DataAnnotations;

namespace KuaforSistemi.Core.DTOs;

/// <summary>
/// Kullanıcı kayıt DTO'su
/// </summary>
public class RegisterDto : BaseDto
{
    [Required(ErrorMessage = "E-posta adresi gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Şifre gereklidir")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "Şifre tekrarı gereklidir")]
    [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor")]
    public string? ConfirmPassword { get; set; }

    [Required(ErrorMessage = "Ad gereklidir")]
    public string? FirstName { get; set; }

    [Required(ErrorMessage = "Soyad gereklidir")]
    public string? LastName { get; set; }

    [Required(ErrorMessage = "Telefon numarası gereklidir")]
    public string? PhoneNumber { get; set; }

    public string? Phone { get; set; }

    public DateTime? BirthDate { get; set; }

    public string? Gender { get; set; }

    [Required(ErrorMessage = "Kullanım şartlarını kabul etmelisiniz")]
    public bool AcceptTerms { get; set; }

    public bool AcceptMarketing { get; set; }

    [Required(ErrorMessage = "Kullanıcı adı gereklidir")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-50 karakter arasında olmalıdır")]
    public string UserName { get; set; } = string.Empty;



    [Required(ErrorMessage = "Ad soyad gereklidir")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir")]
    public string FullName { get; set; } = string.Empty;

 

    public int? IsletmeId { get; set; }

    public string Role { get; set; } = "Calisan";
}
