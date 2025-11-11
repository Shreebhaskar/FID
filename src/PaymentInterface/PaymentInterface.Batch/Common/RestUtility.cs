using Galaxy.Common;
using PaymentInterface.Batch;
using RestSharp;

namespace FNPFSABS_Batch
{
    public static class RestUtility
    {
        static RestClient _client = new RestClient(Galaxy.Common.ConfigurationManager.AppSettings["PaymentInterfaceApi"]);

        public static string RestPost<T>(T requestData, string relative_path) where T : class
        {
            string responseData = string.Empty;
            try
            {
                RestRequest request = new RestRequest(relative_path, Method.Post);
                request.AddJsonBody(requestData);
                request.Timeout = Convert.ToInt32(PayBatchUtility.GetAppsettingVauleByKey("RestResponseTimeout"));
                RestResponse response = _client.Execute(request);
                responseData = response.Content;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return responseData;
        }

        public static string RestGet(string relative_path)
        {
            string responseData = string.Empty;
            try
            {
                RestRequest request = new RestRequest(relative_path, Method.Get);
                request.Timeout = Convert.ToInt32(PayBatchUtility.GetAppsettingVauleByKey("RestResponseTimeout"));
                RestResponse response = _client.Execute(request);
                responseData = response.Content;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return responseData;
        }
    }
}
