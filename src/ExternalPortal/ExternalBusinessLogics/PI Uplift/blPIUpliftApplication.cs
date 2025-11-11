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
using DocumentFormat.OpenXml.Wordprocessing;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.Workflow.Runtime;
using IBMSIntegrationEntity;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPIUpliftApplication : blPermitApplication
    {
        public blPIUpliftApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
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

        public void CreateNewPIUpliftPermitApplication()
        {
            try
            {
                ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.pending_submission_status_value;
                ibusPermitApplication.idoBase.applied_date = DateTime.Now;

                ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ientbussinessAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientbussinessAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entDDLData LoadPIUpliftDiclaimerDocumentsList()
        {
            entDDLData lentDDLData = new entDDLData();
            string Type = string.Empty;
            try
            {
                if(ibusPermitApplication.ibusPiUpliftApplication.idoBase.current_location_value == "OUTFJ" && ibusPermitApplication.ibusPiUpliftApplication.idoBase.granted_pi_uplift_status_value == "RESPI")
                {
                    Type = ibusPermitApplication.ibusPiUpliftApplication.idoBase.outside_fiji_resident_purpose_value;
                }
                else
                {
                    Type = ibusPermitApplication.ibusPiUpliftApplication.idoBase.granted_pi_uplift_status_value;
                }


                    string Is_qualified = "N";
                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDisclaimerDocumentsBasedOnReferenceTypefromMaster_for_Exemption", new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                 new object[] { Type, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "" });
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

        public void OpenPIUpliftApplication()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    iDLBase.UpdateConfigValueDescription();


                    if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        DataSet ldtset = dlBase.SelectSP("APP_SP_Load_PI_Uplift_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
                            new object[] { ibusPermitApplication.idoBase.permit_application_id });
                        if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                        {
                            // Assigned Officer History
                            if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                            {
                                //ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory = blBase.GetList<busPermitApplicationAssignedOfficerHistory>(ldtset.Tables[1]).ToList();
                                //foreach (var officerHistory in ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory)
                                //{
                                //    officerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(officerHistory.idoBase.assigned_by);
                                //    officerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(officerHistory.idoBase.assigned_to);
                                //}
                            }

                            // Status History
                            if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                            {
                                //ibusPermitApplication.ilstbusPermitApplicationStatusHistory = blBase.GetList<busPermitApplicationStatusHistory>(ldtset.Tables[2]).ToList();
                                //if (ibusPermitApplication.ilstbusPermitApplicationStatusHistory != null && ibusPermitApplication.ilstbusPermitApplicationStatusHistory.Count > 0)
                                //{
                                //    foreach (var statusHistory in ibusPermitApplication.ilstbusPermitApplicationStatusHistory)
                                //    {
                                //        statusHistory.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(statusHistory.idoBase.changed_by);
                                //    }
                                //}
                            }

                            if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusPiUpliftApplication = blBase.GetList<busPiUpliftApplication>(ldtset.Tables[4]).FirstOrDefault();
                            }


                            List<busPiUpliftApplicationDocuments> lstApplicantionDOc = new List<busPiUpliftApplicationDocuments>();
                            List<busPiUpliftApplicationDocumentDetail> lstApplicationDocDetail = new List<busPiUpliftApplicationDocumentDetail>();

                            if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                            {
                                lstApplicantionDOc = blBase.GetList<busPiUpliftApplicationDocuments>(ldtset.Tables[5]).ToList();

                            }

                            if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                            {
                                lstApplicationDocDetail = blBase.GetList<busPiUpliftApplicationDocumentDetail>(ldtset.Tables[6]).ToList();
                            }


                            // Primary Applicant details
                            if (ldtset.Tables[8] != null && ldtset.Tables[8].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail = blBase.GetList<busPiUpliftApplicationPrimaryApplicantDetail>(ldtset.Tables[8]).FirstOrDefault();

                                if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.modified_by != null)
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.modified_by);
                                }

                                if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientResidentialAddress = OpenAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientResidentialAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientPostalAddress = OpenAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientPostalAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = OpenAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = OpenAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail != null)
                                {
                                    //Document
                                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_primary_applicant_detail_id > 0)
                                    {
                                        if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                        {
                                            ibusPermitApplication.ibusPiUpliftApplication.ilstbusPiUpliftApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value).ToList();

                                            if (ibusPermitApplication.ibusPiUpliftApplication.ilstbusPiUpliftApplicationDocuments != null && ibusPermitApplication.ibusPiUpliftApplication.ilstbusPiUpliftApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                            {
                                                foreach (var documents in ibusPermitApplication.ibusPiUpliftApplication.ilstbusPiUpliftApplicationDocuments)
                                                {
                                                    documents.lstbusPiUpliftApplicationDocumentDetail = lstApplicationDocDetail
                                                        .Where(x => x.idoBase.pi_uplift_application_documents_id == documents.idoBase.pi_uplift_application_documents_id).ToList();

                                                    foreach (var docDetail in documents.lstbusPiUpliftApplicationDocumentDetail)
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
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationPrimaryApplicantOtherCurrentPassport = blBase.GetList<busPiUpliftApplicationPrimaryApplicantOtherCurrentPassport>(ldtset.Tables[9]).FirstOrDefault();
                                }

                                if (ldtset.Tables[10] != null && ldtset.Tables[10].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationPrimaryApplicantOtherPreviousPassport = blBase.GetList<busPiUpliftApplicationPrimaryApplicantOtherPreviousPassport>(ldtset.Tables[10]).FirstOrDefault();
                                }

                                if (ldtset.Tables[11] != null && ldtset.Tables[11].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit = blBase.GetList<busPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit>(ldtset.Tables[11]).FirstOrDefault();
                                }

                                if (ldtset.Tables[12] != null && ldtset.Tables[12].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lstbusPiUpliftApplicationDeclarations = blBase.GetList<busPiUpliftApplicationDeclaration>(ldtset.Tables[12]).ToList();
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
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail = blBase.GetList<busPiUpliftApplicationAssistingPersonDetail>(ldtset.Tables[15]).FirstOrDefault();

                                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.idoBase.bussiness_address_id > 0)
                                    {
                                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ientbussinessAddress = OpenAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.idoBase.bussiness_address_id);
                                    }
                                }

                                if (ldtset.Tables[16] != null && ldtset.Tables[16].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation = blBase.GetList<busPiUpliftApplicationAuthorizedRecipientsInformation>(ldtset.Tables[16]).FirstOrDefault();

                                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase.address_of_correspondence_id > 0)
                                    {
                                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientbussinessAddress = OpenAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase.address_of_correspondence_id);
                                    }
                                    else
                                    {
                                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientbussinessAddress = new entAddress();
                                    }

                                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase.business_or_residential_address_id > 0)
                                    {
                                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress = OpenAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase.business_or_residential_address_id);
                                    }
                                    else
                                    {
                                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress = new entAddress();
                                    }
                                }


                                busPiUpliftApplicationDocuments lstApplicationdoc = new busPiUpliftApplicationDocuments();

                                if (ldtset.Tables[17] != null && ldtset.Tables[17].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments = blBase.GetList<busPiUpliftApplicationDocuments>(ldtset.Tables[17]).LastOrDefault();
                                }


                                if (ldtset.Tables[18] != null && ldtset.Tables[18].Rows.Count > 0)
                                {
                                    List<busPiUpliftApplicationDocumentDetail> lstApplicationDocDetaill = new List<busPiUpliftApplicationDocumentDetail>();
                                    lstApplicationDocDetaill = blBase.GetList<busPiUpliftApplicationDocumentDetail>(ldtset.Tables[18]).ToList();

                                    if (ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments != null && lstApplicationDocDetaill != null)
                                    {

                                        ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail = lstApplicationDocDetaill
                                            .Where(x => x.idoBase.pi_uplift_application_documents_id == ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_documents_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail)
                                        {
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

                                List<busPiUpliftApplicationDocuments> lstApplicationAuthorDoc = new List<busPiUpliftApplicationDocuments>();

                                if (ldtset.Tables[23] != null && ldtset.Tables[23].Rows.Count > 0)
                                {
                                    lstApplicationAuthorDoc = blBase.GetList<busPiUpliftApplicationDocuments>(ldtset.Tables[23]).ToList();
                                }

                                if (ldtset.Tables[24] != null && ldtset.Tables[24].Rows.Count > 0)
                                {
                                    List<busPiUpliftApplicationDocumentDetail> lstApplicationAuthorDocDetaill = new List<busPiUpliftApplicationDocumentDetail>();
                                    lstApplicationAuthorDocDetaill = blBase.GetList<busPiUpliftApplicationDocumentDetail>(ldtset.Tables[24]).ToList();

                                    if (lstApplicationAuthorDocDetaill != null)
                                    {
                                        if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail != null)
                                        {


                                            ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ilstbusPiUpliftApplicationDocuments =
                                                lstApplicationAuthorDoc.Where(x => x.idoBase.document_for_source_id == ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.idoBase.pi_uplift_application_assisting_person_detail_id).ToList();

                                            foreach (var documents in ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ilstbusPiUpliftApplicationDocuments)
                                            {
                                                documents.lstbusPiUpliftApplicationDocumentDetail = lstApplicationAuthorDocDetaill
                                                    .Where(x => x.idoBase.pi_uplift_application_documents_id == documents.idoBase.pi_uplift_application_documents_id
                                                    && documents.idoBase.document_for_source_id == ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.idoBase.pi_uplift_application_assisting_person_detail_id).ToList();

                                                foreach (var docDetail in documents.lstbusPiUpliftApplicationDocumentDetail)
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
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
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

        public void SavePermitApplicationBasedOnStepNumber()
        {
            try
            {
                blPIUpliftApplication lblPIUpliftApplication = new blPIUpliftApplication(ibusPermitApplication);

                if (lblPIUpliftApplication != null)
                {
                    lblPIUpliftApplication.SavePermitApplication();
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
                                SavePIUpliftPrimaryApplicantDetail();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.PassportrDetail:
                            {
                                SavePrimaryApplicantpassportDetail();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.ApplicantAddressDetails:
                            {
                                SavePIUpliftPrimaryApplicantAddressDetails();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.parentsholdingfijiDetails:
                            {
                                SaveDetailsOfInvalidPermit();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.AuthorizedRecipientsInformation:
                            {
                                SavePIUpliftApplicationAuthorizedRecipientsInformation();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.AssistanceDetails:
                            {
                                SavePIUpliftApplicationAssistingPersonDetail();
                                break;
                            }

                        case PermitApplicationConstants.StudyPermitSteps.AdditionalDetails:
                            {
                                SavePIUpliftApplicationAdditionalInfo();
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

        public void SavePIUpliftApplicationAdditionalInfo()
        {
            try
            {
                blPIUpliftApplicationInformation lblPIUpliftApplicationInformation = new blPIUpliftApplicationInformation(ibusPermitApplication.ibusPiUpliftApplication);
                lblPIUpliftApplicationInformation.SavePIUpliftApplication();

                if (ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments != null && ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments.idoBase != null)
                {

                    ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                    ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;
                    ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                    ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;

                    ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                    ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_primary_applicant_detail_id;
                    ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_id = ibusPermitApplication.ibusPiUpliftApplication.idoBase.pi_uplift_application_id;

                    blPiUpliftApplicationDocuments lblPiUpliftApplicationDocuments = new blPiUpliftApplicationDocuments(ibusPermitApplication.ibusPiUpliftApplication.lbusPiUpliftApplicationDocuments);
                    lblPiUpliftApplicationDocuments.SavePIUpliftApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }



        public void SaveDetailsOfInvalidPermit()
        {
            try
            {
                if(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_primary_applicant_detail_id > 0)
                {
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit.idoBase.pi_uplift_application_primary_applicant_detail_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_primary_applicant_detail_id;

                    blPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit lblPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit = new blPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit);
                    lblPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit.SavePiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SavePIUpliftApplicationAuthorizedRecipientsInformation()
        {
            try
            {
                if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.errorMsgList == null || ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.errorMsgList.Count == 0)
                {
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientbussinessAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientbussinessAddress);
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress);

                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientbussinessAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase.address_of_correspondence_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientbussinessAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientbussinessAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase.business_or_residential_address_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress = new Master.Entity.entAddress();
                    }

                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase.pi_uplift_application_primary_applicant_detail_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_primary_applicant_detail_id;

                    blPiUpliftApplicationAuthorizedRecipientsInformation lblPiUpliftApplicationAuthorizedRecipientsInformation = new blPiUpliftApplicationAuthorizedRecipientsInformation(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation);
                    lblPiUpliftApplicationAuthorizedRecipientsInformation.SavePIUpliftApplicationAuthorizedRecipientsInformation();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        public void SavePIUpliftPrimaryApplicantDetail()
        {

            SavePIUpliftApplication();
            if (ibusPermitApplication.idoBase.permit_application_id > 0 && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
            {
                ibusPermitApplication.ibusPiUpliftApplication.idoBase.permit_application_id = ibusPermitApplication.idoBase.permit_application_id;
                SavePIUpliftInfoApplication();
                if (ibusPermitApplication.ibusPiUpliftApplication.idoBase.pi_uplift_application_id > 0 && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_id = ibusPermitApplication.ibusPiUpliftApplication.idoBase.pi_uplift_application_id;
                    SavePIupliftApplicationPrimaryApplicantDetail();
                }
            }
        }


        private void SavePrimaryApplicantpassportDetail()
        {
            try
            {
                ibusPermitApplication.errorMsgList = new List<uMessage>();
                ValidateDatawithIBMS();
                ValidatePassportnumberforpendingApplication();
                ValidatePIUpliftApplicationPrimaryApplicantPassportAndCitizenship();

                if (ibusPermitApplication.idoBase != null && ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        base.SavePIUpliftApplicationPrimaryApplicantPassportDetail();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        private void ValidateDatawithIBMS()
        {
            try
            {
                if (ApplicationWrapper.IsValidateToBeCheck(PermitApplicationConstants.PermitApplication.PermitApplicationConfigIDForDMS,
                                PermitApplicationConstants.PermitApplication.PermitApplicationConfigValueforDMS,
                                PermitApplicationConstants.PermitApplication.IsIBMSPermitValidationRequiredForpiuplift))
                {
                    GetActiveControversiallistDetails(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.passport_number,
                       ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value,
                       ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.given_names,
                       ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.surname,
                       ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.date_of_birth,
                       ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.gender_value);
                }
                if (ApplicationWrapper.IsValidateToBeCheck(PermitApplicationConstants.PermitApplication.PermitApplicationConfigIDForDMS,
                                PermitApplicationConstants.PermitApplication.PermitApplicationConfigValueforDMS,
                                PermitApplicationConstants.PermitApplication.IsIBMSPermitValidationRequiredForpiuplift))
                {
                    ChecktheApplicantisWithinCountry(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.passport_number,
                       ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value,
                       ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.given_names,
                       ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.surname,
                       ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.date_of_birth,
                       ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.gender_value);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception("Border Management service is down.Please Contact Adminstrator");
            }

        }

        public void GetActiveControversiallistDetails(string passportNo, string nationality,string firstname, string lastname ,DateTime? dateofbirth,string gender)
        {
            entGetActiveControversiallist lentGetActiveControversiallist = new entGetActiveControversiallist();
            try
            {
                entGetActiveControversiallistInput lentGetActiveControversiallistInput = new entGetActiveControversiallistInput();
                lentGetActiveControversiallistInput.Passportno = passportNo;
                lentGetActiveControversiallistInput.Nationality = nationality;
                lentGetActiveControversiallistInput.Firstname = firstname;
                lentGetActiveControversiallistInput.Lastname = lastname;
                lentGetActiveControversiallistInput.Dateofbirth =Convert.ToString(dateofbirth);
                if(gender == "MALE")
                {
                    lentGetActiveControversiallistInput.Gender = "M";
                }
                else
                {
                    lentGetActiveControversiallistInput.Gender = "F";
                }
                IBMSServiceUtility.IBMSServiceUtility liBMSServiceUtility = new IBMSServiceUtility.IBMSServiceUtility();
                lentGetActiveControversiallist = liBMSServiceUtility.GetControversialList(lentGetActiveControversiallistInput);
                if (lentGetActiveControversiallist.Cllist != null && lentGetActiveControversiallist.Cllist.Count > 0)
                {
                    entGetActiveControversial llentGetActiveControversial = lentGetActiveControversiallist.Cllist.LastOrDefault();

                    if(llentGetActiveControversial != null)
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.idoBase.controversial_list_start_date =Convert.ToDateTime(llentGetActiveControversial.FromDate);
                        if (!string.IsNullOrWhiteSpace(llentGetActiveControversial.ToDate))
                        {
                            ibusPermitApplication.ibusPiUpliftApplication.idoBase.controversial_list_end_date = Convert.ToDateTime(llentGetActiveControversial.ToDate);
                        }
                        else
                        {
                            ibusPermitApplication.ibusPiUpliftApplication.idoBase.controversial_list_end_date = ibusPermitApplication.ibusPiUpliftApplication.idoBase.controversial_list_start_date.Value.AddYears(1);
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


        public void ChecktheApplicantisWithinCountry(string passportNo, string nationality, string firstname, string lastname, DateTime? dateofbirth, string gender)
        {
            entLastTravelRecord lentLastTravelRecord = new entLastTravelRecord();
            try
            {
                entLastTravelRecordInput lentLastTravelRecordInput = new entLastTravelRecordInput();
                lentLastTravelRecordInput.Passportno = passportNo;
                lentLastTravelRecordInput.Nationality = nationality;
                lentLastTravelRecordInput.Firstname = firstname;
                lentLastTravelRecordInput.Lastname = lastname;
                lentLastTravelRecordInput.Dateofbirth = Convert.ToString(dateofbirth);
                if (gender == "MALE")
                {
                    lentLastTravelRecordInput.Gender = "M";
                }
                else
                {
                    lentLastTravelRecordInput.Gender = "F";
                }
                IBMSServiceUtility.IBMSServiceUtility liBMSServiceUtility = new IBMSServiceUtility.IBMSServiceUtility();
                lentLastTravelRecord = liBMSServiceUtility.CheckifPersonLeftCountry(lentLastTravelRecordInput);
                if (lentLastTravelRecord.Lasttravelrecord != null)
                {
                    if(ibusPermitApplication.ibusPiUpliftApplication.idoBase.current_location_value == "WTINF")
                    {
                        if (!string.IsNullOrWhiteSpace(lentLastTravelRecord.Lasttravelrecord.Exitdate))
                        {
                            uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3583), errorMsgType = messageType.Error };
                            ibusPermitApplication.errorMsgList.Add(umsg);
                        }
                    }
                    else if (ibusPermitApplication.ibusPiUpliftApplication.idoBase.current_location_value == "OUTFJ")
                    {
                        if (string.IsNullOrWhiteSpace(lentLastTravelRecord.Lasttravelrecord.Exitdate))
                        {
                            uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3583), errorMsgType = messageType.Error };
                            ibusPermitApplication.errorMsgList.Add(umsg);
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



        public void ValidatPIUpliftNationality(string passportNo, string nationality)
        {
            entTravelhistory lentTravelhistory = new entTravelhistory();
            try
            {
                entTravelhistoryInput lentTravelhistoryInput = new entTravelhistoryInput();
                lentTravelhistoryInput.Passportno = passportNo;
                lentTravelhistoryInput.Nationality = nationality;
                IBMSServiceUtility.IBMSServiceUtility liBMSServiceUtility = new IBMSServiceUtility.IBMSServiceUtility();
                lentTravelhistory = liBMSServiceUtility.GetTravelHistory(lentTravelhistoryInput);
                if (lentTravelhistory.TravelHistory != null && lentTravelhistory.TravelHistory.Count > 0)
                {
                    entTravelhistoryDetails lentTravelhistoryDetails = lentTravelhistory.TravelHistory.FirstOrDefault();

                    if (string.IsNullOrEmpty(lentTravelhistoryDetails.ExitDate))
                    {
                        uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2522), errorMsgType = messageType.Error };
                        ibusPermitApplication.errorMsgList.Add(umsg);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception("Border Management service is down.Please Contact Adminstrator");
            }
        }

        public void SavePIUpliftApplication()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null)
                {
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.permit_application_no))
                    {
                        ibusPermitApplication.idoBase.permit_application_no = GeneratePIUpliftApplicationRefNO(ibusPermitApplication.idoBase.permit_application_no);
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

        private void ValidatePIUpliftApplicationPrimaryApplicantPassportAndCitizenship()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value))
                {

                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.country_of_citizenship_value != ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value)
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


        private void SavePIUpliftInfoApplication()
        {
            try
            {
                if (ibusPermitApplication.ibusPiUpliftApplication != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blPIUpliftApplicationInformation lblPIUpliftApplicationInformation = new blPIUpliftApplicationInformation(ibusPermitApplication.ibusPiUpliftApplication);
                    lblPIUpliftApplicationInformation.SavePIUpliftApplication();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        static object _RefNoLocks = new object();
        private string GeneratePIUpliftApplicationRefNO(string permit_application_no)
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
                        if (ibusPermitApplication.ibusPiUpliftApplication != null && ibusPermitApplication.ibusPiUpliftApplication.idoBase != null)
                        {
                            int Permit_type_id = 0;
                            string permit_type_value = string.Empty;


                            DataSet dt = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_GeneratePIUpliftApplicationRefNo, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME"},
                                        new object[] { ibusPermitApplication.ibusPiUpliftApplication.idoBase.breached_permit_id, ibusPermitApplication.ibusPiUpliftApplication.idoBase.breached_permit_value, "ApplicationRefNo"});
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

        internal virtual void SavePIupliftApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blPiUpliftApplicationPrimaryApplicantDetail lblPiUpliftApplicationPrimaryApplicantDetail = new blPiUpliftApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail);
                    lblPiUpliftApplicationPrimaryApplicantDetail.SavePIUpliftApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal virtual void ValidatePassportnumberforpendingApplication()
        {
            if (ibusPermitApplication.errorMsgList == null)
                ibusPermitApplication.errorMsgList = new List<uMessage>();

            try
            {
                DataSet ldt = dlBase.SelectSP("APP_SP_VALIDATE_PI_UPLIFT_PENDING_APPLICATION_for_PASSPORTNUMBER",
                new string[] { "@PASSPORT_NUMBER", "@NATIONALITY_VALUE", "@PI_UPLIFT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                new object[] {ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.passport_number,
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.country_of_citizenship_value,
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_primary_applicant_detail_id});

                if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[0] != null)
                {
                    busPermitApplication lbusPermitApplication = GetList<busPermitApplication>(ldt.Tables[0]).FirstOrDefault();

                    if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null && lbusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5551), errorMsgType = messageType.Error };
                        ibusPermitApplication.errorMsgList.Add(umsg);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SavePIUpliftPrimaryApplicantAddressDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusPiUpliftApplication.idoBase.pi_uplift_application_id > 0 &&
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientResidentialAddress != null &&
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientPostalAddress != null &&
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress != null &&
                     ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedPostalAddress != null)
                {
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientResidentialAddress);
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientPostalAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientPostalAddress);
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedPostalAddress);
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress);


                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientResidentialAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientPostalAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientPostalAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientPostalAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedPostalAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedPostalAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new Master.Entity.entAddress();
                    }

                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        blPiUpliftApplicationPrimaryApplicantDetail lblPiUpliftApplicationPrimaryApplicantDetail = new blPiUpliftApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail);
                        lblPiUpliftApplicationPrimaryApplicantDetail.SavePIUpliftApplicationPrimaryApplicantDetail();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SavePIUpliftApplicationAssistingPersonDetail()
        {
            try
            {
                if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.errorMsgList == null || ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.errorMsgList.Count == 0)
                {

                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.idoBase.pi_uplift_application_primary_applicant_detail_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_primary_applicant_detail_id;


                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ientbussinessAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ientbussinessAddress);


                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ientbussinessAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.idoBase.bussiness_address_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ientbussinessAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ientbussinessAddress = new Master.Entity.entAddress();
                    }

                    blPiUpliftApplicationAssistingPersonDetail lblPiUpliftApplicationAssistingPersonDetail = new blPiUpliftApplicationAssistingPersonDetail(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail);
                    lblPiUpliftApplicationAssistingPersonDetail.SavePIUpliftApplicationAssistingPersonDetail();



                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ilstbusPiUpliftApplicationDocuments != null && ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ilstbusPiUpliftApplicationDocuments.Count > 0)
                    {
                        foreach (var document in ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.ilstbusPiUpliftApplicationDocuments)
                        {
                            if (!string.IsNullOrWhiteSpace(document.idoBase.document_type_value))
                            {
                                document.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                                document.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_assist_value;
                                document.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                                document.idoBase.document_for_source_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.idoBase.pi_uplift_application_assisting_person_detail_id;

                                blPiUpliftApplicationDocuments lblPiUpliftApplicationDocuments = new blPiUpliftApplicationDocuments(document);
                                lblPiUpliftApplicationDocuments.SavePIUpliftApplicationDocuments();
                            }
                        }

                    }

                    if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        blPiUpliftApplicationPrimaryApplicantDetail lblPiUpliftApplicationPrimaryApplicantDetail = new blPiUpliftApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail);
                        lblPiUpliftApplicationPrimaryApplicantDetail.SavePIUpliftApplicationPrimaryApplicantDetail();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SubmitPIUpliftApplication()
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
                CC_EMAIL = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.email_id;

                CC_EMAIL2 = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase.email_id;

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


                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(PrimaryContactMail, paramerters, EmailTemplatesConstants.PIUpliftSubmittedMail, ibusPermitApplication.userInfo, null, CC_EMAIL);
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
                string fullname = aibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.given_names + ' ' + aibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.surname;
                lststring.Add(fullname);
                lststring.Add(ibusPermitApplication.idoBase.permit_application_no);
                lststring.Add(individual_User_Name);
                lststring.Add(ibusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                lststring.Add(fullname);
                lststring.Add(aibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.passport_number);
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
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id,});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busPiUpliftApplicationFees lbusPiUpliftApplicationFees = new busPiUpliftApplicationFees();

                                lbusPiUpliftApplicationFees.idoBase.pi_uplift_application_id = ibusPermitApplication.ibusPiUpliftApplication.idoBase.pi_uplift_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusPiUpliftApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusPiUpliftApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusPiUpliftApplicationFees.idoBase.fee_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusPiUpliftApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusPiUpliftApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusPiUpliftApplicationFees.idoBase.total_fee = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }

                                blPiUpliftApplicationFees lblPiUpliftApplicationFees = new blPiUpliftApplicationFees(lbusPiUpliftApplicationFees);
                                lblPiUpliftApplicationFees.SavePIUpliftApplicationFees();

                                if (ibusPermitApplication.ibusPiUpliftApplication.ilstbusPiUpliftApplicationFees == null)
                                    ibusPermitApplication.ibusPiUpliftApplication.ilstbusPiUpliftApplicationFees = new List<busPiUpliftApplicationFees>();

                                ibusPermitApplication.ibusPiUpliftApplication.ilstbusPiUpliftApplicationFees.Add(lbusPiUpliftApplicationFees);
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

        public entStringData checktheApplicantIsFromRegionalCountry(entStringData request)
        {
            entStringData lentStringData = new entStringData();
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            try
            {
                lentConfigMetaDataList = AdminWrapper.GetConfigMetaDataByConfigIdConfigValue(IndividualUserConstants.IndividualRegistration.Natinality_Id, request.Data);
                if (lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    entConfigMetaData lentConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == "IsUpliftRegionalCountry").FirstOrDefault();

                    if (lentConfigMetaData != null)
                    {
                        if (lentConfigMetaData.MetaDataValue == "Y")
                        {
                            lentStringData.Data = lentConfigMetaData.MetaDataValue;
                        }
                        else
                        {
                            lentStringData.Data = lentConfigMetaData.MetaDataValue;
                        }
                    }

                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentStringData;
        }

        public entPiUpliftApplicationDeclarationList LoadApplicationDeclarationBasedonReferenceType()
        {
            entPiUpliftApplicationDeclarationList lstentPiUpliftApplicationDeclarationList = new entPiUpliftApplicationDeclarationList();
            List<busPiUpliftApplicationDeclaration> lstbusPiUpliftApplicationDeclaration = new List<busPiUpliftApplicationDeclaration>();
            try
            {

                if (ibusPermitApplication.ibusPiUpliftApplication != null &&
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail != null
                    && ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase != null &&
                    ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_primary_applicant_detail_id > 0)
                {
                    lstbusPiUpliftApplicationDeclaration = dlBase.Select<busPiUpliftApplicationDeclaration>(
                                new string[] { "PI_UPLIFT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                new object[] { ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_primary_applicant_detail_id, PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value }).ToList();

                }

                if (lstbusPiUpliftApplicationDeclaration == null || lstbusPiUpliftApplicationDeclaration.Count == 0)
                {
                    string Is_qualified = "N";
                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllApplicationDeclarationBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                       new object[] { PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value,ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified,
                           ibusPermitApplication.idoBase.permit_type_value });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            List<busMasterApplicationDeclaration> lstbusMasterApplicationDeclaration = blBase.GetList<busMasterApplicationDeclaration>(ldtset.Tables[0]).ToList();


                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busPiUpliftApplicationDeclaration lbusPiUpliftApplicationDeclaration = new busPiUpliftApplicationDeclaration();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"] != DBNull.Value)
                                {
                                    lbusPiUpliftApplicationDeclaration.idoBase.permit_master_application_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusPiUpliftApplicationDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusPiUpliftApplicationDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusPiUpliftApplicationDeclaration.Add(lbusPiUpliftApplicationDeclaration);
                            }

                        }
                    }
                }

                if (lstbusPiUpliftApplicationDeclaration != null && lstbusPiUpliftApplicationDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusPiUpliftApplicationDeclaration)
                    {
                        lstentPiUpliftApplicationDeclarationList.PlstentPiUpliftApplicationDeclaration.Add(obj.GetProto());
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstentPiUpliftApplicationDeclarationList;
        }

        public void SaveApplicationDeclaration()
        {
            try
            {
                if (ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lstbusPiUpliftApplicationDeclarations != null && ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lstbusPiUpliftApplicationDeclarations.Count > 0)
                {
                    foreach (busPiUpliftApplicationDeclaration lbusPiUpliftApplicationDeclaration in ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lstbusPiUpliftApplicationDeclarations)
                    {
                        lbusPiUpliftApplicationDeclaration.idoBase.pi_uplift_application_primary_applicant_detail_id = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_primary_applicant_detail_id;
                        lbusPiUpliftApplicationDeclaration.idoBase.declaration_for_value = "PRIAP";

                        blPiUpliftApplicationDeclaration lblPiUpliftApplicationDeclaration = new blPiUpliftApplicationDeclaration(lbusPiUpliftApplicationDeclaration);
                        lblPiUpliftApplicationDeclaration.SaveApplicationDeclaration();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entPiUpliftApplicationDocumentsList LoadDocumentBasedonReferenceType(long pi_uplift_application_id)
        {
            entPiUpliftApplicationDocumentsList lentPiUpliftApplicationDocumentsList = new entPiUpliftApplicationDocumentsList();
            lentPiUpliftApplicationDocumentsList.PlstentPiUpliftApplicationDocuments.Clear();
            try
            {
                List<busPiUpliftApplicationDocuments> lstbusPiUpliftApplicationDocuments = new List<busPiUpliftApplicationDocuments>();

                if (pi_uplift_application_id > 0)
                {
                    lstbusPiUpliftApplicationDocuments = LoadbusDocumentBasedonReferenceType(pi_uplift_application_id);
                    if (lstbusPiUpliftApplicationDocuments != null && lstbusPiUpliftApplicationDocuments.Count > 0)
                    {
                        entDDL lentDDL = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);
                        foreach (var obj in lstbusPiUpliftApplicationDocuments)
                        {
                            obj.ientDDLClass = lentDDL.Value.Where(x => x.Constant == obj.idoBase.document_type_value).FirstOrDefault();
                            lentPiUpliftApplicationDocumentsList.PlstentPiUpliftApplicationDocuments.Add(obj.GetProto());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentPiUpliftApplicationDocumentsList;
        }

        private List<busPiUpliftApplicationDocuments> LoadbusDocumentBasedonReferenceType(long pi_uplift_application_id)
        {
            List<busPiUpliftApplicationDocuments> lstbusPiUpliftApplicationDocuments = new List<busPiUpliftApplicationDocuments>();
            try
            {
                long sourceid = 0;
                string sourcetype = string.Empty;
                if (pi_uplift_application_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        sourceid = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.pi_uplift_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_assist_value)
                    {
                        sourceid = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAssistingPersonDetail.idoBase.pi_uplift_application_assisting_person_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_Authorized_Person)
                    {
                        sourceid = ibusPermitApplication.ibusPiUpliftApplication.ibusPiUpliftApplicationPrimaryApplicantDetail.lbusPiUpliftApplicationAuthorizedRecipientsInformation.idoBase.pi_uplift_application_authorized_recipients_information_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    lstbusPiUpliftApplicationDocuments = LoadPIUpliftApplicationDocument(pi_uplift_application_id, sourceid, sourcetype);

                }
                LoadDocumentfromMasterConfig(lstbusPiUpliftApplicationDocuments);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusPiUpliftApplicationDocuments;
        }

        private List<busPiUpliftApplicationDocuments> LoadPIUpliftApplicationDocument(long pi_uplift_application_id, long sourceid, string sourcetype)
        {
            List<busPiUpliftApplicationDocuments> lstbusPiUpliftApplicationDocuments = new List<busPiUpliftApplicationDocuments>();
            try
            {

                DataSet ldtset = dlBase.SelectSP("APP_SP_PIUplift_LoadDocumentsAndChild_New", new string[] { "@PI_UPLIFT_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { pi_uplift_application_id, sourceid, sourcetype });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusPiUpliftApplicationDocuments = blBase.GetList<busPiUpliftApplicationDocuments>(ldtset.Tables[0]).ToList();


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busPiUpliftApplicationDocumentDetail> lstbusPiUpliftApplicationDocumentDetail = blBase.GetList<busPiUpliftApplicationDocumentDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusPiUpliftApplicationDocuments != null && lstbusPiUpliftApplicationDocuments.Count > 0)
                        {
                            if (lstbusPiUpliftApplicationDocumentDetail != null && lstbusPiUpliftApplicationDocumentDetail.Count > 0)
                            {
                                foreach (busPiUpliftApplicationDocuments lbusPiUpliftApplicationDocuments in lstbusPiUpliftApplicationDocuments)
                                {
                                    List<busPiUpliftApplicationDocumentDetail> llsbusPiUpliftApplicationDocumentDetail = lstbusPiUpliftApplicationDocumentDetail.Where(documnetid => documnetid.idoBase.pi_uplift_application_documents_id == lbusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_documents_id).ToList();


                                    if (llsbusPiUpliftApplicationDocumentDetail != null && llsbusPiUpliftApplicationDocumentDetail.Count > 0)
                                    {
                                        lbusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail = llsbusPiUpliftApplicationDocumentDetail;


                                        foreach (busPiUpliftApplicationDocumentDetail lbusPiUpliftApplicationDocumentDetail in lbusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail)
                                        {
                                            lbusPiUpliftApplicationDocumentDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusPiUpliftApplicationDocumentDetail.idoBase.document_file_id);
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
            return lstbusPiUpliftApplicationDocuments;
        }

        private void LoadDocumentfromMasterConfig(List<busPiUpliftApplicationDocuments> lstbusPiUpliftApplicationDocuments)
        {
            try
            {
                string Is_qualified = "N";
                string reference_type = string.Empty;
                string Type = string.Empty;

                if (ibusPermitApplication.ibusPiUpliftApplication.idoBase.current_location_value == "OUTFJ" && ibusPermitApplication.ibusPiUpliftApplication.idoBase.granted_pi_uplift_status_value == "RESPI")
                {
                    Type = ibusPermitApplication.ibusPiUpliftApplication.idoBase.outside_fiji_resident_purpose_value;
                }
                else
                {
                    Type = ibusPermitApplication.ibusPiUpliftApplication.idoBase.granted_pi_uplift_status_value;
                }

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@STR_DOB" },
                 new object[] { ibusPermitApplication.idoBase.Reference_Type, Type, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "", ibusPermitApplication.idoBase.ReferenceDOB });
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
                            if (!CheckTheDocumentAlreadyExists(lstbusPiUpliftApplicationDocuments, DocumentTypeValue, Mandatory))
                            {
                                busPiUpliftApplicationDocuments lbusPiUpliftApplicationDocuments = new busPiUpliftApplicationDocuments();
                                lbusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_id = ibusPermitApplication.ibusPiUpliftApplication.idoBase.pi_uplift_application_id;
                                lbusPiUpliftApplicationDocuments.idoBase.document_for_value = ibusPermitApplication.idoBase.Reference_Type;

                                if (!string.IsNullOrEmpty(DocumentTypeValue))
                                {
                                    lbusPiUpliftApplicationDocuments.idoBase.document_type_value = DocumentTypeValue;
                                }
                                if (lDataRow["DOCUMENT_TYPE"] != DBNull.Value)
                                {
                                    lbusPiUpliftApplicationDocuments.idoBase.document_type_description = lDataRow["DOCUMENT_TYPE"].ToString();

                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusPiUpliftApplicationDocuments.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }

                                lstbusPiUpliftApplicationDocuments.Add(lbusPiUpliftApplicationDocuments);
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

        private bool CheckTheDocumentAlreadyExists(List<busPiUpliftApplicationDocuments> lstbusPiUpliftApplicationDocuments, string? documentTypeValue, string? mandatory)
        {
            bool Result = false;
            if (lstbusPiUpliftApplicationDocuments != null && lstbusPiUpliftApplicationDocuments.Count > 0)
            {
                busPiUpliftApplicationDocuments lbusPiUpliftApplicationDocuments = lstbusPiUpliftApplicationDocuments.Where(x => x.
                idoBase.document_type_value == documentTypeValue).FirstOrDefault();

                if (lbusPiUpliftApplicationDocuments != null)
                {
                    lbusPiUpliftApplicationDocuments.idoBase.is_mandatory = mandatory;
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
                string query = "select per.* from APP_PERMIT_APPLICATION per with(nolock) join APP_PI_UPLIFT_APPLICATION wrk with(nolock)on wrk.PERMIT_APPLICATION_ID=per.PERMIT_APPLICATION_ID where PI_UPLIFT_APPLICATION_ID=@PI_UPLIFT_APPLICATION_ID";

                lbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "@PI_UPLIFT_APPLICATION_ID" }, new object[] { studyPermitApplicationId }).FirstOrDefault();
            }

            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusPermitApplication;
        }

         public entPiUpliftApplicationDocumentsList LoadDocumentBasedonReferenceTypeAfterDelete(long studyPermitApplicationId, long sourceId, string sourceValue)
        {
            entPiUpliftApplicationDocumentsList lstentPiUpliftApplicationDocumentsList = new entPiUpliftApplicationDocumentsList();
            List<busPiUpliftApplicationDocuments> lstbusPiUpliftApplicationDocuments = new List<busPiUpliftApplicationDocuments>();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (studyPermitApplicationId > 0)
                {
                    lstbusPiUpliftApplicationDocuments = LoadPIUpliftApplicationDocument(studyPermitApplicationId, sourceId, sourceValue);
                }
                ibusPermitApplication.idoBase.Reference_Type = sourceValue;
                LoadDocumentfromMasterConfig(lstbusPiUpliftApplicationDocuments);

                if (lstbusPiUpliftApplicationDocuments != null && lstbusPiUpliftApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lstbusPiUpliftApplicationDocuments)
                    {
                        lstentPiUpliftApplicationDocumentsList.PlstentPiUpliftApplicationDocuments.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstentPiUpliftApplicationDocumentsList;
        }

    }
}
