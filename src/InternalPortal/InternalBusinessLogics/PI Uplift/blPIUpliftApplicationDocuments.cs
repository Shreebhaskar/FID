using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;
using Master.Entity;
using PolicePortal.BusinessObject;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPiUpliftApplicationDocuments : blBase
    {
        public blPiUpliftApplicationDocuments(busPiUpliftApplicationDocuments abusPiUpliftApplicationDocuments) : base(abusPiUpliftApplicationDocuments)
        {
            ibusPiUpliftApplicationDocuments = abusPiUpliftApplicationDocuments;
            iDLBase = new dlBase(abusPiUpliftApplicationDocuments.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationDocuments ibusPiUpliftApplicationDocuments { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void OpenPiUpliftApplicationDocuments()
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

        public void SavePIUpliftApplicationDocuments()
        {
            try
            {
                if (ibusPiUpliftApplicationDocuments != null && ibusPiUpliftApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail.Count > 0)
                    {
                        foreach (var documentdetail in ibusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail)
                        {
                            documentdetail.idoBase.pi_uplift_application_documents_id = ibusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_documents_id;
                            documentdetail.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            blPiUpliftApplicationDocumentDetail lblPiUpliftApplicationDocumentDetail = new blPiUpliftApplicationDocumentDetail(documentdetail);
                            lblPiUpliftApplicationDocumentDetail.SavePIUpliftDocumentDetails();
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
                if (ibusPiUpliftApplicationDocuments != null && ibusPiUpliftApplicationDocuments.idoBase != null
                    && ibusPiUpliftApplicationDocuments.idoBase.is_uploaded_from_pcc != null)
                {
                    if (ibusPiUpliftApplicationDocuments.idoBase.is_uploaded_from_pcc == "Y")
                    {
                        SendEMailSentToPloicePortalIfDocumentIsRejected(ibusPiUpliftApplicationDocuments);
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
                if (ibusPiUpliftApplicationDocuments != null && ibusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_documents_id != null)
                {
                    lbusPolicePortalUploadDocument.idoBase.police_portal_upload_document_id = ibusPiUpliftApplicationDocuments.idoBase.police_portal_document_id;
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


        private void SendEMailSentToPloicePortalIfDocumentIsRejected(busPiUpliftApplicationDocuments abusPiUpliftApplicationDocuments)
        {
            List<busPolicePortalUploadHistory> ilstbusPolicePortalUploadHistory = new List<busPolicePortalUploadHistory>();
            busPolicePortalUploadHistory lbusPolicePortalUploadHistory = new busPolicePortalUploadHistory();
            busPolicePortalUploadDocument lbusPolicePortalUploadDocument = new busPolicePortalUploadDocument();

            try
            {
                if (ibusPiUpliftApplicationDocuments != null && ibusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_documents_id != null)
                {
                    abusPiUpliftApplicationDocuments.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusPolicePortalUploadHistory.idoBase.police_portal_upload_document_id = ibusPiUpliftApplicationDocuments.idoBase.police_portal_document_id;               
                    blPolicePortalUploadHistory lblPolicePortalUploadHistory = new blPolicePortalUploadHistory(lbusPolicePortalUploadHistory);
                    lbusPolicePortalUploadHistory = lblPolicePortalUploadHistory.OpenPolicePortalUploadHistory();

                    if (lbusPolicePortalUploadHistory != null)
                    {
                        Thread SecondThread = null;
                        SecondThread = new Thread(
                       new ThreadStart(() => SendMailSentToPloicePortalIfDocumentIsRejected(lbusPolicePortalUploadHistory, abusPiUpliftApplicationDocuments.userInfo)));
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
        private void SendMailSentToPloicePortalIfDocumentIsRejected(busPolicePortalUploadHistory abusPolicePortalUploadHistory, UserInfo userInfo)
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
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.PoliceReportDocumentRejectedMail, userInfo, atteachment_paths, cc_email);
                InsertPermitApplicaitonEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, userInfo, abusPolicePortalUploadHistory);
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
            List<busStudyPermitApplicationDocumentDetailRejectionReason> lstbusStudyPermitApplicationDocumentDetailRejectionReason = new List<busStudyPermitApplicationDocumentDetailRejectionReason>();
            try
            {
                lststring.Add(abusPolicePortalUploadHistory.idoBase.uploaded_by);
                lststring.Add(abusPolicePortalUploadHistory.idoBase.applicant_name);
                lststring.Add(abusPolicePortalUploadHistory.idoBase.applicant_passport_no);
                lststring.Add(Convert.ToString(abusPolicePortalUploadHistory.idoBase.applicant_date_of_birth));
                lststring.Add(abusPolicePortalUploadHistory.idoBase.nationality_description);

                if (ibusPiUpliftApplicationDocuments != null && ibusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_documents_id != null)
                {
                    busStudyPermitApplicationDocumentsDetail lbusStudyPermitApplicationDocumentDetail = new busStudyPermitApplicationDocumentsDetail();
                    lbusStudyPermitApplicationDocumentDetail.idoBase.study_permit_application_document_id = ibusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_documents_id;
                    blStudyPermitApplicationDocumentsDetail lblStudyPermitApplicationDocumentDetail = new blStudyPermitApplicationDocumentsDetail(lbusStudyPermitApplicationDocumentDetail);
                    lblStudyPermitApplicationDocumentDetail.OpenMailStudyPermitApplicationDocumentsDetail();
                    lstbusStudyPermitApplicationDocumentDetailRejectionReason = lblStudyPermitApplicationDocumentDetail.LoadMailStudyPermitApplicationDocumentRejectionReason();
                    if (lstbusStudyPermitApplicationDocumentDetailRejectionReason != null && lstbusStudyPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        List<string> reasons = new List<string>();
                        foreach (busStudyPermitApplicationDocumentDetailRejectionReason reasonItem in lstbusStudyPermitApplicationDocumentDetailRejectionReason)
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
