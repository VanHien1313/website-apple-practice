using System.ComponentModel.DataAnnotations;

namespace AuraApi.Dtos;

public sealed class Credentials
{
    private string email = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
    [RegularExpression(@"[^\s@]+@[^\s@]+", ErrorMessage = "Địa chỉ email không hợp lệ.")]
    [StringLength(254, ErrorMessage = "Email dài tối đa 254 ký tự.")]
    public string Email { get => email; init => email = value?.Trim() ?? string.Empty; }

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Mật khẩu phải dài từ 8 đến 128 ký tự.")]
    public string Password { get; init; } = string.Empty;
}

public sealed record UserProfile(int Id, string Email);
