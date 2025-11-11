using Newtonsoft.Json;
using PaymentInterface.BusinessObjects;
using PaymentInterface.Entity;
using System.Net.Http.Headers;

namespace PaymentInterface.Api
{
    public static class MyCashTransaction
    {
        public static async Task<string> SubmitMyCashTransaction(entImmigrationPaymentTransactionForPayment request)
        {
            try
            {
                if (!string.IsNullOrEmpty(request.PaymentGatewayUrl))
                {
                    HttpClient httpClient = new HttpClient();
                    StringContent formcontent = new StringContent(request.ProviderRequestData);
                    Uri uri = new Uri(request.PaymentGatewayUrl, UriKind.Absolute);
                    formcontent.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                    var response = httpClient.PostAsync(uri, formcontent).Result;
                    request.ProviderResponseData = response.Content.ReadAsStringAsync().Result as string;
                }
            }
            catch (Exception ex)
            {
                request.ProviderResponseData = ex.Message;
            }
            return await Task.FromResult(request.ProviderResponseData);
        }
    }
}
