using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Identity;

public class UserAuthenticationService : IUserAuthenticationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SalonSaaSDbContext _dbContext;

    public UserAuthenticationService(
        UserManager<ApplicationUser> userManager,
        SalonSaaSDbContext dbContext)
    {
        _userManager = userManager;
        _dbContext = dbContext;
    }

    public async Task<UserAuthenticationResult> AuthenticateAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email.Trim());

        if (user is null || !user.IsActive)
            throw new InvalidCredentialsException();

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);

        if (!isPasswordValid)
            throw new InvalidCredentialsException();

        var roles = await _userManager.GetRolesAsync(user);

        var salonId = await _dbContext.Salons
            .Where(s => s.OwnerId == user.Id)
            .Select(s => (Guid?)s.Id)
            .SingleOrDefaultAsync(cancellationToken);

        return new UserAuthenticationResult(
            user.Id,
            user.Email!,
            salonId,
            roles.ToList());
    }

    public async Task<UserAuthenticationResult?> GetUserByIdAsync(
    string userId,
    CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null || !user.IsActive)
            return null;

        var roles = await _userManager.GetRolesAsync(user);

        var salonId = await _dbContext.Salons
            .Where(s => s.OwnerId == user.Id)
            .Select(s => (Guid?)s.Id)
            .SingleOrDefaultAsync(cancellationToken);

        return new UserAuthenticationResult(
            user.Id,
            user.Email!,
            salonId,
            roles.ToList());
    }
}
