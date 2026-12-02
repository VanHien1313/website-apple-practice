namespace AuraApi.Models;

public sealed class AppUser
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string NormalizedEmail { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
}
