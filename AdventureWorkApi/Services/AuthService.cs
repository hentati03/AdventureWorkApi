using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AdventureWorkApi.DTOs.Auth;
using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace AdventureWorkApi.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _config;

    public AuthService(IUnitOfWork unitOfWork, IConfiguration config)
    {
        _unitOfWork = unitOfWork;
        _config = config;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        // Check if email already exists
        var existing = await _unitOfWork.Auth.GetEmailAddressAsync(dto.Email);
        if (existing != null)
            throw new InvalidOperationException("Email already registered.");

        // Hash the password with BCrypt
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        // Normalize role — only allow "Admin" or "Client", default to "Client"
        var role = (dto.Role?.Trim().ToLower() == "admin") ? "Admin" : "Client";

        // Register (inserts into all 5 tables in a transaction)
        var businessEntityId = await _unitOfWork.Auth.RegisterAsync(
            dto.FirstName, dto.LastName, dto.Email, passwordHash, role);

        // Generate JWT
        var token = GenerateToken(businessEntityId, dto.Email, role);

        return new AuthResponseDto
        {
            Token = token,
            Email = dto.Email,
            Role = role,
            BusinessEntityId = businessEntityId,
            FullName = $"{dto.FirstName} {dto.LastName}"
        };
    }


    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        // 1. Find email
        var emailRecord = await _unitOfWork.Auth.GetEmailAddressAsync(dto.Email);
        if (emailRecord == null)
            throw new UnauthorizedAccessException("Invalid email or password.");

        var beId = emailRecord.BusinessEntityId;

        // 2. Get password hash
        var passwordRecord = await _unitOfWork.Auth.GetPasswordByBusinessEntityIdAsync(beId);
        if (passwordRecord == null)
            throw new UnauthorizedAccessException("Invalid email or password.");

        // 3. Get user profile
        var profile = await _unitOfWork.Auth.GetUserProfileAsync(beId);
        if (profile == null || !profile.IsActive)
            throw new UnauthorizedAccessException("Account is inactive or not found.");

        // 4. Verify password
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, passwordRecord.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        // 5. Get person for name
        var person = await _unitOfWork.Auth.GetPersonAsync(beId);

        // 6. Update last login date
        await _unitOfWork.Auth.UpdateLastLoginDateAsync(beId);

        // 7. Generate JWT
        var token = GenerateToken(beId, dto.Email, profile.Role);

        return new AuthResponseDto
        {
            Token = token,
            Email = dto.Email,
            Role = profile.Role,
            BusinessEntityId = beId,
            FullName = $"{person?.FirstName} {person?.LastName}"
        };
    }

    private string GenerateToken(int businessEntityId, string email, string role)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, businessEntityId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                double.Parse(_config["Jwt:ExpiresInMinutes"]!)),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
