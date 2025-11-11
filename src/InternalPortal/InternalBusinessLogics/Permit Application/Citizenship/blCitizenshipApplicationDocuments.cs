using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;
using Master.Entity;
using PolicePortal.BusinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationDocuments : blBase
    {
        public blCitizenshipApplicationDocuments(busCitizenshipApplicationDocuments abusCitizenshipApplicationDocuments) : base(abusCitizenshipApplicationDocuments)
        {
            ibusCitizenshipApplicationDocuments = abusCitizenshipApplicationDocuments;
            iDLBase = new dlBase(abusCitizenshipApplicationDocuments.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationDocuments ibusCitizenshipApplicationDocuments { get; private set; }


        public void SaveCitizenshipApplicationDocuments()
        {
            try
            {
                if (ibusCitizenshipApplicationDocuments != null && ibusCitizenshipApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail.Count > 0)
                    {
                        foreach (var documentdetail in ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail)
                        {
                            documentdetail.idoBase.citizenship_application_document_id = ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id;
                            documentdetail.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            blCitizenshipApplicationDocumentDetail lblCitizenshipApplicationDocumentDetail = new blCitizenshipApplicationDocumentDetail(documentdetail);
                            lblCitizenshipApplicationDocumentDetail.SaveCitizenshipDocumentDetails();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void UploadDocumentusingReferenceType()
        {
            try
            {
                if (ibusCitizenshipApplicationDocuments != null && ibusCitizenshipApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail.Count > 0)
                    {
                        foreach (busCitizenshipApplicationDocumentDetail obj in ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail)
                        {
                            obj.idoBase.citizenship_application_document_id = ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id;
                            obj.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                            blCitizenshipApplicationDocumentDetail lblCitizenshipApplicationDocumentDetail = new blCitizenshipApplicationDocumentDetail(obj);
                            lblCitizenshipApplicationDocumentDetail.SaveCitizenshipApplicationDocumentDetail();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void OpenCitizenshipAppDocuments()
        {
            try
            {
                Open();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void LoadCitizenshipApplicationAdditionalDetails()
        {
            try
            {
                ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail = dlBase.Select<busCitizenshipApplicationDocumentDetail>(
                              new string[] { "CITIZENSHIP_APPLICATION_DOCUMENT_ID" }, new string[] { "=" },
                              new object[] { ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id }).ToList();

                if (ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail.Count > 0)
                {
                    foreach (var obj in ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail)
                    {
                        if (obj.ientDocumentFile == null)
                            obj.ientDocumentFile = new entDocumentFile();

                        obj.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(obj.idoBase.document_file_id);
                    }
                }
                else
                {
                    Open();
                    HardDelete();

                    ibusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public void MailSentToPloicePortalIfDocumentIsRejected()
        {
            try
            {
                if (ibusCitizenshipApplicationDocuments != null && ibusCitizenshipApplicationDocuments.idoBase != null
                    && ibusCitizenshipApplicationDocuments.idoBase.is_uploaded_from_pcc != null)
                {
                    ibusCitizenshipApplicationDocuments.userInfo = DBInfo.iDBInfo.iUserInfo;
                    if (ibusCitizenshipApplicationDocuments.idoBase.is_uploaded_from_pcc == "Y")
                    {
                        SendEMailSentToPloicePortalIfDocumentIsRejected(ibusCitizenshipApplicationDocuments);
                        ReuploadedPloicePortalIfDocumentIsRejected();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void ReuploadedPloicePortalIfDocumentIsRejected()
        {
            busPolicePortalUploadDocument lbusPolicePortalUploadDocument = new busPolicePortalUploadDocument();
            try
            {
                if (ibusCitizenshipApplicationDocuments != null && ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id != null)
                {
                    lbusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id = ibusCitizenshipApplicationDocuments.idoBase.police_portal_document_id;
                    blPolicePortalUploadDocument lblPolicePortalUploadDocument = new blPolicePortalUploadDocument(lbusPolicePortalUploadDocument);
                    lblPolicePortalUploadDocument.OpenPolicePortalUploadDocument();
                    lblPolicePortalUploadDocument.ReuploadedPloicePortalIfDocumentIsRejected();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void SendEMailSentToPloicePortalIfDocumentIsRejected(busCitizenshipApplicationDocuments abusCitizenshipApplicationDocuments)
        {
            List<busPolicePortalUploadHistory> ilstbusPolicePortalUploadHistory = new List<busPolicePortalUploadHistory>();
            busPolicePortalUploadHistory lbusPolicePortalUploadHistory = new busPolicePortalUploadHistory();

            try
            {
                if (ibusCitizenshipApplicationDocuments != null && ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id != null)
                {
                    lbusPolicePortalUploadHistory.idoBase.police_portal_upload_document_id = ibusCitizenshipApplicationDocuments.idoBase.police_portal_document_id;
                    blPolicePortalUploadHistory lblPolicePortalUploadHistory = new blPolicePortalUploadHistory(lbusPolicePortalUploadHistory);
                    lbusPolicePortalUploadHistory = lblPolicePortalUploadHistory.OpenPolicePortalUploadHistory();
                    lbusPolicePortalUploadHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                    if (lbusPolicePortalUploadHistory != null)
                    {
                        Thread SecondThread = null;
                        SecondThread = new Thread(
                       new ThreadStart(() => SendMailSentToPloicePortalIfDocumentIsRejected(lbusPolicePortalUploadHistory)));
                        SecondThread.IsBackground = true;
                        SecondThread.Start();

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        private void SendMailSentToPloicePortalIfDocumentIsRejected(busPolicePortalUploadHistory abusPolicePortalUploadHistory)
        {
            string cc_email = string.Empty;
            try
            {
                
                List<string> paramerters = GetMailSentToPloicePortalIfDocumentIsRejected(abusPolicePortalUploadHistory);
                List<string> atteachment_paths = null;
                
                string to_email_id = string.Empty;

                entUser lentuser = new entUser();
                if (abusPolicePortalUploadHistory.idoBase.uploaded_by != null)
                {
                    lentuser = new srvAdminServiceUtility().GetUserByUserLoginId(abusPolicePortalUploadHistory.idoBase.uploaded_by);

                    if (lentuser != null)
                    {
                        to_email_id = lentuser.EmailId;
                    }
                }
                
                string CC_EMAIL = string.Empty;
                string CC_EMAIL2 = string.Empty;
                AddDelimiter(ref CC_EMAIL, CC_EMAIL2);
                Galaxy.Common.UserInfo iUserInfo = abusPolicePortalUploadHistory.userInfo; 
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.PoliceReportDocumentRejectedMail, iUserInfo, atteachment_paths, cc_email);
                InsertPermitApplicaitonEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, iUserInfo, abusPolicePortalUploadHistory);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            void AddDelimiter(ref string str1, string str2)
            {
                if (!string.IsNullOrWhiteSpace(str2))
                {
                    str1 += (!string.IsNullOrWhiteSpace(str1) ? "," : "") + str2;
                }
            }
        }
        private List<string> GetMailSentToPloicePortalIfDocumentIsRejected(busPolicePortalUploadHistory abusPolicePortalUploadHistory)
        {
            List<string> lststring = new List<string>();
            string rejection_reason = string.Empty;
            List<busCitizenshipApplicationDocumentDetailRejectionReason> lstbusCitizenshipApplicationDocumentDetailRejectionReason = new List<busCitizenshipApplicationDocumentDetailRejectionReason>();
            try
            {
                lststring.Add(abusPolicePortalUploadHistory.idoBase.uploaded_by);
                lststring.Add(abusPolicePortalUploadHistory.idoBase.applicant_name);
                lststring.Add(abusPolicePortalUploadHistory.idoBase.applicant_passport_no);
                lststring.Add(Convert.ToString(abusPolicePortalUploadHistory.idoBase.applicant_date_of_birth));
                lststring.Add(abusPolicePortalUploadHistory.idoBase.nationality_description);

                if (ibusCitizenshipApplicationDocuments != null && ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id != null)
                {
                    busCitizenshipApplicationDocumentDetail lbusCitizenshipApplicationDocumentDetail = new busCitizenshipApplicationDocumentDetail();
                    lbusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_id = ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id;
                    blCitizenshipApplicationDocumentDetail lblCitizenshipApplicationDocumentDetail = new blCitizenshipApplicationDocumentDetail(lbusCitizenshipApplicationDocumentDetail);
                    lblCitizenshipApplicationDocumentDetail.OpenMailExemptionApplicationDocumentsDetail();
                    lstbusCitizenshipApplicationDocumentDetailRejectionReason = lblCitizenshipApplicationDocumentDetail.LoadMailCitizenshipApplicationDocumentRejectionReason();
                    if (lstbusCitizenshipApplicationDocumentDetailRejectionReason != null && lstbusCitizenshipApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        List<string> reasons = new List<string>();
                        foreach (busCitizenshipApplicationDocumentDetailRejectionReason reasonItem in lstbusCitizenshipApplicationDocumentDetailRejectionReason)
                        {
                            if (!string.IsNullOrWhiteSpace(reasonItem.idoBase.reason_description))
                            {
                                reasons.Add(reasonItem.idoBase.reason_description);
                            }
                        }

                        rejection_reason = string.Join(",", reasons); // or use "\n" if you want multi-line format
                    }

                }
                lststring.Add(rejection_reason);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return lststring;
        }

        private void InsertPermitApplicaitonEmailHistoryByCommunicationTracking(cdoCommunicationTracking acdoCommunicationTracking, Galaxy.Common.UserInfo aUserInfo, busPolicePortalUploadHistory abusPolicePortalUploadHistory)
        {
            try
            {
                if (acdoCommunicationTracking != null)
                {
                    busPermitApplicationEmailHistory lbusPermitApplicationEmailHistory = new busPermitApplicationEmailHistory();
                    lbusPermitApplicationEmailHistory.userInfo = aUserInfo;
                    lbusPermitApplicationEmailHistory.idoBase.permit_application_id = 0;
                    lbusPermitApplicationEmailHistory.idoBase.email_tracking_id = acdoCommunicationTracking.communication_tracking_id;
                    lbusPermitApplicationEmailHistory.idoBase.sent_by = aUserInfo.userLoginID;
                    lbusPermitApplicationEmailHistory.idoBase.sent_date = DateTime.Now;
                    lbusPermitApplicationEmailHistory.idoBase.status_value = null;
                    blPermitApplicationEmailHistory lblPermitApplicationEmailHistory = new blPermitApplicationEmailHistory(lbusPermitApplicationEmailHistory);
                    lblPermitApplicationEmailHistory.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


    }
}
