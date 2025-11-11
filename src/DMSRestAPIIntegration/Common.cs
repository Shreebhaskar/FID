using Galaxy.Common;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Serializers.NewtonsoftJson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMSRestAPIIntegration
{
    public static class Common
    {
        public static string Execute<T>(this RestRequest request, RestClient _client, out string Err)
        {
            Err = null;
            request.Timeout = 320000;
            JsonSerializerSettings serializersettings = JsonUtility.GetSerializerSettings();
            serializersettings.DateTimeZoneHandling = DateTimeZoneHandling.Unspecified;
            _client.UseNewtonsoftJson(serializersettings);
            IRestResponse response = _client.Execute(request);
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return response.Content;
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                Err = response.Content;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(response.Content))
                {
                    Err = response.ErrorException + " " + response.ErrorMessage;
                }
                else
                {
                    Err = response.Content;
                }
            }
            return string.Empty;
        }
    }
}
