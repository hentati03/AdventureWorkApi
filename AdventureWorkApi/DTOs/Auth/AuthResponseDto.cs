namespace AdventureWorkApi.DTOs.Auth;

public class AuthResponseDto
{
    public string Token { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
    public int BusinessEntityId { get; set; }
    public string FullName { get; set; } = null!;
}
