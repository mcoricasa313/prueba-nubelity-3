namespace pruebatecnica.nubelity.Options;

public sealed class IsbnSoapOptions
{
    public const string SectionName = "IsbnSoap";

    /// <summary>URL del endpoint SOAP (POST con sobre SOAP 1.1).</summary>
    public string EndpointUrl { get; set; } = "http://webservices.daehosting.com/services/ISBNService.wso";
}
