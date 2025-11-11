using ITGCommonServiceContract;
using Newtonsoft.Json;
using PaymentInterface.Entity;
using RestSharp;
using System;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Policy;

namespace PaymentInterface.Api
{
    internal static class MPaisaTransaction
    {
        internal static async Task<string> SendResponseToPermitReceiptApi(entImmigrationPaymentTransactionForPayment request)
        {
            if (request != null)
            {
                if (!string.IsNullOrEmpty(request.ReceiptURL))
                {
                    Uri uri = new Uri(request.ReceiptURL, UriKind.Absolute);
                    entStringData lentStringData = new entStringData() { Data = request.ReceiptResponse };
                    RestClient _client = new RestClient();
                    RestRequest restrequest = new RestRequest(uri, Method.Post);
                    restrequest.AddJsonBody(lentStringData);
                    RestResponse response = _client.Execute(restrequest);
                    request.ProviderResponseData = response.Content;
                }
            }
            return await Task.FromResult(request.ProviderResponseData);
        }

        internal static async Task<string> SubmitMpaisaTransaction(entImmigrationPaymentTransactionForPayment request)
        {
            if (!string.IsNullOrEmpty(request.PaymentGatewayUrl))
            {
                HttpClient httpClient = new HttpClient();
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                httpClient.BaseAddress = new Uri(request.PaymentGatewayUrl, UriKind.Absolute);
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                try
                {
                    var result = await httpClient.GetAsync(request.ProviderRequestData);
                    request.ProviderResponseData = result.Content.ReadAsStringAsync().Result as string;
                }
                catch (Exception ex)
                {
                    request.ProviderResponseData = ex.Message;
                }
            }
            return await Task.FromResult(request.ProviderResponseData);
        }
    }
}
