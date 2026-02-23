using AdventureWorkApi.Models.Oltp;

namespace AdventureWorkApi.Repositories.Interfaces;

public interface IAuthRepository
{
    Task<EmailAddress?> GetEmailAddressAsync(string email);
    Task<Password?> GetPasswordByBusinessEntityIdAsync(int businessEntityId);
    Task<AppUserProfile?> GetUserProfileAsync(int businessEntityId);
    Task<Person?> GetPersonAsync(int businessEntityId);
    Task<int?> GetAddressIdAsync(int businessEntityId);
    Task<int> RegisterAsync(string firstName, string lastName, string email, string passwordHash, string role);
    Task UpdateLastLoginDateAsync(int businessEntityId);
}
