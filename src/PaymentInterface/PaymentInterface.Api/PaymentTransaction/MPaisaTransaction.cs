using ITGCommonServiceContract;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentInterface.Entity;
using RestSharp;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text;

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
            string token = string.Empty;
            if (!string.IsNullOrEmpty(request.PaymentGatewayUrl))
            {
                string routePath = "/live/API/generateAuth";

                string Url = "https://payments.m-paisa.com";

                HttpClient httpClients = new HttpClient();
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                httpClients.BaseAddress = new Uri(Url, UriKind.Absolute);
                httpClients.DefaultRequestHeaders.Accept.Clear();
                httpClients.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                var content = new
                {
                    clientId = "24713",
                    clientSecret = "8A3E0404C419498A8636CF91C55EDBE3"
                };

                string json = JsonConvert.SerializeObject(content);

                var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    var result = await httpClients.PostAsync(routePath, httpContent);
                    var responseString = result.Content.ReadAsStringAsync().Result as string;

                    dynamic data = JsonConvert.DeserializeObject(responseString);

                    token = data.token;
                }
                catch(Exception ex)
                {
                    request.ProviderResponseData = ex.Message;
                }


                string Urls = "https://payments.m-paisa.com/live/API/";
                HttpClient httpClient = new HttpClient();
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                httpClient.BaseAddress = new Uri(Urls, UriKind.Absolute);
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                if (!string.IsNullOrEmpty(token))
                {
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                }
                try
                {
                    var result = await httpClient.GetAsync(request.ProviderRequestData);
                    request.ProviderResponseData = result.Content.ReadAsStringAsync().Result as string;
                   Console.WriteLine(request.ProviderResponseData);

                    var responseJson = JsonConvert.DeserializeObject<dynamic>(request.ProviderResponseData);
                    request.Token = token;  // adjust "token" to match the actual JSON key
                   
                }
                catch (Exception ex)
                {
                    request.ProviderResponseData = ex.Message;
                }
            }
            return await Task.FromResult(request.ProviderResponseData);
        }

        internal static async Task<string> StatusCheckMpaisaTransaction(entImmigrationPaymentTransactionForPayment request)
        {
            if (!string.IsNullOrEmpty(request.PaymentGatewayUrl))
            {
                string token = string.Empty;
                string routePath = "live/API/generateAuth";

                string Url = "https://payments.m-paisa.com";

                HttpClient httpClients = new HttpClient();
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                httpClients.BaseAddress = new Uri(Url, UriKind.Absolute);
                httpClients.DefaultRequestHeaders.Accept.Clear();
                httpClients.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                var content = new
                {
                    clientId = "24713",
                    clientSecret = "8A3E0404C419498A8636CF91C55EDBE3"
                };

                string json = JsonConvert.SerializeObject(content);

                var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    var result = await httpClients.PostAsync(routePath, httpContent);
                    var responseString = result.Content.ReadAsStringAsync().Result as string;

                    dynamic data = JsonConvert.DeserializeObject(responseString);

                    token = data.token;
                }
                catch (Exception ex)
                {
                    request.ProviderResponseData = ex.Message;
                }


                HttpClient httpClient = new HttpClient();
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                httpClient.BaseAddress = new Uri(request.PaymentGatewayUrl, UriKind.Absolute);
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                if (!string.IsNullOrEmpty(token))
                {
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                }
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
