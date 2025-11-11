using System.Net.Http;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RestSharp;

namespace Master.ServiceLogic
{
    public class srvMasterService 
    {
        public string _siteKey_ { get; set; }

        private readonly IHttpClientFactory _clientFactory;
        //private const string RecaptchaSecretKey { get; set; }

        
        public srvMasterService()
        {
            if (ConfigurationManager.AppSettings.ContainsKey("CaptchaSecretKey"))
            {
                _siteKey_ = ConfigurationManager.AppSettings["CaptchaSecretKey"].ToString();
            }
           // _clientFactory = clientFactory;
        }
        public bool ValidateRecaptcha(string recaptchaResponse)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(_siteKey_))
                {
                    var client = new RestClient("https://www.google.com/recaptcha/api/siteverify");
                    var request = new RestRequest(Method.POST);
                    request.AddParameter("secret", _siteKey_);
                    request.AddParameter("response", recaptchaResponse);

                    IRestResponse response = client.Execute(request);

                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        // Log the error details
                        Console.WriteLine($"Error: {response.StatusCode} - {response.StatusDescription}");
                        Console.WriteLine($"Content: {response.Content}");
                        return false;
                    }
                    var recaptchaResult = JsonConvert.DeserializeObject<RecaptchaResponse>(response.Content);

                    // Check the reCAPTCHA response status
                    if (!recaptchaResult.Success)
                    {
                        //Console.WriteLine("reCAPTCHA verification failed.");
                        ErrorLog.Instance.WriteErrorLog("reCAPTCHA verification failed.");
                        return false;
                    }

                    //if (recaptchaResult.Score < 0.5)
                    //{
                    //    //Console.WriteLine("reCAPTCHA score is too low.");
                    //    ErrorLog.Instance.WriteErrorLog("reCAPTCHA score is too low.");
                    //    return false;
                    //}
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return true;
        }

        public async Task<bool> ValidateRecaptchaHTTP(string recaptchaResponse)
        {
            var httpClient = new HttpClient();
            //var client = _clientFactory.CreateClient();
            //var response = await client.PostAsync($"https://www.google.com/recaptcha/api/siteverify?secret={_siteKey_}&response={recaptchaResponse}", null);

            //if (!response.IsSuccessStatusCode)
            //{
            //    return false;
            //}

            //var jsonResponse = await response.Content.ReadAsStringAsync();
            //var recaptchaResult = JsonConvert.DeserializeObject<RecaptchaResponse>(jsonResponse);

            //return recaptchaResult.Success && recaptchaResult.Score >= 0.5;

           // httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {authToken}");
            //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",authToken);
            httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json");

           // var json = JsonConvert.SerializeObject(messagePayload);
            //var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await httpClient.PostAsync($"https://www.google.com/recaptcha/api/siteverify?secret={_siteKey_}&response={recaptchaResponse}", null);
            //var response = await httpClient.PostAsync(endpoint, content);

            string responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine(responseContent);
            return true;
        }


        private class RecaptchaResponse
        {
            [JsonProperty("success")]
            public bool Success { get; set; }

            [JsonProperty("score")]
            public float Score { get; set; }

            [JsonProperty("action")]
            public string Action { get; set; }

            [JsonProperty("challenge_ts")]
            public string ChallengeTs { get; set; }

            [JsonProperty("hostname")]
            public string Hostname { get; set; }
        }
    }
}
