using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using PolicePortal.BusinessObject;
using Google.Protobuf;
using AdminUtility;
using DocumentFormat.OpenXml.Spreadsheet;
using Galaxy.Workflow.Runtime;
using ITGAdminServiceContract;
using Galaxy.DBUtility;



namespace InternalBusinessLogics
{

    public class blExemptionApplicationDocuments : blBase
    {
        public busExemptionApplicationDocuments ibusExemptionApplicationDocuments { get; set; }
        public blExemptionApplicationDocuments(busExemptionApplicationDocuments abusExemptionApplicationDocuments) : base(abusExemptionApplicationDocuments)
        {
            ibusExemptionApplicationDocuments = abusExemptionApplicationDocuments;
            iDLBase = new dlBase(ibusExemptionApplicationDocuments.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void OpenExemptionAppDocuments()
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
        public void MailSentToPloicePortalIfDocumentIsRejected()
        {
            try
            {
                if (ibusExemptionApplicationDocuments != null && ibusExemptionApplicationDocuments.idoBase != null
                    && ibusExemptionApplicationDocuments.idoBase.is_uploaded_from_pcc != null)
                {
                    ibusExemptionApplicationDocuments.userInfo = DBInfo.iDBInfo.iUserInfo;
                    if (ibusExemptionApplicationDocuments.idoBase.is_uploaded_from_pcc == "Y")
                    {
                        SendEMailSentToPloicePortalIfDocumentIsRejected(ibusExemptionApplicationDocuments);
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
                if (ibusExemptionApplicationDocuments != null && ibusExemptionApplicationDocuments.idoBase.exemption_application_document_id != null)
                {
                    lbusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id = ibusExemptionApplicationDocuments.idoBase.police_portal_document_id;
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
        private void SendEMailSentToPloicePortalIfDocumentIsRejected(busExemptionApplicationDocuments abusExemptionApplicationDocuments)
        {
            List<busPolicePortalUploadHistory> ilstbusPolicePortalUploadHistory = new List<busPolicePortalUploadHistory>();
            busPolicePortalUploadHistory lbusPolicePortalUploadHistory = new busPolicePortalUploadHistory();

            try
            {
                if (ibusExemptionApplicationDocuments != null && ibusExemptionApplicationDocuments.idoBase.exemption_application_document_id != null)
                {
                    lbusPolicePortalUploadHistory.idoBase.police_portal_upload_document_id = ibusExemptionApplicationDocuments.idoBase.police_portal_document_id;
                    blPolicePortalUploadHistory lblPolicePortalUploadHistory = new blPolicePortalUploadHistory(lbusPolicePortalUploadHistory);
                    lbusPolicePortalUploadHistory = lblPolicePortalUploadHistory.OpenPolicePortalUploadHistory();
                    lbusPolicePortalUploadHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                    if (lbusPolicePortalUploadHistory!= null)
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
            List<busExemptionApplicationDocumentDetailRejectionReason> lstbusExemptionApplicationDocumentDetailRejectionReason=new List<busExemptionApplicationDocumentDetailRejectionReason>();
            try
            { 
                lststring.Add(abusPolicePortalUploadHistory.idoBase.uploaded_by);
                lststring.Add(abusPolicePortalUploadHistory.idoBase.applicant_name);
                lststring.Add(abusPolicePortalUploadHistory.idoBase.applicant_passport_no);
                lststring.Add(Convert.ToString(abusPolicePortalUploadHistory.idoBase.applicant_date_of_birth));
                lststring.Add(abusPolicePortalUploadHistory.idoBase.nationality_description);

                if (ibusExemptionApplicationDocuments != null && ibusExemptionApplicationDocuments.idoBase.exemption_application_document_id != null)
                {
                    busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentDetail = new busExemptionApplicationDocumentDetail();
                    lbusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_id = ibusExemptionApplicationDocuments.idoBase.exemption_application_document_id;
                    blExemptionApplicationDocumentDetail lblExemptionApplicationDocumentDetail = new blExemptionApplicationDocumentDetail(lbusExemptionApplicationDocumentDetail);
                    lblExemptionApplicationDocumentDetail.OpenMailExemptionApplicationDocumentsDetail();
                    lstbusExemptionApplicationDocumentDetailRejectionReason = lblExemptionApplicationDocumentDetail.LoadMailExemptionApplicationDocumentRejectionReason();
                    if (lstbusExemptionApplicationDocumentDetailRejectionReason != null && lstbusExemptionApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        List<string> reasons = new List<string>();
                        foreach (busExemptionApplicationDocumentDetailRejectionReason reasonItem in lstbusExemptionApplicationDocumentDetailRejectionReason)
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
