using IBMSIntegrationEntity;
using Newtonsoft.Json;

namespace IBMS_API
{
    public class Common
    {
        public static string GetToken(entIDMSAPIInput aentIDMSAPIInput)
        {
            var content = new
            {
                password = "admin",
                username = "admin"
            };
            // authenticate User  Token
            string url = aentIDMSAPIInput.Url;
            string response = string.Empty;
            HttpHelper.Post(url, aentIDMSAPIInput.AuthenticateUrl, "", JsonConvert.SerializeObject(content), ref response);

            return response;
        }
    }
}
