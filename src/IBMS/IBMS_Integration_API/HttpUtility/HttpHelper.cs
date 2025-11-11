using System.Net.Http.Headers;

namespace IBMS_API
{
    public sealed class HttpHelper
    {
        private static HttpClient _httpClient;
        private static HttpResponseMessage httpResponse;
        private static HttpContent _content;


        #region Http Caller

        private async static Task<HttpResponseMessage> GetAsync(Uri uri)
        {
            using (_httpClient)
            {
                httpResponse = await _httpClient.GetAsync(uri);
            }
            return await Task.FromResult(httpResponse);
        }
        private async static Task<HttpResponseMessage> PostAsync(string routePath, HttpContent httpcContent)
        {
            using (_httpClient)
            {
                httpResponse = await _httpClient.PostAsync(routePath, httpcContent);
            }
            return httpResponse;
        }
        private async static Task<HttpResponseMessage> PatchAsync(string routePath, HttpContent httpcContent)
        {
            using (_httpClient)
            {
                httpResponse = await _httpClient.PatchAsync(routePath, httpcContent);
            }
            return httpResponse;
        }
        private static string GetStringResult(HttpResponseMessage response)
        {
            if (response.Content == null)
            {
                return string.Empty;
            }

            return response.Content.ReadAsStringAsync().Result;
        }

        #endregion

        #region Internal Callers 

        private static bool InternalGet(string baseAddress, string routePath, ref string responseBody)
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Uri uri = new Uri(baseAddress + routePath);
            try
            {
                var response = GetAsync(uri).GetAwaiter().GetResult();
                responseBody = GetStringResult(response);
                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            return false;
        }
        private static bool InternalPost(string baseAddress, string routePath, string token, string content, ref string responseBody)
        {
            var handler = new HttpClientHandler
            {
                // Disable certificate validation (only for development)
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            _httpClient = new HttpClient(handler);
            //_httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseAddress);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
            }
            _content = new StringContent(content);
            _content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            try
            {
                var response = PostAsync(routePath, _content).GetAwaiter().GetResult();
                responseBody = GetStringResult(response);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            return false;
        }
        private static bool InternalPatch(string baseAddress, string routePath, string token, string content, ref string responseBody)
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseAddress);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
            }
            _content = new StringContent(content);
            _content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            try
            {
                var response = PatchAsync(routePath, _content).GetAwaiter().GetResult();
                responseBody = GetStringResult(response);

                if (response.IsSuccessStatusCode)
                    return true;
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            return false;
        }

        #endregion

        #region Public Callers 

        public static bool Get(string baseAddress, string routePath, ref string responseBody)
        {
            return InternalGet(baseAddress, routePath, ref responseBody);
        }
        public static bool Post(string baseAddress, string routePath, string token, string content, ref string responseBody)
        {
            return InternalPost(baseAddress, routePath, token, content, ref responseBody);
        }
        public static bool Patch(string baseAddress, string routePath, string token, string content, ref string responseBody)
        {
            return InternalPatch(baseAddress, routePath, token, content, ref responseBody);
        }

        #endregion
    }
}
