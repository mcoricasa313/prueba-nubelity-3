using System.ComponentModel.DataAnnotations;

namespace pruebatecnica.nubelity.Models.Dtos;

public sealed class AuthorCreateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres.")]
    [MaxLength(200, ErrorMessage = "El nombre no puede superar 200 caracteres.")]
    public string Name { get; set; } = string.Empty;
}

public sealed class AuthorUpdateDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres.")]
    [MaxLength(200, ErrorMessage = "El nombre no puede superar 200 caracteres.")]
    public string Name { get; set; } = string.Empty;
}

public sealed class BookCreateDto
{
    [Required(ErrorMessage = "El ISBN es obligatorio.")]
    [MinLength(10, ErrorMessage = "El ISBN debe tener al menos 10 caracteres.")]
    [MaxLength(32, ErrorMessage = "El ISBN no puede superar 32 caracteres.")]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessage = "El título es obligatorio.")]
    [MinLength(1, ErrorMessage = "El título no puede estar vacío.")]
    [MaxLength(500, ErrorMessage = "El título no puede superar 500 caracteres.")]
    public string Title { get; set; } = string.Empty;

    [Range(1000, 2100, ErrorMessage = "El año de publicación debe estar entre 1000 y 2100.")]
    public int PublicationYear { get; set; }

    [Required]
    public Guid AuthorId { get; set; }
}

public sealed class BookUpdateDto
{
    [Required(ErrorMessage = "El ISBN es obligatorio.")]
    [MinLength(10, ErrorMessage = "El ISBN debe tener al menos 10 caracteres.")]
    [MaxLength(32, ErrorMessage = "El ISBN no puede superar 32 caracteres.")]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessage = "El título es obligatorio.")]
    [MinLength(1, ErrorMessage = "El título no puede estar vacío.")]
    [MaxLength(500, ErrorMessage = "El título no puede superar 500 caracteres.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessage = "La URL de portada no puede superar 2000 caracteres.")]
    public string? CoverUrl { get; set; }

    [Range(1000, 2100, ErrorMessage = "El año de publicación debe estar entre 1000 y 2100.")]
    public int PublicationYear { get; set; }

    [Required]
    public Guid AuthorId { get; set; }
}

/// <summary>Actualización parcial (PATCH). Solo se aplican propiedades enviadas (no nulas).</summary>
public sealed class BookPatchDto
{
    [MinLength(10, ErrorMessage = "El ISBN debe tener al menos 10 caracteres.")]
    [MaxLength(32, ErrorMessage = "El ISBN no puede superar 32 caracteres.")]
    public string? Isbn { get; set; }

    [MinLength(1, ErrorMessage = "El título no puede estar vacío.")]
    [MaxLength(500, ErrorMessage = "El título no puede superar 500 caracteres.")]
    public string? Title { get; set; }

    [MaxLength(2000, ErrorMessage = "La URL de portada no puede superar 2000 caracteres.")]
    public string? CoverUrl { get; set; }

    [Range(1000, 2100, ErrorMessage = "El año de publicación debe estar entre 1000 y 2100.")]
    public int? PublicationYear { get; set; }

    public Guid? AuthorId { get; set; }
}

public sealed record IsbnValidationResponse(string Isbn, bool Valid);

/// <summary>Actualización parcial (PATCH).</summary>
public sealed class AuthorPatchDto
{
    [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres.")]
    [MaxLength(200, ErrorMessage = "El nombre no puede superar 200 caracteres.")]
    public string? Name { get; set; }
}
