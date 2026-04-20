using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;

namespace pruebatecnica.nubelity.ConnectedServices.IsbnSoap;

public partial class ISBNServiceSoapClient
{
    static partial void ConfigureEndpoint(ServiceEndpoint serviceEndpoint, ClientCredentials clientCredentials)
    {
        if (serviceEndpoint.Binding is BasicHttpBinding http)
        {
            http.SendTimeout = TimeSpan.FromSeconds(30);
            http.ReceiveTimeout = TimeSpan.FromSeconds(30);
            http.OpenTimeout = TimeSpan.FromSeconds(30);
            http.CloseTimeout = TimeSpan.FromSeconds(30);
        }
    }
}
