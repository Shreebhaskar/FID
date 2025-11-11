using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Wordprocessing;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using IBMSIntegrationEntity;
using ITGCommonServiceContract;
using Master.Entity;
using Newtonsoft.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static ApplicationConstants.PermitApplicationConstants;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchApplication : blPermitApplication
    {
        public blImmigrationSearchApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {
            ibusPermitApplication = abusPermitApplication;
            iDLBase = new dlBase(abusPermitApplication.idoBase);
        }

        [DataMember]
        public busPermitApplication ibusPermitApplication { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusPermitApplication.idoBase.old_value = string.Empty;
            ibusPermitApplication.idoBase.old_value = JsonUtility.SerializeObject(ibusPermitApplication.idoBase);
            return base.BeforeSave();
        }

        public void CreateNewImmigrationApplication()
        {
            try
            {
                ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.pending_submission_status_value;
                ibusPermitApplication.idoBase.applied_date = DateTime.Now;
                ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ientbussinessAddress = new srvMasterServiceUtility().CreateNewAddress();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entAddress OpenAddress(long addressid)
        {
            entAddress lentAddress = new entAddress();
            try
            {
                if (addressid > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    lentAddress = lPortalRegistrationLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void OpenImmigrationSearchApplication()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    iDLBase.UpdateConfigValueDescription();


                    if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        DataSet ldtset = dlBase.SelectSP("APP_SP_Load_Immigration_Search_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
                            new object[] { ibusPermitApplication.idoBase.permit_application_id });
                        if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                        {
                            var OBJ = JsonUtility.SerializeObject(ldtset);


                            // Assigned Officer History
                            if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                            {
                                ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory = blBase.GetList<busPermitApplicationAssignedOfficerHistory>(ldtset.Tables[1]).ToList();
                                foreach (var officerHistory in ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory)
                                {
                                    officerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(officerHistory.idoBase.assigned_by);
                                    officerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(officerHistory.idoBase.assigned_to);
                                }
                            }

                            // Status History
                            if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                            {
                                ibusPermitApplication.ilstbusPermitApplicationStatusHistory = blBase.GetList<busPermitApplicationStatusHistory>(ldtset.Tables[2]).ToList();
                                if (ibusPermitApplication.ilstbusPermitApplicationStatusHistory != null && ibusPermitApplication.ilstbusPermitApplicationStatusHistory.Count > 0)
                                {
                                    foreach (var statusHistory in ibusPermitApplication.ilstbusPermitApplicationStatusHistory)
                                    {
                                        statusHistory.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(statusHistory.idoBase.changed_by);
                                    }
                                }
                            }

                            if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusImmigrationSearchApplication = blBase.GetList<busImmigrationSearchApplication>(ldtset.Tables[4]).FirstOrDefault();
                            }


                            List<busImmigrationSearchApplicationDocuments> lstApplicantionDOc = new List<busImmigrationSearchApplicationDocuments>();
                            List<busImmigrationSearchApplicationDocumentDetail> lstApplicationDocDetail = new List<busImmigrationSearchApplicationDocumentDetail>();

                            if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                            {
                                lstApplicantionDOc = blBase.GetList<busImmigrationSearchApplicationDocuments>(ldtset.Tables[5]).ToList();

                            }

                            if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                            {
                                lstApplicationDocDetail = blBase.GetList<busImmigrationSearchApplicationDocumentDetail>(ldtset.Tables[6]).ToList();
                            }


                            // Primary Applicant details
                            if (ldtset.Tables[8] != null && ldtset.Tables[8].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail = blBase.GetList<busImmigrationSearchApplicationPrimaryApplicantDetail>(ldtset.Tables[8]).FirstOrDefault();

                                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.modified_by != null)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.modified_by);
                                }

                                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientResidentialAddress = OpenAddress(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientResidentialAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientPostalAddress = OpenAddress(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientPostalAddress = new entAddress();
                                }


                                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail != null)
                                {
                                    //Document
                                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id > 0)
                                    {
                                        if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                        {
                                            ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value).ToList();

                                            if (ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicationDocuments != null && ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                            {
                                                foreach (var documents in ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicationDocuments)
                                                {
                                                    documents.ilstbusImmigrationSearchApplicationDocumentDetail = lstApplicationDocDetail
                                                        .Where(x => x.idoBase.immigration_search_application_documents_id == documents.idoBase.immigration_search_application_documents_id).ToList();

                                                    foreach (var docDetail in documents.ilstbusImmigrationSearchApplicationDocumentDetail)
                                                    {
                                                        if (docDetail.idoBase.changed_by != null)
                                                        {
                                                            docDetail.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(docDetail.idoBase.changed_by);
                                                        }
                                                        if (docDetail.ientDocumentFile == null)
                                                            docDetail.ientDocumentFile = new entDocumentFile();
                                                        docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                                    }
                                                }

                                            }
                                        }
                                    }

                                }
                                // Primary Applicant details dependent
                                if (ldtset.Tables[9] != null && ldtset.Tables[9].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationApplicantOtherCurrentPassport = blBase.GetList<busImmigrationSearchApplicationApplicantOtherCurrentPassport>(ldtset.Tables[9]).FirstOrDefault();
                                }

                                if (ldtset.Tables[10] != null && ldtset.Tables[10].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationApplicantOtherPreviousPassport = blBase.GetList<busImmigrationSearchApplicationApplicantOtherPreviousPassport>(ldtset.Tables[10]).FirstOrDefault();
                                }

                                if (ldtset.Tables[11] != null && ldtset.Tables[11].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationPermitDetails = blBase.GetList<busImmigrationSearchApplicationPermitDetails>(ldtset.Tables[11]).FirstOrDefault();
                                }

                                if (ldtset.Tables[12] != null && ldtset.Tables[12].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.lstbusImmigrationSearchApplicationDeclaration = blBase.GetList<busImmigrationSearchApplicationDeclaration>(ldtset.Tables[12]).ToList();
                                }

                                if (ldtset.Tables[13] != null && ldtset.Tables[13].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusReceipt = blBase.GetList<busReceipt>(ldtset.Tables[13]).FirstOrDefault();
                                }

                                if (ldtset.Tables[14] != null && ldtset.Tables[14].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ilstbusPermitApplicationEmailHistory = blBase.GetList<busPermitApplicationEmailHistory>(ldtset.Tables[14]).ToList();

                                    if (ibusPermitApplication.ilstbusPermitApplicationEmailHistory != null && ibusPermitApplication.ilstbusPermitApplicationEmailHistory.Count > 0)
                                    {
                                        foreach (busPermitApplicationEmailHistory lbusPermitApplicationEmailHistory in ibusPermitApplication.ilstbusPermitApplicationEmailHistory)
                                        {
                                            if (lbusPermitApplicationEmailHistory.idoBase != null && lbusPermitApplicationEmailHistory.idoBase.email_tracking_id > 0)
                                            {
                                                lbusPermitApplicationEmailHistory.ientCommunicationTracking = AdminWrapper.OpenCommunicationTracking(lbusPermitApplicationEmailHistory.idoBase.email_tracking_id);
                                            }

                                        }
                                    }
                                }


                                if (ldtset.Tables[15] != null && ldtset.Tables[15].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail = blBase.GetList<busImmigrationSearchApplicationAssistingPersonDetail>(ldtset.Tables[15]).FirstOrDefault();

                                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.idoBase.bussiness_address_id > 0)
                                    {
                                        ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ientbussinessAddress = OpenAddress(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.idoBase.bussiness_address_id);
                                    }
                                }

                                if (ldtset.Tables[16] != null && ldtset.Tables[16].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAuthorizedRecipientsInformation = blBase.GetList<busImmigrationSearchApplicationAuthorizedRecipientsInformation>(ldtset.Tables[16]).FirstOrDefault();
                                }


                                busImmigrationSearchApplicationDocuments lstApplicationdoc = new busImmigrationSearchApplicationDocuments();

                                if (ldtset.Tables[17] != null && ldtset.Tables[17].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments = blBase.GetList<busImmigrationSearchApplicationDocuments>(ldtset.Tables[17]).LastOrDefault();
                                }


                                if (ldtset.Tables[18] != null && ldtset.Tables[18].Rows.Count > 0)
                                {
                                    List<busImmigrationSearchApplicationDocumentDetail> lstApplicationDocDetaill = new List<busImmigrationSearchApplicationDocumentDetail>();
                                    lstApplicationDocDetaill = blBase.GetList<busImmigrationSearchApplicationDocumentDetail>(ldtset.Tables[18]).ToList();

                                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments != null && lstApplicationDocDetaill != null)
                                    {

                                        ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments.ilstbusImmigrationSearchApplicationDocumentDetail = lstApplicationDocDetaill
                                                .Where(x => x.idoBase.immigration_search_application_documents_id == ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments.idoBase.immigration_search_application_documents_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments.ilstbusImmigrationSearchApplicationDocumentDetail)
                                        {
                                            if (docDetail.idoBase.changed_by != null)
                                            {
                                                docDetail.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(docDetail.idoBase.changed_by);
                                            }
                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }



                                    }
                                }



                                if (ldtset.Tables[19] != null && ldtset.Tables[19].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason = blBase.GetList<busPermitApplicationRecommendationRejectReason>(ldtset.Tables[19]).ToList();

                                    entListString lentListString = new entListString();

                                    if (ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason != null && ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason.Count > 0)
                                    {
                                        foreach (var obj in ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason)
                                        {
                                            string reject_reason_single = string.Empty;
                                            if (obj.idoBase.is_checked == MasterConstants.YesConst)
                                            {
                                                if (obj.idoBase.reason_value != PermitApplicationConstants.PermitApplication.other_reject_reason_value && obj.idoBase.reason_value != PermitApplicationConstants.PermitApplication.section_reject_reason_value)
                                                {
                                                    reject_reason_single = obj.idoBase.reason_description;
                                                }
                                                else if (obj.idoBase.reason_value == PermitApplicationConstants.PermitApplication.other_reject_reason_value)
                                                {
                                                    reject_reason_single = obj.idoBase.other_reason;
                                                }
                                                else if (obj.idoBase.reason_value == PermitApplicationConstants.PermitApplication.section_reject_reason_value)
                                                {
                                                    if (!string.IsNullOrWhiteSpace(obj.idoBase.reason_description))
                                                    {
                                                        // Replace first <span></span> with section_suffix_1
                                                        string firstReplacement = ReplaceFirstOccurrence(obj.idoBase.reason_value, "<span></span>", obj.idoBase.section_suffix_1);

                                                        // Replace second <span></span> with section_suffix_2
                                                        reject_reason_single = ReplaceFirstOccurrence(firstReplacement, "<span></span>", obj.idoBase.section_suffix_2);
                                                    }
                                                }
                                                lentListString.Data.Add(reject_reason_single);
                                            }
                                        }
                                        ibusPermitApplication.lstrejectionreason = lentListString;
                                    }

                                }


                                if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusOfflinePaymentTransaction = blBase.GetList<busOfflinePaymentTransaction>(ldtset.Tables[20]).FirstOrDefault();
                                }

                                List<busImmigrationSearchApplicationDocuments> lstApplicationAuthorDoc = new List<busImmigrationSearchApplicationDocuments>();

                                if (ldtset.Tables[23] != null && ldtset.Tables[23].Rows.Count > 0)
                                {
                                    lstApplicationAuthorDoc = blBase.GetList<busImmigrationSearchApplicationDocuments>(ldtset.Tables[23]).ToList();
                                }

                                if (ldtset.Tables[24] != null && ldtset.Tables[24].Rows.Count > 0)
                                {
                                    List<busImmigrationSearchApplicationDocumentDetail> lstApplicationAuthorDocDetaill = new List<busImmigrationSearchApplicationDocumentDetail>();
                                    lstApplicationAuthorDocDetaill = blBase.GetList<busImmigrationSearchApplicationDocumentDetail>(ldtset.Tables[24]).ToList();

                                    if (lstApplicationAuthorDocDetaill != null)
                                    {
                                        if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail != null)
                                        {


                                            ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ilstbusImmigrationSearchApplicationDocuments =
                                                lstApplicationAuthorDoc.Where(x => x.idoBase.document_for_source_id == ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.idoBase.immigration_search_application_assisting_person_detail_id).ToList();

                                            foreach (var documents in ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ilstbusImmigrationSearchApplicationDocuments)
                                            {
                                                documents.ilstbusImmigrationSearchApplicationDocumentDetail = lstApplicationAuthorDocDetaill
                                                    .Where(x => x.idoBase.immigration_search_application_documents_id == documents.idoBase.immigration_search_application_documents_id
                                                    && documents.idoBase.document_for_source_id == ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.idoBase.immigration_search_application_assisting_person_detail_id).ToList();

                                                foreach (var docDetail in documents.ilstbusImmigrationSearchApplicationDocumentDetail)
                                                {
                                                    if (docDetail.idoBase.changed_by != null)
                                                    {
                                                        docDetail.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(docDetail.idoBase.changed_by);
                                                    }
                                                    if (docDetail.ientDocumentFile == null)
                                                        docDetail.ientDocumentFile = new entDocumentFile();
                                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                                }
                                            }
                                        }
                                    }
                                }

                                if (ldtset.Tables[27] != null && ldtset.Tables[27].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationParentsDetails = blBase.GetList<busImmigrationSearchApplicationParentsDetails>(ldtset.Tables[27]).FirstOrDefault();
                                }

                                if (ldtset.Tables[28] != null && ldtset.Tables[28].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ilstbusImmigrationSearchApplicationProofOfCitizenshipDetails = blBase.GetList<busImmigrationSearchApplicationProofOfCitizenshipDetails>(ldtset.Tables[28]).ToList();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveImmigrationApplicationBasedOnStepNumber()
        {
            try
            {
                blImmigrationSearchApplication lblImmigrationSearchApplication = new blImmigrationSearchApplication(ibusPermitApplication);

                if (lblImmigrationSearchApplication != null)
                {
                    lblImmigrationSearchApplication.SavePermitApplication();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SavePermitApplication()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.step_no))
                {

                    switch (ibusPermitApplication.idoBase.step_no)
                    {
                        case PermitApplicationConstants.StudyPermitSteps.PrimryApplicant:
                            {
                                SavePrimaryApplicantDetail();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.PassportrDetail:
                            {
                                SavePrimaryApplicantpassportDetail();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.ApplicantAddressDetails:
                            {
                                SaveImmigrationSearchApplicantAddressDetails();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.parentsholdingfijiDetails:
                            {
                                SavePermitDetails();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.AuthorizedRecipientsInformation:
                            {
                                SaveParentsDetailsforLatebirthregistration();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.AssistanceDetails:
                            {
                                SaveImmigrationSearchApplicationAssistingPersonDetail();
                                break;
                            }

                        case PermitApplicationConstants.StudyPermitSteps.AdditionalDetails:
                            {
                                SaveImmigrationSearchPrimaryApplicantAdditionalInfo();
                                break;
                            }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveParentsDetailsforLatebirthregistration()
        {
            try
            {
                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id > 0)
                {
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationParentsDetails.idoBase.immigration_search_application_primary_applicant_detail_id = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id;

                    blImmigrationSearchApplicationParentsDetails lblImmigrationSearchApplicationPermitDetails = new blImmigrationSearchApplicationParentsDetails(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationParentsDetails);
                    lblImmigrationSearchApplicationPermitDetails.SaveParentsDetailsforLatebirthregistration();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SavePermitDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id > 0)
                {
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationPermitDetails.idoBase.immigration_search_application_primary_applicant_detail_id = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id;

                    blImmigrationSearchApplicationPermitDetails lblImmigrationSearchApplicationPermitDetails = new blImmigrationSearchApplicationPermitDetails(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationPermitDetails);
                    lblImmigrationSearchApplicationPermitDetails.SaveApplicationPrimaryApplicantDetailsOfPermit();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
       

        public void SavePrimaryApplicantDetail()
        {

            SaveImmigrationSearchApplication();
            if (ibusPermitApplication.idoBase.permit_application_id > 0 && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
            {
                ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.permit_application_id = ibusPermitApplication.idoBase.permit_application_id;
                SaveImmigrationSearchInfoApplication();
                if (ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id > 0 && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_id = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id;
                    SaveImmigrationSearchApplicationPrimaryApplicantDetail();
                }
            }
        }

        public void SaveImmigrationSearchApplication()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null)
                {
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.permit_application_no))
                    {
                        ibusPermitApplication.idoBase.permit_application_no = GenerateImmigrationSearchApplicationRefNO(ibusPermitApplication.idoBase.permit_application_no);
                    }
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        static object _RefNoLocks = new object();
        private string GenerateImmigrationSearchApplicationRefNO(string permit_application_no)
        {
            _RefNoLocks = new object();
            string ref_no = string.Empty;
            try
            {
                lock (_RefNoLocks)
                {
                    if (string.IsNullOrEmpty(permit_application_no))
                    {
                        string term = string.Empty;
                        if (ibusPermitApplication.ibusImmigrationSearchApplication != null && ibusPermitApplication.ibusImmigrationSearchApplication.idoBase != null)
                        {
                            int Permit_type_id = 0;
                            string permit_type_value = string.Empty;

                            if(ibusPermitApplication.idoBase.permit_type_value == "OTHER")
                            {
                                if(ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value == "DIRQL")
                                {
                                    permit_type_value = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value;
                                }
                                else
                                {
                                    permit_type_value = "OTHER";
                                }
                            }
                            else
                            {
                                permit_type_value = ibusPermitApplication.idoBase.permit_type_value;
                            }


                                DataSet dt = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_GeneratePIUpliftApplicationRefNo, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                            new object[] { ibusPermitApplication.idoBase.permit_type_id, permit_type_value, "ApplicationRefNo" });
                            if (dt != null && dt.Tables[0].Rows.Count > 0)
                            {
                                ref_no = dt.Tables[0].Rows[0][0].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ref_no;
        }


        private void SaveImmigrationSearchInfoApplication()
        {
            try
            {
                if (ibusPermitApplication.ibusPiUpliftApplication != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blImmigrationSearchApplicationInformation lblImmigrationSearchApplicationInformation = new blImmigrationSearchApplicationInformation(ibusPermitApplication.ibusImmigrationSearchApplication);
                    lblImmigrationSearchApplicationInformation.SaveImmigrationSearchApplication();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public  void SaveImmigrationSearchApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blImmigrationSearchApplicationPrimaryApplicantDetail lblImmigrationSearchApplicationPrimaryApplicantDetail = new blImmigrationSearchApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail);
                    lblImmigrationSearchApplicationPrimaryApplicantDetail.SaveImmigrationSearchApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SavePrimaryApplicantpassportDetail()
        {
            try
            {
                ibusPermitApplication.errorMsgList = new List<uMessage>();
                ValidateDatawithIBMS();
                ValidateApplicationPrimaryApplicantPassportAndCitizenship();

                if (ibusPermitApplication.idoBase != null && ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        blImmigrationSearchApplicationInformation lblImmigrationSearchApplicationInformation = new blImmigrationSearchApplicationInformation(ibusPermitApplication.ibusImmigrationSearchApplication);
                        lblImmigrationSearchApplicationInformation.SaveImmigrationSearchApplication();

                        SaveImmigrationSearchApplicationPrimaryApplicantPassportDetail();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void ValidateDatawithIBMS()
        {
            try
            {
                if (ApplicationWrapper.IsValidateToBeCheck(PermitApplicationConstants.PermitApplication.PermitApplicationConfigIDForDMS,
                                PermitApplicationConstants.PermitApplication.PermitApplicationConfigValueforDMS,
                                PermitApplicationConstants.PermitApplication.IsIBMSPermitValidationRequiredForImmigrationSerarch))
                {
                    if (ibusPermitApplication.idoBase.permit_type_value == "ISPER" || ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value == "CALRE")
                    {
                        UpdatedetailsfromIBMSForTravelHistory();
                    }
                    if (ibusPermitApplication.idoBase.permit_type_value == "ISPAS")
                    {
                        UpdatedetailsfromIBMSForPassportDetails();
                    }
                    if (ibusPermitApplication.idoBase.permit_type_value == "ISHIS" || ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value == "CALRE" || ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value == "RENIN")
                    {
                        UpdatedetailsfromIBMSForPermitHistory();
                    }
                    CalculationforPeriodofResidence();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception("Border Management service is down.Please Contact Adminstrator");
            }
        }

        public void CalculationforPeriodofResidence()
        {
            try
            {
                if (ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value == "CALRE")
                {
                    // Declare lists outside so they can be used later
                    var travelHistory = new List<(DateTime Start, DateTime End)>();
                    var permitActivePeriods = new List<(DateTime Start, DateTime End)>();

                   
                    // Build Travel History
                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantTravelHistoryDetails != null &&
                        ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantTravelHistoryDetails.Count > 0)
                    {
                        DateTime exits = new DateTime();
                        foreach (var obj in ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantTravelHistoryDetails)
                        {
                            DateTime entry = Convert.ToDateTime(obj.idoBase.entry_date).Date;

                            if (obj.idoBase.exit_date != null)
                            {
                                exits = Convert.ToDateTime(obj.idoBase.exit_date).Date;
                            }
                            else
                            {
                                exits = DateTime.Now.Date;
                            }

                            // Add to list
                            travelHistory.Add((entry, exits));

                        }
                    }

                    // Build Permit History
                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPermitDetails != null &&
                        ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPermitDetails.Count > 0)
                    {
                        DateTime exit = new DateTime();
                        foreach (var obj in ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPermitDetails)
                        {
                            if (obj.idoBase.permit_type_value != "SP"  && obj.idoBase.permit_type_value != "VP")
                            {
                                if(obj.idoBase.permit_type_value != "10")
                                {
                                    int yearsBack = 0;
                                    if (ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_other_type_value == "IMNAT")
                                    {
                                         yearsBack = 10; // 🔹 Change this value (3, 5, 10...) as needed
                                    }
                                    else if (ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_other_type_value == "CHFHC")
                                    {
                                         yearsBack = 5; // 🔹 Change this value (3, 5, 10...) as needed
                                    }
                                    else if (ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_other_type_value == "SPCTZ")
                                    {
                                         yearsBack = 5; // 🔹 Change this value (3, 5, 10...) as needed
                                    }

                                   
                                    DateTime cutoff = DateTime.Now.AddYears(-yearsBack);
                                    DateTime entry = Convert.ToDateTime(obj.idoBase.start_date).Date;
                                    if (obj.idoBase.end_date != null)
                                    {
                                        exit = Convert.ToDateTime(obj.idoBase.end_date).Date;
                                    }
                                    else
                                    {
                                        exit = DateTime.Now.Date;
                                    }
                                    if (exit >= cutoff)
                                    {
                                        if (entry < cutoff) entry = cutoff; // Trim entry if older than cutoff
                                        if (exit > DateTime.Now) exit = DateTime.Now;     // Trim exit if in future

                                        // Add to list
                                        permitActivePeriods.Add((entry, exit));
                                    }
                                }

                                
                            }

                        }
                        busImmigrationSearchApplicantPermitDetails permitstartdate = ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPermitDetails.OrderBy(x => x.idoBase.start_date).FirstOrDefault();
                        ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.Permit_from_date = permitstartdate.idoBase.start_date;
                        busImmigrationSearchApplicantPermitDetails permitenddate = ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPermitDetails.OrderBy(x => x.idoBase.start_date).LastOrDefault();
                        ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.Permit_to_date = DateTime.Now;



                            
                    }


                    int totalDays = 0;

                    // Calculate overlap between Travel and Permit periods
                    foreach (var permit in permitActivePeriods)
                    {
                        foreach (var travel in travelHistory)
                        {
                            DateTime overlapStart = permit.Start > travel.Start ? permit.Start : travel.Start;
                            DateTime overlapEnd = permit.End < travel.End ? permit.End : travel.End;
                            if (overlapEnd >= overlapStart)
                            {
                                totalDays += (overlapEnd - overlapStart).Days + 1; // inclusive
                            }
                        }
                    }

                    // Console.WriteLine($"\nTotal Days in Country (Permit + Travel Valid): {totalDays}");

                    // Convert total days into Years, Months, Weeks, Days
                    int years = totalDays / 365;
                    int remainingDays = totalDays % 365;

                    int months = remainingDays / 30;
                    remainingDays %= 30;

                    int weeks = remainingDays / 7;
                    int daysLeft = remainingDays % 7;

                    //Console.WriteLine($"Stay Duration: {years} years, {months} months, {weeks} weeks, {daysLeft} days");
                    ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.total_no_of_days_stayed_in_fiji = totalDays;
                    ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.total_no_of_years = years;
                    ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.total_no_of_months = months;
                    ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.total_no_of_weeks = weeks;
                    ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.total_no_of_days = daysLeft;
                    ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.calculated_date = DateTime.Now;

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void UpdatedetailsfromIBMSForTravelHistory()
        {
            entTravelhistory lentTravelhistory = new entTravelhistory();
            busImmigrationSearchApplicantTravelHistoryDetails lbusImmigrationSearchApplicantTravelHistoryDetails = new busImmigrationSearchApplicantTravelHistoryDetails();
            try
            {
                ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantTravelHistoryDetails = dlBase.Select<busImmigrationSearchApplicantTravelHistoryDetails>(new string[] { "IMMIGRATION_SEARCH_APPLICATION_ID" },
                 new string[] { "=" }, new object[] { ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id }).ToList();

                if (ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantTravelHistoryDetails == null || ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantTravelHistoryDetails.Count == 0)
                {
                    entTravelhistoryInput lentTravelhistoryInput = new entTravelhistoryInput();
                   // lentTravelhistoryInput.Passportno = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.passport_number;
                    lentTravelhistoryInput.Nationality = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.country_of_citizenship_value; 
                    lentTravelhistoryInput.Firstname = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.given_names; 
                    lentTravelhistoryInput.Lastname = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.surname; 
                    lentTravelhistoryInput.Dateofbirth = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.date_of_birth.Value.ToString(ConfigurationManager.AppSettings["IBMS_DATE_FORMAT"]);
                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.gender_value == "MALE")
                    {
                        lentTravelhistoryInput.Gender = "M";
                    }
                    else
                    {
                        lentTravelhistoryInput.Gender = "F";
                    }
                    IBMSServiceUtility.IBMSServiceUtility liBMSServiceUtility = new IBMSServiceUtility.IBMSServiceUtility();
                    lentTravelhistory = liBMSServiceUtility.GetTravelHistory(lentTravelhistoryInput);
                    if (lentTravelhistory.TravelHistory != null && lentTravelhistory.TravelHistory.Count > 0)
                    {
                        foreach (var obj in lentTravelhistory.TravelHistory)
                        {
                            lbusImmigrationSearchApplicantTravelHistoryDetails = new busImmigrationSearchApplicantTravelHistoryDetails();
                            lbusImmigrationSearchApplicantTravelHistoryDetails.idoBase.immigration_search_application_id = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id;
                            lbusImmigrationSearchApplicantTravelHistoryDetails.idoBase.passport_no = obj.PassportNo;
                            if (!string.IsNullOrWhiteSpace(obj.EntryDate))
                            {
                                lbusImmigrationSearchApplicantTravelHistoryDetails.idoBase.entry_date = Convert.ToDateTime(obj.EntryDate);
                            }

                            if(!string.IsNullOrWhiteSpace(obj.ExitDate))
                            {
                                lbusImmigrationSearchApplicantTravelHistoryDetails.idoBase.exit_date = Convert.ToDateTime(obj.ExitDate);
                            } 
                            lbusImmigrationSearchApplicantTravelHistoryDetails.idoBase.nationality_value = obj.Nationality;


                            blImmigrationSearchApplicantTravelHistoryDetails lblImmigrationSearchApplicantTravelHistoryDetails = new blImmigrationSearchApplicantTravelHistoryDetails(lbusImmigrationSearchApplicantTravelHistoryDetails);
                            lblImmigrationSearchApplicantTravelHistoryDetails.SaveImmigrationSearchApplicantTravelHistoryDetails();

                            ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantTravelHistoryDetails.Add(lbusImmigrationSearchApplicantTravelHistoryDetails);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception("Border Management service is down.Please Contact Adminstrator");
            }
        }

        private void UpdatedetailsfromIBMSForPermitHistory()
        {
            entPermitInfo lentPermitInfo =new entPermitInfo();
            entPermitInfo lentPermitInfo1 = new entPermitInfo();
            busImmigrationSearchApplicantPermitDetails lbusImmigrationSearchApplicantPermitDetails = new busImmigrationSearchApplicantPermitDetails();
            entPermitInfo llentPermitInfo = new entPermitInfo();
            entPermitInfo llentPermitInfo1 = new entPermitInfo();
            IBMSServiceUtility.IBMSServiceUtility liBMSServiceUtility = new IBMSServiceUtility.IBMSServiceUtility();
            try
            {
                ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPermitDetails = dlBase.Select<busImmigrationSearchApplicantPermitDetails>(new string[] { "IMMIGRATION_SEARCH_APPLICATION_ID" },
                 new string[] { "=" }, new object[] { ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id }).ToList();
                if (ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPermitDetails == null || ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPermitDetails.Count == 0)
                {
                    if(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.is_other_previous_passport_details_included == "Y")
                    {
                        entPermitInfoInput lentPermitInfoInput1 = new entPermitInfoInput();
                        lentPermitInfoInput1.PassportNo = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationApplicantOtherPreviousPassport.idoBase.passport_number;
                        lentPermitInfoInput1.Nationality = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.country_of_citizenship_value;
                        lentPermitInfoInput1.FirstName = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.given_names;
                        lentPermitInfoInput1.LastName = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.surname;
                        lentPermitInfoInput1.DateOfBirth = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.date_of_birth.Value.ToString(ConfigurationManager.AppSettings["IBMS_DATE_FORMAT"]);


                        lentPermitInfo1 = liBMSServiceUtility.GetPermitDetails(lentPermitInfoInput1);
                        if (lentPermitInfo1.PermitList != null && lentPermitInfo1.PermitList.Count > 0)
                        {
                            llentPermitInfo1.PermitList.AddRange(lentPermitInfo1.PermitList.OrderBy(x => x.Startdate));

                            foreach (var obj in llentPermitInfo1.PermitList)
                            {
                                lbusImmigrationSearchApplicantPermitDetails = new busImmigrationSearchApplicantPermitDetails();
                                lbusImmigrationSearchApplicantPermitDetails.idoBase.immigration_search_application_id = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id;
                                lbusImmigrationSearchApplicantPermitDetails.idoBase.permit_no = obj.Permitno;
                                lbusImmigrationSearchApplicantPermitDetails.idoBase.permit_type_value = obj.Permittype;
                                lbusImmigrationSearchApplicantPermitDetails.idoBase.permit_status_value = obj.Permitstatus;
                                lbusImmigrationSearchApplicantPermitDetails.idoBase.start_date = Convert.ToDateTime(obj.Startdate);
                                lbusImmigrationSearchApplicantPermitDetails.idoBase.end_date = Convert.ToDateTime(obj.Enddate);
                                blImmigrationSearchApplicantPermitDetails lblImmigrationSearchApplicantPermitDetails = new blImmigrationSearchApplicantPermitDetails(lbusImmigrationSearchApplicantPermitDetails);
                                lblImmigrationSearchApplicantPermitDetails.SaveImmigrationSearchApplicantPermitDetails();

                                ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPermitDetails.Add(lbusImmigrationSearchApplicantPermitDetails);
                            }
                        }
                    }



                    entPermitInfoInput lentPermitInfoInput = new entPermitInfoInput();
                    lentPermitInfoInput.PassportNo = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.passport_number;
                    lentPermitInfoInput.Nationality = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.country_of_citizenship_value;
                    lentPermitInfoInput.FirstName = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.given_names;
                    lentPermitInfoInput.LastName = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.surname;
                    lentPermitInfoInput.DateOfBirth = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.date_of_birth.Value.ToString(ConfigurationManager.AppSettings["IBMS_DATE_FORMAT"]);
                    lentPermitInfo = liBMSServiceUtility.GetPermitDetails(lentPermitInfoInput);
                    if (lentPermitInfo.PermitList != null && lentPermitInfo.PermitList.Count > 0)
                    {
                        llentPermitInfo.PermitList.AddRange(lentPermitInfo.PermitList.OrderBy(x => x.Startdate));

                        foreach (var obj in llentPermitInfo.PermitList)
                        {
                            lbusImmigrationSearchApplicantPermitDetails = new busImmigrationSearchApplicantPermitDetails();
                            lbusImmigrationSearchApplicantPermitDetails.idoBase.immigration_search_application_id = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id;
                            lbusImmigrationSearchApplicantPermitDetails.idoBase.permit_no = obj.Permitno;
                            lbusImmigrationSearchApplicantPermitDetails.idoBase.permit_type_value = obj.Permittype;
                            lbusImmigrationSearchApplicantPermitDetails.idoBase.permit_status_value = obj.Permitstatus;
                            lbusImmigrationSearchApplicantPermitDetails.idoBase.start_date = Convert.ToDateTime(obj.Startdate);
                            lbusImmigrationSearchApplicantPermitDetails.idoBase.end_date = Convert.ToDateTime(obj.Enddate);
                            blImmigrationSearchApplicantPermitDetails lblImmigrationSearchApplicantPermitDetails = new blImmigrationSearchApplicantPermitDetails(lbusImmigrationSearchApplicantPermitDetails);
                            lblImmigrationSearchApplicantPermitDetails.SaveImmigrationSearchApplicantPermitDetails();

                            ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPermitDetails.Add(lbusImmigrationSearchApplicantPermitDetails);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception("Border Management service is down.Please Contact Adminstrator");
            }
        }

        private void UpdatedetailsfromIBMSForPassportDetails()
        {
            entGetListOfPassportInfo lentGetListOfPassportInfo = new entGetListOfPassportInfo();
            busImmigrationSearchApplicantPassportDetails lbusImmigrationSearchApplicantPassportDetails = new busImmigrationSearchApplicantPassportDetails();
            List<busImmigrationSearchApplicantPassportDetails> lstbusImmigrationSearchApplicantPassportDetails = new List<busImmigrationSearchApplicantPassportDetails>();
            try
            {
                ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPassportDetails = dlBase.Select<busImmigrationSearchApplicantPassportDetails>(new string[] { "IMMIGRATION_SEARCH_APPLICATION_ID" },
                 new string[] { "=" }, new object[] { ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id }).ToList();

                if (ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPassportDetails == null || ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPassportDetails.Count == 0)
                {

                    entGetListOfPassportInfoInput lentGetListOfPassportInfoInput = new entGetListOfPassportInfoInput();
                    lentGetListOfPassportInfoInput.Firstname = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.given_names; ;
                    lentGetListOfPassportInfoInput.Lastname = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.surname; ;
                    lentGetListOfPassportInfoInput.Dateofbirth = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.date_of_birth.Value.ToString(ConfigurationManager.AppSettings["IBMS_DATE_FORMAT"]);
                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.gender_value == "MALE")
                    {
                        lentGetListOfPassportInfoInput.Gender = "M";
                    }
                    else
                    {
                        lentGetListOfPassportInfoInput.Gender = "F";
                    }
                    IBMSServiceUtility.IBMSServiceUtility liBMSServiceUtility = new IBMSServiceUtility.IBMSServiceUtility();
                    lentGetListOfPassportInfo = liBMSServiceUtility.GetPassportList(lentGetListOfPassportInfoInput);
                    if (lentGetListOfPassportInfo.PassportList != null && lentGetListOfPassportInfo.PassportList.Count > 0)
                    {
                        foreach (var obj in lentGetListOfPassportInfo.PassportList)
                        {
                            lbusImmigrationSearchApplicantPassportDetails = new busImmigrationSearchApplicantPassportDetails();
                            lbusImmigrationSearchApplicantPassportDetails.idoBase.immigration_search_application_id = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id;
                            lbusImmigrationSearchApplicantPassportDetails.idoBase.passport_no = obj.PassportNo;
                            lbusImmigrationSearchApplicantPassportDetails.idoBase.valid_from_date = Convert.ToDateTime(obj.ValidFrom);
                            lbusImmigrationSearchApplicantPassportDetails.idoBase.valid_to_date = Convert.ToDateTime(obj.ValidTo);
                            lbusImmigrationSearchApplicantPassportDetails.idoBase.nationality_value = obj.Nationality;
                            lbusImmigrationSearchApplicantPassportDetails.idoBase.date_of_issue = Convert.ToDateTime(obj.DateofIssue);
                            lbusImmigrationSearchApplicantPassportDetails.idoBase.place_of_issue = obj.PlaceofIssue;

                            blImmigrationSearchApplicantPassportDetails lblImmigrationSearchApplicantPassportDetails = new blImmigrationSearchApplicantPassportDetails(lbusImmigrationSearchApplicantPassportDetails);
                            lblImmigrationSearchApplicantPassportDetails.SaveImmigrationSearchApplicantPassportDetails();

                            ibusPermitApplication.ibusImmigrationSearchApplication.ilstbusImmigrationSearchApplicantPassportDetails.Add(lbusImmigrationSearchApplicantPassportDetails);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception("Border Management service is down.Please Contact Adminstrator");
            }
        }


        private void ValidateApplicationPrimaryApplicantPassportAndCitizenship()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value))
                {

                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.country_of_citizenship_value != ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5504);
                        luMessage.errorMsgType = messageType.Error;
                        ibusPermitApplication.errorMsgList.Add(luMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void SaveImmigrationSearchApplicationPrimaryApplicantPassportDetail()
        {
            try
            {
                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blImmigrationSearchApplicationPrimaryApplicantDetail lblImmigrationSearchApplicationPrimaryApplicantDetail = new blImmigrationSearchApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail);
                    lblImmigrationSearchApplicationPrimaryApplicantDetail.SaveImmigrationSearchApplicationPrimaryApplicantDetail();

                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.is_other_current_passport_details_included == "Y")
                        {
                            ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationApplicantOtherCurrentPassport.idoBase.immigration_search_application_primary_applicant_detail_id = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id;

                            ValidateCommomApplicationPrimaryApplicantOtherPassportsSave();
                            if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                            {
                                blImmigrationSearchApplicationApplicantOtherCurrentPassport lblImmigrationSearchApplicationApplicantOtherCurrentPassport = new blImmigrationSearchApplicationApplicantOtherCurrentPassport(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationApplicantOtherCurrentPassport);
                                lblImmigrationSearchApplicationApplicantOtherCurrentPassport.SaveImmigrationSearchPrimaryApplicantOtherCurrentPassport();
                            }
                        }
                    }


                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.is_other_previous_passport_details_included == "Y")
                        {
                            ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationApplicantOtherPreviousPassport.idoBase.immigration_search_application_primary_applicant_detail_id = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id;

                            if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                            {
                                blImmigrationSearchApplicationApplicantOtherPreviousPassport lblImmigrationSearchApplicationApplicantOtherPreviousPassport = new blImmigrationSearchApplicationApplicantOtherPreviousPassport(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationApplicantOtherPreviousPassport);
                                lblImmigrationSearchApplicationApplicantOtherPreviousPassport.SaveImmigrationSearchPrimaryApplicantOtherPreviousPassport();
                            }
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

        private void ValidateCommomApplicationPrimaryApplicantOtherPassportsSave()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null)
                    ibusPermitApplication.errorMsgList = new List<uMessage>();

                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationApplicantOtherCurrentPassport.idoBase.country_of_passport_value == ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value)
                {
                    uMessage errorMsg = ApplicationWrapper.GetuMessageByMessageNoForErrorMsgType(4001);
                    ibusPermitApplication.errorMsgList.Add(errorMsg);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveImmigrationSearchApplicantAddressDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id > 0 &&
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientResidentialAddress != null &&
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientPostalAddress != null)
                {
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientResidentialAddress);
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientPostalAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientPostalAddress);


                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientResidentialAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientPostalAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientPostalAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ientPostalAddress = new Master.Entity.entAddress();
                    }
                    
                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        blImmigrationSearchApplicationPrimaryApplicantDetail lblImmigrationSearchApplicationPrimaryApplicantDetail = new blImmigrationSearchApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail);
                        lblImmigrationSearchApplicationPrimaryApplicantDetail.SaveImmigrationSearchApplicationPrimaryApplicantDetail();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveImmigrationSearchApplicationAssistingPersonDetail()
        {
            try
            {
                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.errorMsgList == null || ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.errorMsgList.Count == 0)
                {

                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.idoBase.immigration_search_application_primary_applicant_detail_id = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id;


                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ientbussinessAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ientbussinessAddress);


                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ientbussinessAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.idoBase.bussiness_address_id = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ientbussinessAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ientbussinessAddress = new Master.Entity.entAddress();
                    }

                    blImmigrationSearchApplicationAssistingPersonDetailAssistingPersonDetail lblImmigrationSearchApplicationAssistingPersonDetailAssistingPersonDetail = new blImmigrationSearchApplicationAssistingPersonDetailAssistingPersonDetail(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail);
                    lblImmigrationSearchApplicationAssistingPersonDetailAssistingPersonDetail.SaveImmigrationSearchApplicationAssistingPersonDetail();


                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ilstbusImmigrationSearchApplicationDocuments != null && ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ilstbusImmigrationSearchApplicationDocuments.Count > 0)
                    {
                        foreach (var document in ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.ilstbusImmigrationSearchApplicationDocuments)
                        {
                            if (!string.IsNullOrWhiteSpace(document.idoBase.document_type_value))
                            {
                                document.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                                document.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_assist_value;
                                document.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                                document.idoBase.document_for_source_id = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.idoBase.immigration_search_application_assisting_person_detail_id;

                                blImmigrationSearchApplicationDocuments lblImmigrationSearchApplicationDocuments = new blImmigrationSearchApplicationDocuments(document);
                                lblImmigrationSearchApplicationDocuments.SaveImmigrationSearchApplicationDocuments();
                            }
                        }

                    }

                    if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        blImmigrationSearchApplicationPrimaryApplicantDetail lblImmigrationSearchApplicationPrimaryApplicantDetail = new blImmigrationSearchApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail);
                        lblImmigrationSearchApplicationPrimaryApplicantDetail.SaveImmigrationSearchApplicationPrimaryApplicantDetail();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveImmigrationSearchPrimaryApplicantAdditionalInfo()
        {
            try
            {
                blImmigrationSearchApplicationInformation lblImmigrationSearchApplicationInformation = new blImmigrationSearchApplicationInformation(ibusPermitApplication.ibusImmigrationSearchApplication);
                lblImmigrationSearchApplicationInformation.SaveImmigrationSearchApplication();

                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments != null && ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments.idoBase != null)
                {

                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;

                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id;
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments.idoBase.immigration_search_application_id = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id;

                    blImmigrationSearchApplicationDocuments lblImmigrationSearchApplicationDocuments = new blImmigrationSearchApplicationDocuments(ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationDocuments);
                    lblImmigrationSearchApplicationDocuments.SaveImmigrationSearchApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SubmitImmigrationSearchApplication()
        {

            if (ibusPermitApplication.userInfo == null)
                ibusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.application_payment_progress_status_value;
                    ibusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                    ibusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                    ibusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                    ibusPermitApplication.idoBase.submitted_date = DateTime.Now;
                    JWTUserData lJWTUserData = ApplicationWrapper.GetDesrializedJWTUserData();
                    ibusPermitApplication.idoBase.submitted_by_source_value = lJWTUserData.Login_Type;
                    ibusPermitApplication.idoBase.submitted_by_source_primary_key = lJWTUserData.user_serial_id;
                    ibusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.application_payment_progress_status_value;
                    Save();

                    LoadandSaveApplicationFees();
                    SendEmailForSucessfullSubmission();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SendEmailForSucessfullSubmission()
        {
            try
            {
                string PrimaryContactMail = "";
                string CC_EMAIL = string.Empty;
                string CC_EMAIL2 = string.Empty;

                busIndividualUser lbusIndividualUser = new busIndividualUser();
                CC_EMAIL = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.email_id;

                //CC_EMAIL2 = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase.email_id;

                AddDelimiter(ref CC_EMAIL, CC_EMAIL2);


                if (ibusPermitApplication.idoBase.applied_by_value == "INDIL")
                {
                    lbusIndividualUser = new busIndividualUser()
                    {
                        idoBase = new cdoIndividualUser()
                        {
                            individual_user_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blIndividualUser(lbusIndividualUser).Refresh();

                    PrimaryContactMail = lbusIndividualUser.idoBase.verified_email_id;
                }

                if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null && !string.IsNullOrWhiteSpace(PrimaryContactMail))
                {
                    List<string> paramerters = GetParametersForApplicationSumbissionEmail(ibusPermitApplication, lbusIndividualUser);


                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(PrimaryContactMail, paramerters, EmailTemplatesConstants.ImmigrationSearchSubmittedMail, ibusPermitApplication.userInfo, null, CC_EMAIL);
                    InsertPermitApplicationEmailHistory(lcdoCommunicationTracking, ibusPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            void AddDelimiter(ref string str1, string str2)
            {
                if (!string.IsNullOrWhiteSpace(str2))
                {
                    str1 += (!string.IsNullOrWhiteSpace(str1) ? "," : "") + str2;
                }
            }
        }

        private void InsertPermitApplicationEmailHistory(cdoCommunicationTracking abusWorkflowElementStepEmailHistory, busPermitApplication aibusPermitApplication)
        {
            try
            {
                if (abusWorkflowElementStepEmailHistory != null)
                {
                    if (abusWorkflowElementStepEmailHistory != null)
                    {
                        busPermitApplicationEmailHistory lbusPermitApplicationEmailHistory = new busPermitApplicationEmailHistory();
                        lbusPermitApplicationEmailHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                        lbusPermitApplicationEmailHistory.idoBase.permit_application_id = aibusPermitApplication.idoBase.permit_application_id;
                        lbusPermitApplicationEmailHistory.idoBase.email_tracking_id = abusWorkflowElementStepEmailHistory.communication_tracking_id;
                        lbusPermitApplicationEmailHistory.idoBase.sent_by = DBInfo.iDBInfo.iUserInfo.userLoginID;
                        lbusPermitApplicationEmailHistory.idoBase.sent_date = DateTime.Now;
                        lbusPermitApplicationEmailHistory.idoBase.status_value = abusWorkflowElementStepEmailHistory.sent_status_value;
                        blPermitApplicationEmailHistory lblPermitApplicationEmailHistory = new blPermitApplicationEmailHistory(lbusPermitApplicationEmailHistory);
                        lblPermitApplicationEmailHistory.SavePermitApplicationEmailHistory();

                        if (aibusPermitApplication.ilstbusPermitApplicationEmailHistory == null)
                            aibusPermitApplication.ilstbusPermitApplicationEmailHistory = new List<busPermitApplicationEmailHistory>();

                        aibusPermitApplication.ilstbusPermitApplicationEmailHistory.Add(lbusPermitApplicationEmailHistory);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForApplicationSumbissionEmail(busPermitApplication aibusPermitApplication, busIndividualUser abusIndividualUser)
        {
            List<string> lststring = new List<string>();
            try
            {

                string individual_User_Name = "";
                if (abusIndividualUser != null)
                {

                    individual_User_Name = string.Concat(abusIndividualUser.idoBase.first_name, ' ', abusIndividualUser.idoBase.last_name);
                }

                string permitType = "";
                if (!string.IsNullOrWhiteSpace(aibusPermitApplication.idoBase.permit_type_description))
                {
                    permitType = aibusPermitApplication.idoBase.permit_type_description;
                }
                else
                {
                    blPermitApplication lblPermitApplication = new blPermitApplication(aibusPermitApplication);
                    lblPermitApplication.iDLBase.UpdateConfigValueDescription();
                    permitType = aibusPermitApplication.idoBase.permit_type_description;
                }


                lststring.Add(permitType);
                string fullname = aibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.given_names + ' ' + aibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.surname;
                lststring.Add(fullname);
                lststring.Add(ibusPermitApplication.idoBase.permit_application_no);
                lststring.Add(individual_User_Name);
                lststring.Add(ibusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                lststring.Add(fullname);
                lststring.Add(aibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.passport_number);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return lststring;
        }

        private void LoadandSaveApplicationFees()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    string Is_qualified = "N";
                    //CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);
                    string permit_type = string.Empty;

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllFeesBasedOnReferenceTypefromMaster",
                        new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID" },
                      new object[] { ibusPermitApplication.idoBase.permit_category_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id,});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busImmigrationSearchFees lbusImmigrationSearchFees = new busImmigrationSearchFees();

                                lbusImmigrationSearchFees.idoBase.immigration_search_application_id = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusImmigrationSearchFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusImmigrationSearchFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusImmigrationSearchFees.idoBase.fee_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusImmigrationSearchFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusImmigrationSearchFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusImmigrationSearchFees.idoBase.total_fee = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }

                                blImmigrationSearchFees lblImmigrationSearchFees = new blImmigrationSearchFees(lbusImmigrationSearchFees);
                                lblImmigrationSearchFees.SaveImmigrationSearchFees();

                                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchFees == null)
                                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchFees = new List<busImmigrationSearchFees>();

                                ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchFees.Add(lbusImmigrationSearchFees);
                            }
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

        public entDDLData LoadImmigrationSearchDiclaimerDocumentList()
        {
            entDDLData lentDDLData = new entDDLData();
            string PermitType = string.Empty;
            try
            {
                if (ibusPermitApplication.idoBase.permit_type_value == "OTHER")
                {
                    if(ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value == "CALRE")
                    {
                        PermitType=ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_other_type_value;
                    }
                    else
                    {
                        PermitType = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value;
                    }
                }
                else
                {
                    PermitType = ibusPermitApplication.idoBase.permit_type_value;
                }


                string Is_qualified = "N";
                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDisclaimerDocumentsBasedOnReferenceTypefromMaster_for_Exemption", new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                 new object[] { PermitType, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "" });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    entDDL lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("primaryApplicant", ldtset.Tables[0]);
                    lentDDLData.Data.Add(lentDDL);
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentDDLData;
        }

     
        public entImmigrationSearchApplicationDocumentslist LoadDocumentBasedonReferenceType(long immigration_search_application_id)
        {
            entImmigrationSearchApplicationDocumentslist lentImmigrationSearchApplicationDocumentslist = new entImmigrationSearchApplicationDocumentslist();
            lentImmigrationSearchApplicationDocumentslist.PlstentImmigrationSearchApplicationDocuments.Clear();
            try
            {
                List<busImmigrationSearchApplicationDocuments> lstbusImmigrationSearchApplicationDocuments = new List<busImmigrationSearchApplicationDocuments>();

                if (immigration_search_application_id > 0)
                {
                    lstbusImmigrationSearchApplicationDocuments = LoadbusDocumentBasedonReferenceType(immigration_search_application_id);
                    if (lstbusImmigrationSearchApplicationDocuments != null && lstbusImmigrationSearchApplicationDocuments.Count > 0)
                    {
                        entDDL lentDDL = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);
                        foreach (var obj in lstbusImmigrationSearchApplicationDocuments)
                        {
                            obj.ientDDLClass = lentDDL.Value.Where(x => x.Constant == obj.idoBase.document_type_value).FirstOrDefault();
                            lentImmigrationSearchApplicationDocumentslist.PlstentImmigrationSearchApplicationDocuments.Add(obj.GetProto());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentImmigrationSearchApplicationDocumentslist;
        }

        private List<busImmigrationSearchApplicationDocuments> LoadbusDocumentBasedonReferenceType(long immigration_search_application_id)
        {
            List<busImmigrationSearchApplicationDocuments> lstbusImmigrationSearchApplicationDocuments = new List<busImmigrationSearchApplicationDocuments>();
            try
            {
                long sourceid = 0;
                string sourcetype = string.Empty;
                if (immigration_search_application_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        sourceid = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_assist_value)
                    {
                        sourceid = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAssistingPersonDetail.idoBase.immigration_search_application_assisting_person_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_Authorized_Person)
                    {
                        sourceid = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.ibusImmigrationSearchApplicationAuthorizedRecipientsInformation.idoBase.immigration_search_application_authorized_recipients_information_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    lstbusImmigrationSearchApplicationDocuments = LoadImmigrationSearchApplicationDocument(immigration_search_application_id, sourceid, sourcetype);

                }
                LoadDocumentfromMasterConfig(lstbusImmigrationSearchApplicationDocuments);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusImmigrationSearchApplicationDocuments;
        }

        private List<busImmigrationSearchApplicationDocuments> LoadImmigrationSearchApplicationDocument(long immigration_search_application_id, long sourceid, string sourcetype)
        {
            List<busImmigrationSearchApplicationDocuments> lstbusImmigrationSearchApplicationDocuments = new List<busImmigrationSearchApplicationDocuments>();
            try
            {

                DataSet ldtset = dlBase.SelectSP("APP_SP_ImmigrationSearch_LoadDocumentsAndChild_New", new string[] { "@IMMIGRATION_SEARCH_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { immigration_search_application_id, sourceid, sourcetype });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusImmigrationSearchApplicationDocuments = blBase.GetList<busImmigrationSearchApplicationDocuments>(ldtset.Tables[0]).ToList();


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busImmigrationSearchApplicationDocumentDetail> lstbusImmigrationSearchApplicationDocumentDetail = blBase.GetList<busImmigrationSearchApplicationDocumentDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusImmigrationSearchApplicationDocuments != null && lstbusImmigrationSearchApplicationDocuments.Count > 0)
                        {
                            if (lstbusImmigrationSearchApplicationDocumentDetail != null && lstbusImmigrationSearchApplicationDocumentDetail.Count > 0)
                            {
                                foreach (busImmigrationSearchApplicationDocuments lbusImmigrationSearchApplicationDocuments in lstbusImmigrationSearchApplicationDocuments)
                                {
                                    List<busImmigrationSearchApplicationDocumentDetail> llsbusImmigrationSearchApplicationDocumentDetail = lstbusImmigrationSearchApplicationDocumentDetail.Where(documnetid => documnetid.idoBase.immigration_search_application_documents_id == lbusImmigrationSearchApplicationDocuments.idoBase.immigration_search_application_documents_id).ToList();


                                    if (llsbusImmigrationSearchApplicationDocumentDetail != null && llsbusImmigrationSearchApplicationDocumentDetail.Count > 0)
                                    {
                                        lbusImmigrationSearchApplicationDocuments.ilstbusImmigrationSearchApplicationDocumentDetail = llsbusImmigrationSearchApplicationDocumentDetail;


                                        foreach (busImmigrationSearchApplicationDocumentDetail lbusImmigrationSearchApplicationDocumentDetail in lbusImmigrationSearchApplicationDocuments.ilstbusImmigrationSearchApplicationDocumentDetail)
                                        {
                                            lbusImmigrationSearchApplicationDocumentDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusImmigrationSearchApplicationDocumentDetail.idoBase.document_file_id);
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusImmigrationSearchApplicationDocuments;
        }

        private void LoadDocumentfromMasterConfig(List<busImmigrationSearchApplicationDocuments> lstbusImmigrationSearchApplicationDocuments)
        {
            try
            {
                string Is_qualified = "N";
                string reference_type = string.Empty;
                string PermitType = string.Empty;

                if (ibusPermitApplication.idoBase.permit_type_value == "OTHER")
                {
                    if (ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value == "CALRE")
                    {
                        PermitType = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_other_type_value;
                    }
                    else
                    {
                        PermitType = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_type_value;
                    }
                }
                else
                {
                    PermitType = ibusPermitApplication.idoBase.permit_type_value;
                }

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@STR_DOB" },
                 new object[] { ibusPermitApplication.idoBase.Reference_Type, PermitType, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "", ibusPermitApplication.idoBase.ReferenceDOB });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {

                    if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                        {
                            string DocumentTypeValue = string.Empty;
                            string Mandatory = string.Empty;
                            if (lDataRow["DOCUMENT_TYPE_VALUE"] != DBNull.Value)
                            {
                                DocumentTypeValue = lDataRow["DOCUMENT_TYPE_VALUE"].ToString();
                            }
                            if (lDataRow["DOCUMENT_TYPE_VALUE"] != DBNull.Value)
                            {
                                DocumentTypeValue = lDataRow["DOCUMENT_TYPE_VALUE"].ToString();
                            }
                            if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                            {
                                Mandatory = lDataRow["IS_MANDATORY"].ToString();
                            }
                            if (!CheckTheDocumentAlreadyExists(lstbusImmigrationSearchApplicationDocuments, DocumentTypeValue, Mandatory))
                            {
                                busImmigrationSearchApplicationDocuments lbusImmigrationSearchApplicationDocuments = new busImmigrationSearchApplicationDocuments();
                                lbusImmigrationSearchApplicationDocuments.idoBase.immigration_search_application_id = ibusPermitApplication.ibusImmigrationSearchApplication.idoBase.immigration_search_application_id;
                                lbusImmigrationSearchApplicationDocuments.idoBase.document_for_value = ibusPermitApplication.idoBase.Reference_Type;

                                if (!string.IsNullOrEmpty(DocumentTypeValue))
                                {
                                    lbusImmigrationSearchApplicationDocuments.idoBase.document_type_value = DocumentTypeValue;
                                }
                                if (lDataRow["DOCUMENT_TYPE"] != DBNull.Value)
                                {
                                    lbusImmigrationSearchApplicationDocuments.idoBase.document_type_description = lDataRow["DOCUMENT_TYPE"].ToString();

                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusImmigrationSearchApplicationDocuments.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }

                                lstbusImmigrationSearchApplicationDocuments.Add(lbusImmigrationSearchApplicationDocuments);
                            }

                        }
                    }
                }
            }

            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private bool CheckTheDocumentAlreadyExists(List<busImmigrationSearchApplicationDocuments> lstbusImmigrationSearchApplicationDocuments, string? documentTypeValue, string? mandatory)
        {
            bool Result = false;
            if (lstbusImmigrationSearchApplicationDocuments != null && lstbusImmigrationSearchApplicationDocuments.Count > 0)
            {
                busImmigrationSearchApplicationDocuments lbusImmigrationSearchApplicationDocuments = lstbusImmigrationSearchApplicationDocuments.Where(x => x.
                idoBase.document_type_value == documentTypeValue).FirstOrDefault();

                if (lbusImmigrationSearchApplicationDocuments != null)
                {
                    lbusImmigrationSearchApplicationDocuments.idoBase.is_mandatory = mandatory;
                    Result = true;
                }

            }
            return Result;
        }

        public busPermitApplication LoadPermitApplicationByPIUpliftApplicationId(long studyPermitApplicationId)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                string query = "select per.* from APP_PERMIT_APPLICATION per with(nolock) join APP_IMMIGRATION_SEARCH_APPLICATION wrk with(nolock)on wrk.PERMIT_APPLICATION_ID=per.PERMIT_APPLICATION_ID where IMMIGRATION_SEARCH_APPLICATION_ID=@IMMIGRATION_SEARCH_APPLICATION_ID";

                lbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "@IMMIGRATION_SEARCH_APPLICATION_ID" }, new object[] { studyPermitApplicationId }).FirstOrDefault();
            }

            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusPermitApplication;
        }

        public entImmigrationSearchApplicationDeclarationlist LoadApplicationDeclarationBasedonReferenceType()
        {
            entImmigrationSearchApplicationDeclarationlist lstentImmigrationSearchApplicationDeclarationlist = new entImmigrationSearchApplicationDeclarationlist();
            List<busImmigrationSearchApplicationDeclaration> lstbusImmigrationSearchApplicationDeclaration = new List<busImmigrationSearchApplicationDeclaration>();
            try
            {

                if (ibusPermitApplication.ibusImmigrationSearchApplication != null &&
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail != null
                    && ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase != null &&
                    ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id > 0)
                {
                    lstbusImmigrationSearchApplicationDeclaration = dlBase.Select<busImmigrationSearchApplicationDeclaration>(
                                new string[] { "IMMIGRATION_SEARCH_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                new object[] { ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id, PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value }).ToList();

                }

                if (lstbusImmigrationSearchApplicationDeclaration == null || lstbusImmigrationSearchApplicationDeclaration.Count == 0)
                {
                    string Is_qualified = "N";
                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllApplicationDeclarationBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                       new object[] { PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value,ibusPermitApplication.idoBase.permit_category_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified,
                           ibusPermitApplication.idoBase.permit_type_value });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            List<busMasterApplicationDeclaration> lstbusMasterApplicationDeclaration = blBase.GetList<busMasterApplicationDeclaration>(ldtset.Tables[0]).ToList();


                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busImmigrationSearchApplicationDeclaration lbusImmigrationSearchApplicationDeclaration = new busImmigrationSearchApplicationDeclaration();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"] != DBNull.Value)
                                {
                                    lbusImmigrationSearchApplicationDeclaration.idoBase.permit_master_application_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusImmigrationSearchApplicationDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusImmigrationSearchApplicationDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusImmigrationSearchApplicationDeclaration.Add(lbusImmigrationSearchApplicationDeclaration);
                            }

                        }
                    }
                }

                if (lstbusImmigrationSearchApplicationDeclaration != null && lstbusImmigrationSearchApplicationDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusImmigrationSearchApplicationDeclaration)
                    {
                        lstentImmigrationSearchApplicationDeclarationlist.PlstentImmigrationSearchApplicationDeclaration.Add(obj.GetProto());
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstentImmigrationSearchApplicationDeclarationlist;
        }

        public void SaveApplicationDeclaration()
        {
            try
            {
                if (ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.lstbusImmigrationSearchApplicationDeclaration != null && ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.lstbusImmigrationSearchApplicationDeclaration.Count > 0)
                {
                    foreach (busImmigrationSearchApplicationDeclaration lbusImmigrationSearchApplicationDeclaration in ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.lstbusImmigrationSearchApplicationDeclaration)
                    {
                        lbusImmigrationSearchApplicationDeclaration.idoBase.immigration_search_application_primary_applicant_detail_id = ibusPermitApplication.ibusImmigrationSearchApplication.ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.immigration_search_application_primary_applicant_detail_id;
                        lbusImmigrationSearchApplicationDeclaration.idoBase.declaration_for_value = "PRIAP";

                        blImmigrationSearchApplicationDeclaration lblImmigrationSearchApplicationDeclaration = new blImmigrationSearchApplicationDeclaration(lbusImmigrationSearchApplicationDeclaration);
                        lblImmigrationSearchApplicationDeclaration.SaveApplicationDeclaration();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entImmigrationSearchApplicationDocumentslist LoadDocumentBasedonReferenceTypeAfterDelete(long immigrationSearchApplicationId, long sourceId, string sourceValue)
        {
            entImmigrationSearchApplicationDocumentslist lstentImmigrationSearchApplicationDocumentslist = new entImmigrationSearchApplicationDocumentslist();
            List<busImmigrationSearchApplicationDocuments> lstbusImmigrationSearchApplicationDocuments = new List<busImmigrationSearchApplicationDocuments>();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (immigrationSearchApplicationId > 0)
                {
                    lstbusImmigrationSearchApplicationDocuments = LoadImmigrationSearchApplicationDocument(immigrationSearchApplicationId, sourceId, sourceValue);
                }
                ibusPermitApplication.idoBase.Reference_Type = sourceValue;
                LoadDocumentfromMasterConfig(lstbusImmigrationSearchApplicationDocuments);

                if (lstbusImmigrationSearchApplicationDocuments != null && lstbusImmigrationSearchApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lstbusImmigrationSearchApplicationDocuments)
                    {
                        lstentImmigrationSearchApplicationDocumentslist.PlstentImmigrationSearchApplicationDocuments.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstentImmigrationSearchApplicationDocumentslist;
        }
        
    }
    
}
