using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace pruebatecnica.nubelity.Services;

public static class IsbnNormalizer
{
    public static bool TryNormalize(string? isbn, [NotNullWhen(true)] out string? normalized, out string? error)
    {
        normalized = null;
        error = null;

        if (string.IsNullOrWhiteSpace(isbn))
        {
            error = "El ISBN es obligatorio.";
            return false;
        }

        var sb = new StringBuilder();
        foreach (var c in isbn.Trim().ToUpperInvariant())
        {
            if (c is >= '0' and <= '9')
                sb.Append(c);
            else if (c is '-' or ' ')
                continue;
            else if (c == 'X' && sb.Length == 9)
                sb.Append(c);
            else
            {
                error = "El ISBN contiene caracteres no válidos.";
                return false;
            }
        }

        var s = sb.ToString();
        if (s.Length is not (10 or 13))
        {
            error = "El ISBN debe tener 10 o 13 caracteres (sin guiones).";
            return false;
        }

        normalized = s;
        return true;
    }
}
