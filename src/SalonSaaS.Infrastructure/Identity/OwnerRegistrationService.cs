
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Identity;

public sealed class OwnerRegistrationService : IOwnerRegistrationService
{
    private const string OwnerRole = "Owner";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SalonSaaSDbContext _dbContext;

    public OwnerRegistrationService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        SalonSaaSDbContext dbContext)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _dbContext = dbContext;
    }

    public async Task<OwnerRegistrationResult> RegisterAsync(
        string firstName,
        string lastName,
        string email,
        string password,
        string salonName,
        CancellationToken cancellationToken)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            // 1. Vérifier que le rôle Owner existe.
            if (!await _roleManager.RoleExistsAsync(OwnerRole))
            {
                var roleResult = await _roleManager.CreateAsync(
                    new IdentityRole(OwnerRole));

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Impossible de créer le rôle Owner : " +
                        string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                }
            }

            // 2. Créer le compte utilisateur.
            var normalizedEmail = email.Trim();

            var user = new ApplicationUser
            {
                FirstName = firstName.Trim(),
                LastName = lastName.Trim(),
                Email = normalizedEmail,
                UserName = normalizedEmail
            };

            var userResult = await _userManager.CreateAsync(user, password);

            if (!userResult.Succeeded)
            {
                ThrowIdentityErrors(userResult, "Password");
            }

            // 3. Attribuer le rôle Owner.
            var roleAssignmentResult =
                await _userManager.AddToRoleAsync(user, OwnerRole);

            if (!roleAssignmentResult.Succeeded)
            {
                ThrowIdentityErrors(roleAssignmentResult, "Role");
            }

            // 4. Générer un slug unique.
            var slug = await GenerateUniqueSlugAsync(
                salonName,
                cancellationToken);

            // 5. Créer le salon.
            var salon = new Salon(user.Id, salonName, slug);

            await _dbContext.Salons.AddAsync(salon, cancellationToken);

            await _dbContext.SaveChangesAsync(cancellationToken);

            // 6. Valider la transaction.
            await transaction.CommitAsync(cancellationToken);

            return new OwnerRegistrationResult(
                user.Id,
                user.Email!,
                salon.Id,
                new[] { OwnerRole });
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private async Task<string> GenerateUniqueSlugAsync(
        string salonName,
        CancellationToken cancellationToken)
    {
        var slugBase = CreateSlugBase(salonName);

        var slug = slugBase;
        var suffix = 2;

        while (await _dbContext.Salons.AnyAsync(
            s => s.Slug == slug,
            cancellationToken))
        {
            var suffixText = $"-{suffix}";
            var maxBaseLength = 100 - suffixText.Length;

            slug = slugBase[..Math.Min(slugBase.Length, maxBaseLength)]
                   + suffixText;

            suffix++;
        }

        return slug;
    }

    private static string CreateSlugBase(string value)
    {
        var normalized = value
            .Trim()
            .ToLowerInvariant()
            .Normalize(NormalizationForm.FormD);

        var builder = new StringBuilder();

        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character)
                == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            builder.Append(character);
        }

        var slug = Regex.Replace(
            builder.ToString(),
            @"[^a-z0-9]+",
            "-").Trim('-');

        return string.IsNullOrWhiteSpace(slug) ? "salon" : slug;
    }

    private static void ThrowIdentityErrors(
        IdentityResult result,
        string propertyName)
    {
        var errors = result.Errors.ToList();

        if (errors.Any(e =>
            e.Code is "DuplicateEmail" or "DuplicateUserName"))
        {
            throw new ConflictException(
                "Un compte existe déjà avec cette adresse email.");
        }

        throw new ValidationException(
            errors.Select(error =>
                new ValidationFailure(propertyName, error.Description)));
    }
}
