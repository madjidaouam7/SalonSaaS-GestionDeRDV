using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Application.Common.Exceptions;

namespace SalonSaaS.Api.Exceptions;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problemDetails = new ProblemDetails
        {
            Instance = httpContext.Request.Path
        };

        switch (exception)
        {
            case ValidationException validationException:
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Erreur de validation";
                problemDetails.Detail = "Une ou plusieurs erreurs de validation sont survenues.";

                problemDetails.Extensions["errors"] =
                    validationException.Errors
                        .GroupBy(error => error.PropertyName)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Select(error => error.ErrorMessage).ToArray());

                break;

            case InvalidDataException:
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Fichier invalide";
                problemDetails.Detail = "Le fichier fourni n'est pas une image valide ou dépasse les limites autorisées.";
                break;

            case ConflictException:
                problemDetails.Status = StatusCodes.Status409Conflict;
                problemDetails.Title = "Conflit";
                problemDetails.Detail = exception.Message;
                break;

            case KeyNotFoundException:
                problemDetails.Status = StatusCodes.Status404NotFound;
                problemDetails.Title = "Ressource introuvable";
                problemDetails.Detail = exception.Message;
                break;

            case UnauthorizedAccessException:
                problemDetails.Status = StatusCodes.Status403Forbidden;
                problemDetails.Title = "Accès refusé";
                problemDetails.Detail = "Vous n'avez pas l'autorisation d'effectuer cette opération.";
                break;

            case InvalidCredentialsException:
                problemDetails.Status = StatusCodes.Status401Unauthorized;
                problemDetails.Title = "Authentification échouée";
                problemDetails.Detail = exception.Message;
                break;

            case NotFoundException ex:
                problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Ressource introuvable",
                    Detail = ex.Message
                };
                break;


            default:
                problemDetails.Status = StatusCodes.Status500InternalServerError;
                problemDetails.Title = "Erreur interne";
                problemDetails.Detail = "Une erreur inattendue est survenue.";

                _logger.LogError(
                    exception,
                    "Une erreur inattendue est survenue lors du traitement de la requête.");

                break;
        }

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        var written = await _problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });

        if (!written)
        {
            httpContext.Response.ContentType = "application/problem+json";

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken);
        }

        return true;
    }
}
