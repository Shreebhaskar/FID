using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;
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
    public class blVisitorsVisaApplicationDocuments : blBase
    {
        public blVisitorsVisaApplicationDocuments(busVisitorsVisaApplicationDocuments abusVisitorsVisaApplicationDocuments) : base(abusVisitorsVisaApplicationDocuments)
        {
            ibusVisitorsVisaApplicationDocuments = abusVisitorsVisaApplicationDocuments;
            iDLBase = new dlBase(abusVisitorsVisaApplicationDocuments.idoBase);
        }
        public busVisitorsVisaApplicationDocuments ibusVisitorsVisaApplicationDocuments { get; private set; }
        public void OpenVisitorsVisaAppDocuments()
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
        public void UploadDocumentusingReferenceType()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocuments != null && ibusVisitorsVisaApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails != null && ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails.Count > 0)
                    {
                        foreach (busVisitorsVisaApplicationDocumentDetail obj in ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                        {
                            obj.idoBase.visitors_visa_application_documents_id = ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id;
                            obj.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(obj);
                            lblVisitorsVisaApplicationDocumentDetail.SaveVisitorsVisaApplicationDocumentDetail();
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


        public void MailSentToPloicePortalIfDocumentIsRejected()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocuments != null && ibusVisitorsVisaApplicationDocuments.idoBase != null
                    && ibusVisitorsVisaApplicationDocuments.idoBase.is_uploaded_from_pcc != null)
                {
                    ibusVisitorsVisaApplicationDocuments.userInfo = DBInfo.iDBInfo.iUserInfo;
                    if (ibusVisitorsVisaApplicationDocuments.idoBase.is_uploaded_from_pcc == "Y")
                    {
                        SendEMailSentToPloicePortalIfDocumentIsRejected(ibusVisitorsVisaApplicationDocuments);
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
                if (ibusVisitorsVisaApplicationDocuments != null && ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id != null)
                {
                    lbusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id = ibusVisitorsVisaApplicationDocuments.idoBase.police_portal_document_id;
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
        private void SendEMailSentToPloicePortalIfDocumentIsRejected(busVisitorsVisaApplicationDocuments abusVisitorsVisaApplicationDocuments)
        {
            List<busPolicePortalUploadHistory> ilstbusPolicePortalUploadHistory = new List<busPolicePortalUploadHistory>();
            busPolicePortalUploadHistory lbusPolicePortalUploadHistory = new busPolicePortalUploadHistory();

            try
            {
                if (ibusVisitorsVisaApplicationDocuments != null && ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id != null)
                {
                    lbusPolicePortalUploadHistory.idoBase.police_portal_upload_document_id = ibusVisitorsVisaApplicationDocuments.idoBase.police_portal_document_id;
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
            List<busVisitorsVisaApplicationDocumentDetailRejectionReason> lstbusVisitorsVisaApplicationDocumentDetailRejectionReason = new List<busVisitorsVisaApplicationDocumentDetailRejectionReason>();
            try
            {
                lststring.Add(abusPolicePortalUploadHistory.idoBase.uploaded_by);
                lststring.Add(abusPolicePortalUploadHistory.idoBase.applicant_name);
                lststring.Add(abusPolicePortalUploadHistory.idoBase.applicant_passport_no);
                lststring.Add(Convert.ToString(abusPolicePortalUploadHistory.idoBase.applicant_date_of_birth));
                lststring.Add(abusPolicePortalUploadHistory.idoBase.nationality_description);

                if (ibusVisitorsVisaApplicationDocuments != null && ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id != null)
                {
                    busVisitorsVisaApplicationDocumentDetail lbusVisitorsVisaApplicationDocumentDetail = new busVisitorsVisaApplicationDocumentDetail();
                    lbusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_documents_id = ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id;
                    blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(lbusVisitorsVisaApplicationDocumentDetail);
                    lblVisitorsVisaApplicationDocumentDetail.OpenMailVisitorsVisaApplicationDocumentsDetail();
                    lstbusVisitorsVisaApplicationDocumentDetailRejectionReason = lblVisitorsVisaApplicationDocumentDetail.LoadMailVisitorsVisaApplicationDocumentRejectionReason();
                    if (lstbusVisitorsVisaApplicationDocumentDetailRejectionReason != null && lstbusVisitorsVisaApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        List<string> reasons = new List<string>();
                        foreach (busVisitorsVisaApplicationDocumentDetailRejectionReason reasonItem in lstbusVisitorsVisaApplicationDocumentDetailRejectionReason)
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
