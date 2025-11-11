using Galaxy.Common;
using RestSharp;
using Newtonsoft.Json;
using RestSharp.Serializers.NewtonsoftJson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IBMSIntegrationEntity;
using System.Globalization;
using DocumentFormat.OpenXml.EMMA;

namespace IBMSIntegrationBusinessLogic
{
    public static class IBMSUtility
    {
        public static string Execute(this RestRequest request, RestClient _client, out string Err, entIDMSAPIInput aentIDMSAPIInput)
        {
            try
            {
                Err = null;

                request = new RestRequest("IBMSIntegrationPost", Method.Post);
                request.AddJsonBody(aentIDMSAPIInput);
                var serializersettings = JsonUtility.GetSerializerSettings();

                serializersettings.DateTimeZoneHandling = DateTimeZoneHandling.Unspecified;
                object p = _client.UseNewtonsoftJson(serializersettings);

                RestResponse response = _client.Execute(request);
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
                return default;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }


        }

        public static string ConvertToDateBindFormat(string datetimeString, List<string> list)
        {
            string text = string.Empty;
            if (!string.IsNullOrWhiteSpace(datetimeString))
            {
                DateTime dateTime;
                if (list.Count == 0)
                {
                    list.AddRange(CultureInfo.CurrentCulture.DateTimeFormat.GetAllDateTimePatterns().ToList());
                }
                AddIBMSSystemDateTimeformat(list);

                if (ConfigurationManager.AppSettings.Keys.Contains("ClientDateTimeFormat"))
                {
                    text = ConfigurationManager.AppSettings["ClientDateTimeFormat"];
                }
                
                if (!string.IsNullOrEmpty(text))
                {
                    if (!list.Contains(text))
                    {
                        list.Add(text);
                    }
                }
                

                if (DateTime.TryParseExact(datetimeString, list.ToArray(), CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
                {
                    DateTime validDate =  DateTime.ParseExact(Convert.ToString(datetimeString), list.ToArray(), CultureInfo.CurrentCulture);
                    return validDate.ToString(text);
                }
                else
                {
                    return datetimeString;
                }
            }
            return string.Empty;

        }

        private static void AddIBMSSystemDateTimeformat(List<string> list)
        {
            if (list == null)
                list = new List<string>();

            List<string> formats = Dateformats();
            foreach (string format in formats)
            {
                if (!list.Contains(format))
                {
                    list.Add(format);
                }
            }
        }
        private static List<string> Dateformats()
        {
            List<string> list = new List<string>();

            list.Add("dd/MM/yyyy");
            list.Add("dd/MM/yyyy HH:mm");
            list.Add("dd/MM/yyyy HH:mm:ss");
            list.Add("dd/MM/yyyy H: mm: ss");
            list.Add("dd/MM/yyyy h.mm.ss tt");
            list.Add("dd/MM/yyyy hh: mm: ss tt");

            return list;
        }
    } 
}
