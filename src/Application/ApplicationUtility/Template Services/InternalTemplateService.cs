using ApplicationObjects;
using DocumentFormat.OpenXml.Spreadsheet;
using Galaxy.Common;
using ITGCommonServiceContract;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ApplicationUtility
{
    public class InternalTemplateService : IDisposable
    {
        readonly RestClient _client;

        public InternalTemplateService()
        {
            _client = new RestClient(ConfigurationManager.AppSettings["TemplateExecutionURL"]);
        }


        public byte[] PrintPermitLetter(busPrintPermit abusPrintPermit)
        {
            try
            {
                string Err;

                var obj = JsonConvert.SerializeObject(abusPrintPermit);

                RestRequest request = new RestRequest("PRINT_PERMIT", Method.POST);
                request.AddJsonBody(abusPrintPermit);
                var response = request.ExecuteTemplateServiceAsync(_client, out Err);
                //ErrorLog.Instance.WriteErrorLog(response.StatusDescription);
                //ErrorLog.Instance.WriteErrorLog(response.Content);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }
                return response.RawBytes;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                return null;
            }
        }
        public byte[] PrintRejectionLetter(busPrintRejectionLetter abusPrintRejectionLetter)
        {
            try
            {
                string Err;
                var obj=JsonUtility.SerializeObject(abusPrintRejectionLetter);
                RestRequest request = new RestRequest("PRINT_REJECTION", Method.POST);
                request.AddJsonBody(abusPrintRejectionLetter);
                var response = request.ExecuteTemplateServiceAsync(_client, out Err);
                ErrorLog.Instance.WriteErrorLog(response.StatusDescription);
                ErrorLog.Instance.WriteErrorLog(response.Content);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }
                return response.RawBytes;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                return null;
            }
        }

        public byte[] PrintRejectionLetterForAppeal(busPrintRejectionLetter abusPrintRejectionLetter)
        {
            try
            {
                string Err;
                var obj=JsonUtility.SerializeObject(abusPrintRejectionLetter);
                RestRequest request = new RestRequest("PRINT_REJECTION_APPEAL", Method.POST);
                request.AddJsonBody(abusPrintRejectionLetter);
                var response = request.ExecuteTemplateServiceAsync(_client, out Err);
                ErrorLog.Instance.WriteErrorLog(response.StatusDescription);
                ErrorLog.Instance.WriteErrorLog(response.Content);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }
                return response.RawBytes;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                return null;
            }
        }

        public byte[] PrintRejectionLetterExemption(busPrintRejectionLetter abusPrintRejectionLetter)
        {
            try
            {
                string Err;
                var obj = JsonUtility.SerializeObject(abusPrintRejectionLetter);
                RestRequest request = new RestRequest("PRINT_REJECTION_EXTENSION", Method.POST);
                request.AddJsonBody(abusPrintRejectionLetter);
                var response = request.ExecuteTemplateServiceAsync(_client, out Err);
                ErrorLog.Instance.WriteErrorLog(response.StatusDescription);
                ErrorLog.Instance.WriteErrorLog(response.Content);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }
                return response.RawBytes;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                return null;
            }
        }

        public byte[] PrintPermitLetterVisitorsVisa(DataSet aDataSet)
        {     
            try
            {           
                string Err = string.Empty;
                RestRequest request = new RestRequest("PRINT_PERMIT_VISA", Method.POST);
                request.AddJsonBody(aDataSet);
                var response = request.ExecuteTemplateServiceAsync(_client, out Err);

                if (!string.IsNullOrEmpty(Err))
                {
                    ErrorLog.Instance.WriteErrorLog(Err);
                }

                if (string.IsNullOrEmpty(Err))
                {
                    return response.RawBytes;
                }
                else
                {
                    return null;
                }
                    
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                return null;
            }
        }

        public byte[] PrintRejectionVisitorsVisa(DataSet aDataSet)
        {
            try
            {

                var obj = JsonConvert.SerializeObject(aDataSet);
                string Err;
                RestRequest request = new RestRequest("PRINT_REJECTION_VISA", Method.POST);
                request.AddJsonBody(aDataSet);
                var response = request.ExecuteTemplateServiceAsync(_client, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }
                return response.RawBytes;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                return null;
            }
        }

        public byte[] PrintRejectionVisitorsPermitExtension(entStringData aentStringData)
        {
            try
            {
                var obj = JsonConvert.SerializeObject(aentStringData);
                string Err;
                RestRequest request = new RestRequest("PRINT_REJECTION_VISA_EXTENSION", Method.POST);
                request.AddJsonBody(aentStringData);
                var response = request.ExecuteTemplateServiceAsync(_client, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }
                return response.RawBytes;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                return null;
            }
        }

        public void Dispose()
        {
            try
            {
                if (_client != null)
                {
                    IClientChannel clntChannel = _client as IClientChannel;
                    if (clntChannel != null)
                    {
                        if (clntChannel.State == CommunicationState.Faulted)
                        {
                            clntChannel.Abort();
                        }
                        else if (clntChannel.State != CommunicationState.Closed)
                        {
                            clntChannel.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                IClientChannel clntChannel = _client as IClientChannel;
                if (clntChannel != null)
                {
                    if (clntChannel.State == CommunicationState.Faulted)
                    {
                        clntChannel.Abort();
                    }
                }
            }
        }
    }
}
