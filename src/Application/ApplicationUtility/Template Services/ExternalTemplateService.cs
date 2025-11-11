using ApplicationObjects;
using Galaxy.Common;
using ITGCommonServiceContract;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static ApplicationConstants.EmbassyConstants;

namespace ApplicationUtility
{
    public class ExternalTemplateService : IDisposable
    {
        readonly RestClient _client;

        public ExternalTemplateService()
        {
            _client = new RestClient(ConfigurationManager.AppSettings["TemplateExecutionURL"]);
        }


        public byte[] PrintAppliedEmployerRegisteredApplication(busEmployerRegistration abusEmployerRegistration)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("Employer_Registered_Application", Method.POST);
                request.AddJsonBody(abusEmployerRegistration);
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
        public byte[] PrintAppliedEmbassyRegisteredApplication(busEmbassyRegistration abusEmbassyRegistration)
        {
            try
            {
                string Err;                           
                RestRequest request = new RestRequest("Embassy_Registered_Application", Method.POST);
                request.AddJsonBody(abusEmbassyRegistration);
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
        public byte[] PrintAppliedAgentRegisteredApplication(busAgentRegistration abusAgentRegistration)
        {
            try
            {

                var obj = JsonConvert.SerializeObject(abusAgentRegistration);
                string Err;
                RestRequest request = new RestRequest("Agent_Registered_Application", Method.POST);
                request.AddJsonBody(abusAgentRegistration);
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

        public byte[] PrintCharacterDeclaration(List<busWorkPermitApplicationCharactorDeclaration> alstbusWorkPermitApplicationCharactorDeclaration)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("Charactor_Declaration", Method.POST);
                request.AddJsonBody(alstbusWorkPermitApplicationCharactorDeclaration);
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

        public byte[] PrintCharacterDeclaration(List<busStudyPermitApplicationCharactorDeclaration> lstbusStudyPermitApplicationCharactorDeclaration)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("Charactor_Declaration", Method.POST);
                request.AddJsonBody(lstbusStudyPermitApplicationCharactorDeclaration);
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

        public byte[] PrintAppliedPermitApplication(busPermitApplication abusPermitApplication)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("Permit_Application", Method.POST);
                request.AddJsonBody(abusPermitApplication);
                //var obj=JsonUtility.SerializeObject(abusPermitApplication);
                //ErrorLog.Instance.WriteErrorLog(obj);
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

        public byte[] PrintInvestorAppliedPermitApplication(busPermitApplication abusPermitApplication)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("Investor_Permit", Method.POST);
                request.AddJsonBody(abusPermitApplication);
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

        public byte[] PrintPermit(busPermitApplication abusPermitApplication)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("Print_Permit", Method.POST);
                request.AddJsonBody(abusPermitApplication);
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


        public byte[] PrintPermitLetter(busPrintPermit abusPrintPermit)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("PRINT_PERMIT", Method.POST);
                request.AddJsonBody(abusPrintPermit);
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

        public byte[] PrintRejectionLetter(busPrintRejectionLetter abusPrintRejectionLetter)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("PRINT_REJECTION", Method.POST);
                request.AddJsonBody(abusPrintRejectionLetter);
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

        public byte[] PrintRejectionLetterForAppeal(busPrintRejectionLetter abusPrintRejectionLetter)
        {
            try
            {
                string Err;
                //var obj1 = JsonUtility.SerializeObject(abusPrintRejectionLetter);
                //ErrorLog.Instance.WriteErrorLog(obj1);
                RestRequest request = new RestRequest("PRINT_REJECTION_APPEAL", Method.POST);
                request.AddJsonBody(abusPrintRejectionLetter);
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

        public byte[] GeneratePaymentTransactionReceipt(DataSet aentStringData)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("Print_Payment_Receipt", Method.POST);
                //request.AddJsonBody(aentStringData);
                request.AddJsonBody(aentStringData);

                var response = request.ExecuteTemplateServiceAsync(_client, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }
                string result = Encoding.UTF8.GetString(response.RawBytes);



                return response.RawBytes;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                return null;
            }
        }


        public byte[] GenerateAllTransactionReceipt(DataSet aentStringData)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("Print_Payment_Receipt_full", Method.POST);
                request.AddJsonBody(aentStringData);

                var response = request.ExecuteTemplateServiceAsync(_client, out Err);
                if (!string.IsNullOrEmpty(Err))
                {
                    throw new Exception(Err);
                }
                string result = Encoding.UTF8.GetString(response.RawBytes);



                return response.RawBytes;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                return null;
            }
        }


        public byte[] PrintVisitorsVisaAppliedPermitApplication(busPermitApplication abusPermitApplication)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("visitor_visa", Method.POST);
                request.AddJsonBody(abusPermitApplication);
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



        public byte[] PrintStudyPermitAppliedPermitApplication(busPermitApplication abusPermitApplication)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("STUDY_PERMIT", Method.POST);
                request.AddJsonBody(abusPermitApplication);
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

        public byte[] PrintPIUpliftAppliedPermitApplication(busPermitApplication abusPermitApplication)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("PRINT_PIUPLIFT_APPLICATION", Method.POST);
                request.AddJsonBody(abusPermitApplication);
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

        public byte[] PrintImmigrationSearchAppliedPermitApplication(busPermitApplication abusPermitApplication)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("PRINT_IMMIGRATION_SEARCH_APPLICATION", Method.POST);
                request.AddJsonBody(abusPermitApplication);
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


        public byte[] PrintStudyPermitLetter(DataSet ldtset)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("PRINT_STUDY_PERMIT", Method.POST);
                request.AddJsonBody(ldtset);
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
        public byte[] PrintResidentPermitAppliedPermitApplication(busPermitApplication abusPermitApplication)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("RESIDENT_PERMIT", Method.POST);
                request.AddJsonBody(abusPermitApplication);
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

        public byte[] PrintCharacterDeclarationf(List<busResidentPermitApplicationCharactorDeclaration> alstbusResidentPermitApplicationCharactorDeclaration)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("Charactor_Declaration", Method.POST);
                request.AddJsonBody(alstbusResidentPermitApplicationCharactorDeclaration);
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
        public byte[] PrintResidentPermitLetter(DataSet ldtset)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("PRINT_RESIDENT_PERMIT", Method.POST);
                request.AddJsonBody(ldtset);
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

        public byte[] PrintAppliedInstitutionRegisteredApplication(busInstitutionRegistration abusInstitutionRegistration)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("Institution_Registered_Application", Method.POST);
                request.AddJsonBody(abusInstitutionRegistration);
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


        public byte[] PrintCitizenshipAppliedPermitApplication(busPermitApplication abusPermitApplication)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("CITIZENSHIP_SUBMIT", Method.POST);
                request.AddJsonBody(abusPermitApplication);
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
        public byte[] PrintExemptionAppliedPermitApplication(busPermitApplication lbusExemptionApplication)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("EXEMPTION", Method.POST);
                request.AddJsonBody(lbusExemptionApplication);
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
        public byte[] PrintExemptionLetter(busPrintPermit abusPrintPermit)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("PRINT_PERMIT_EXEMPTION", Method.POST);
                request.AddJsonBody(abusPrintPermit);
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

        public byte[] PrintCitizenshipRejectionLetter(busPrintRejectionLetter abusPrintRejectionLetter)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("PRINT_CITIZENSHIP_REJECTION", Method.POST);
                request.AddJsonBody(abusPrintRejectionLetter);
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

        public byte[] PrintPIUpliftApprovalLetter(DataSet ldtset)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("PRINT_PI_UPLIFT_APPROVAL", Method.POST);
                request.AddJsonBody(ldtset);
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



        public byte[] PrintPIUpliftRejectionLetter(DataSet ldtset)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest("PRINT_PI_UPLIFT_REJECTION", Method.POST);
                request.AddJsonBody(ldtset);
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

        public byte[] PrintImmigrationSearchApprovalLetter(DataSet ldtset,string letter_type)
        {
            try
            {
                string Err;
                RestRequest request = new RestRequest(letter_type, Method.POST);
                request.AddJsonBody(ldtset);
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
    }
}
