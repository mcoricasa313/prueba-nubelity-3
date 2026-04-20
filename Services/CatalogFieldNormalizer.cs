using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace pruebatecnica.nubelity.Services;

/// <summary>
/// Normaliza titulo de libro y nombre de autor antes de persistir:
/// mayusculas, sin digitos, sin tildes (enie a N), un solo espacio entre palabras.
/// </summary>
public static class CatalogFieldNormalizer
{
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var s = value.Trim();

        // 1. Convertir a mayusculas
        s = s.ToUpperInvariant();

        // 2. Eliminar numeros
        var withoutDigits = new StringBuilder(s.Length);
        foreach (var c in s)
        {
            if (!char.IsDigit(c))
                withoutDigits.Append(c);
        }

        s = withoutDigits.ToString();

        // 3. Reemplazar tildes/diacriticos; enie (U+00D1) -> N
        s = RemoveDiacritics(s);
        s = s.Replace("\u00D1", "N", StringComparison.Ordinal);

        // 4. Espacios consecutivos -> un unico espacio
        s = Regex.Replace(s, @"\s+", " ", RegexOptions.Compiled).Trim();
        return s;
    }

    private static string RemoveDiacritics(string text)
    {
        var normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        foreach (var c in normalized)
        {
            var cat = CharUnicodeInfo.GetUnicodeCategory(c);
            if (cat != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}
