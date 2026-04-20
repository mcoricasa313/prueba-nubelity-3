namespace pruebatecnica.nubelity.Services;

public interface IIsbnValidationService
{
    /// <summary>
    /// Valida el ISBN mediante el servicio SOAP configurado (IsValidISBN10 / IsValidISBN13).
    /// </summary>
    /// <param name="normalizedIsbn">ISBN sin guiones (10 o 13 caracteres).</param>
    Task<bool> IsValidAsync(string normalizedIsbn, CancellationToken cancellationToken = default);
}
