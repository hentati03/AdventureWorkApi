using AdventureWorkApi.Data;
using AdventureWorkApi.Models.Oltp;
using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorkApi.Repositories.Implementations;

public class AuthRepository : IAuthRepository
{
    private readonly OltpDbContext _context;

    public AuthRepository(OltpDbContext context)
    {
        _context = context;
    }

    public async Task<EmailAddress?> GetEmailAddressAsync(string email)
    {
        return await _context.EmailAddresses
            .FirstOrDefaultAsync(e => e.EmailAddress1 == email);
    }

    public async Task<Password?> GetPasswordByBusinessEntityIdAsync(int businessEntityId)
    {
        return await _context.Passwords
            .FirstOrDefaultAsync(p => p.BusinessEntityId == businessEntityId);
    }

    public async Task<AppUserProfile?> GetUserProfileAsync(int businessEntityId)
    {
        return await _context.AppUserProfiles
            .FirstOrDefaultAsync(a => a.BusinessEntityId == businessEntityId);
    }

    public async Task<Person?> GetPersonAsync(int businessEntityId)
    {
        return await _context.People
            .FirstOrDefaultAsync(p => p.BusinessEntityId == businessEntityId);
    }

    public async Task<int> RegisterAsync(string firstName, string lastName, string email, string passwordHash, string role)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // 1. Insert BusinessEntity
            var businessEntity = new BusinessEntity
            {
                Rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            };
            _context.BusinessEntities.Add(businessEntity);
            await _context.SaveChangesAsync();

            var beId = businessEntity.BusinessEntityId;

            // 2. Insert Person
            var person = new Person
            {
                BusinessEntityId = beId,
                PersonType = "IN",
                NameStyle = false,
                FirstName = firstName,
                LastName = lastName,
                EmailPromotion = 0,
                Rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            };
            _context.People.Add(person);

            // 3. Insert EmailAddress
            var emailAddress = new EmailAddress
            {
                BusinessEntityId = beId,
                EmailAddress1 = email,
                Rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            };
            _context.EmailAddresses.Add(emailAddress);

            // 4. Insert Password
            var password = new Password
            {
                BusinessEntityId = beId,
                PasswordHash = passwordHash,
                PasswordSalt = "BCrypt", // BCrypt stores salt within the hash
                Rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            };
            _context.Passwords.Add(password);

            // 5. Insert AppUserProfile
            var profile = new AppUserProfile
            {
                BusinessEntityId = beId,
                Role = role,
                IsActive = true,
                CreatedDate = DateTime.Now
            };
            _context.AppUserProfiles.Add(profile);

            // 6. Insert a default Address (required by SalesOrderHeader FK)
            // StateProvinceId = 9 ? "British Columbia", Canada (a safe default in AdventureWorks)
            var address = new Address
            {
                AddressLine1 = "1 Main Street",
                City = "Toronto",
                StateProvinceId = 9,
                PostalCode = "00000",
                Rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            };
            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();

            // 7. Link the address to the BusinessEntity via BusinessEntityAddress
            // AddressTypeId = 2 ? "Home" address type in AdventureWorks
            var businessEntityAddress = new BusinessEntityAddress
            {
                BusinessEntityId = beId,
                AddressId = address.AddressId,
                AddressTypeId = 2,
                Rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            };
            _context.BusinessEntityAddresses.Add(businessEntityAddress);

            // 8. Insert Customer — links PersonId so the user can place orders
            var customer = new Customer
            {
                PersonId = beId,
                Rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            };
            _context.Customers.Add(customer);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return beId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateLastLoginDateAsync(int businessEntityId)
    {
        var profile = await _context.AppUserProfiles
            .FirstOrDefaultAsync(a => a.BusinessEntityId == businessEntityId);

        if (profile != null)
        {
            profile.LastLoginDate = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int?> GetAddressIdAsync(int businessEntityId)
    {
        var businessEntityAddress = await _context.BusinessEntityAddresses
            .Where(a => a.BusinessEntityId == businessEntityId)
            .FirstOrDefaultAsync();

        return businessEntityAddress?.AddressId;
    }
}
