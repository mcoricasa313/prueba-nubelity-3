namespace pruebatecnica.nubelity.Options;

public sealed class OpenLibraryOptions
{
    public const string SectionName = "OpenLibrary";

    public string BooksApiBaseUrl { get; set; } = "https://openlibrary.org/api/books";
}
