using Microsoft.AspNetCore.Http;

namespace pruebatecnica.nubelity.Exceptions;

public abstract class AppException : Exception
{
    public abstract int StatusCode { get; }
    public string? ProblemTitle { get; init; }

    protected AppException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}

public sealed class BadRequestAppException : AppException
{
    public override int StatusCode => StatusCodes.Status400BadRequest;

    public BadRequestAppException(string message) : base(message)
    {
        ProblemTitle = "Solicitud no válida";
    }
}

public sealed class ServiceUnavailableAppException : AppException
{
    public override int StatusCode => StatusCodes.Status503ServiceUnavailable;

    public ServiceUnavailableAppException(string message, Exception? inner = null) : base(message, inner)
    {
        ProblemTitle = "Servicio no disponible";
    }
}
