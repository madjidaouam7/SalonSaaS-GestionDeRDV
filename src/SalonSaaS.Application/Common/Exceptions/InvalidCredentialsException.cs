namespace SalonSaaS.Application.Common.Exceptions;

public class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException()
        : base("Email ou mot de passe incorrect.")
    {
    }
}
