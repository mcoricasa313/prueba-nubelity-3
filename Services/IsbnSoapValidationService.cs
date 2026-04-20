using System.ServiceModel;
using Microsoft.Extensions.Options;
using pruebatecnica.nubelity.ConnectedServices.IsbnSoap;
using pruebatecnica.nubelity.Options;

namespace pruebatecnica.nubelity.Services;

/// <summary>
/// Validacion de ISBN mediante el cliente generado (dotnet-svcutil) desde el WSDL del servicio.
/// </summary>
public sealed class IsbnSoapValidationService : IIsbnValidationService, IDisposable
{
    private readonly ISBNServiceSoapClient _client;

    public IsbnSoapValidationService(IOptions<IsbnSoapOptions> options)
    {
        var binding = new BasicHttpBinding
        {
            MaxReceivedMessageSize = int.MaxValue,
            MaxBufferSize = int.MaxValue,
            ReaderQuotas = System.Xml.XmlDictionaryReaderQuotas.Max,
            AllowCookies = true,
            SendTimeout = TimeSpan.FromSeconds(30),
            ReceiveTimeout = TimeSpan.FromSeconds(30),
            OpenTimeout = TimeSpan.FromSeconds(30),
            CloseTimeout = TimeSpan.FromSeconds(30)
        };

        _client = new ISBNServiceSoapClient(binding, new EndpointAddress(options.Value.EndpointUrl));
    }

    public async Task<bool> IsValidAsync(string normalizedIsbn, CancellationToken cancellationToken = default)
    {
        _ = cancellationToken;

        if (normalizedIsbn.Length == 13)
        {
            var response = await _client.IsValidISBN13Async(normalizedIsbn).ConfigureAwait(false);
            return response.Body.IsValidISBN13Result;
        }

        if (normalizedIsbn.Length == 10)
        {
            var response = await _client.IsValidISBN10Async(normalizedIsbn).ConfigureAwait(false);
            return response.Body.IsValidISBN10Result;
        }

        throw new ArgumentException("ISBN normalizado debe tener 10 o 13 caracteres.", nameof(normalizedIsbn));
    }

    public void Dispose()
    {
        try
        {
            if (_client.State == CommunicationState.Faulted)
                _client.Abort();
            else
                _client.Close();
        }
        catch (CommunicationException)
        {
            _client.Abort();
        }
        catch (TimeoutException)
        {
            _client.Abort();
        }
    }
}
