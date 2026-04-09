using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using Master.Entity;

namespace InternalBusinessLogics
{
    public class blExemptionApplication : blPermitApplication
    {
        public blExemptionApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {
            ibusPermitApplication = abusPermitApplication;
            iDLBase = new dlBase(abusPermitApplication.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        [DataMember]
        public busPermitApplication ibusPermitApplication { get; private set; }
        public void CreateNewExemptionApplication()
        {
            try
            {
                ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.pending_submission_status_value;
                ibusPermitApplication.idoBase.applied_date = DateTime.Now;


                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ientPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new srvMasterServiceUtility().CreateNewAddress();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }
        public void OpenExemptionApplication()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    iDLBase.UpdateConfigValueDescription();
                    DataSet ldtset = dlBase.SelectSP("APP_SP_Load_Exemption_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
                        new object[] { ibusPermitApplication.idoBase.permit_application_id });
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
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
                        // Email History
                        if (ldtset.Tables[32] != null && ldtset.Tables[32].Rows.Count > 0)
                        {
                            ibusPermitApplication.ilstbusPermitApplicationEmailHistory = blBase.GetList<busPermitApplicationEmailHistory>(ldtset.Tables[32]).ToList();
                            if (ibusPermitApplication.ilstbusPermitApplicationEmailHistory != null && ibusPermitApplication.ilstbusPermitApplicationEmailHistory.Count > 0)
                            {
                                foreach (var emailHistory in ibusPermitApplication.ilstbusPermitApplicationEmailHistory)
                                {
                                    emailHistory.ientCommunicationTracking = AdminWrapper.GetCommunicationTrackingInformationbyCommunicationTrackingId(emailHistory.idoBase.email_tracking_id);
                                }
                            }
                        }



                        // Document and DocumentDetail
                        List<busExemptionApplicationDocuments> lstApplicantionDOc = new List<busExemptionApplicationDocuments>();
                        List<busExemptionApplicationDocumentDetail> lstApplicationDocDetail = new List<busExemptionApplicationDocumentDetail>();
                        List<busExemptionApplicationParentsDetailsInFiji> lstApplicantParent = new List<busExemptionApplicationParentsDetailsInFiji>();
                        List<busExemptionApplicationGuardianDetailsInFiji> lstApplicantGuardian = new List<busExemptionApplicationGuardianDetailsInFiji>();
                        List<busExemptionApplicationPrimaryApplicantFamilyMemberDetail> lstFamilyMemberfiji = new List<busExemptionApplicationPrimaryApplicantFamilyMemberDetail>();

                        if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                        {
                            lstApplicantionDOc = blBase.GetList<busExemptionApplicationDocuments>(ldtset.Tables[3]).ToList();

                        }

                        if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                        {
                            lstApplicationDocDetail = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[4]).ToList();
                        }

                        List<entDocumentFile> lstdocfile = new List<entDocumentFile>();

                        if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                        {
                            lstdocfile = GetDocumentfilefromDataTable(ldtset.Tables[5]);
                        }

                        // Exemption Application Information
                        if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication = blBase.GetList<busExemptionApplication>(ldtset.Tables[7]).FirstOrDefault();

                            if (ibusPermitApplication.ibusExemptionApplication != null)
                            {
                                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.exemption_category && x.idoBase.exemption_application_id == ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id).FirstOrDefault();
                            }

                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments != null)
                            {

                                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail = lstApplicationDocDetail
                                    .Where(x => x.idoBase.exemption_application_document_id == ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.exemption_application_document_id).ToList();

                                foreach (var docDetail in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail)
                                {
                                    if (docDetail.ientDocumentFile == null)
                                        docDetail.ientDocumentFile = new entDocumentFile();

                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);

                                    CalculateDocumentExpiryDays(docDetail);
                                }
                            }
                        }

                        // Exemption Application Primary Applicant Detail
                        if (ldtset.Tables[8] != null && ldtset.Tables[8].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail = blBase.GetList<busExemptionApplicationPrimaryApplicantDetail>(ldtset.Tables[8]).FirstOrDefault();


                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail != null)
                            {
                                //Document
                                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id > 0)
                                {
                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value).ToList();

                                        if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationDocuments != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                        {
                                            foreach (var document in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationDocuments)
                                            {
                                                document.ilstbusExemptionApplicationDocumentDetail = lstApplicationDocDetail
                                                    .Where(x => x.idoBase.exemption_application_document_id == document.idoBase.exemption_application_document_id
                                                    && document.idoBase.document_for_source_id == ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id).ToList();

                                                //var DocFile = blBase.GetList<busExemptionApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                                foreach (var docDetail in document.ilstbusExemptionApplicationDocumentDetail)
                                                {
                                                    if (docDetail.ientDocumentFile == null)
                                                        docDetail.ientDocumentFile = new entDocumentFile();

                                                    //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);

                                                    CalculateDocumentExpiryDays(docDetail);
                                                }
                                            }

                                        }
                                    }

                                }
                                //Primary Applicant Declration 
                                if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationDeclaration = blBase.GetList<busExemptionApplicationDeclaration>(ldtset.Tables[20]).ToList();
                                }

                                //Primary Applicant Character Declration Comment
                                if (ldtset.Tables[26] != null && ldtset.Tables[26].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationDeclarationComment = blBase.GetList<busExemptionApplicationDeclarationComment>(ldtset.Tables[26]).FirstOrDefault();
                                }

                                //Primary Applicant Character Declration 
                                if (ldtset.Tables[18] != null && ldtset.Tables[18].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationCharactorDeclaration = blBase.GetList<busExemptionApplicationCharactorDeclaration>(ldtset.Tables[18]).ToList();
                                }



                                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ientResidentialAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id);
                                }

                                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ientPostalAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id);
                                }

                                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id);
                                }

                                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id);
                                }
                            }

                        }

                        // Exemption Application Primary Applicant Previous Passport Detail
                        if (ldtset.Tables[9] != null && ldtset.Tables[9].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantPreviousPassports = blBase.GetList<busExemptionApplicationPrimaryApplicantPreviousPassports>(ldtset.Tables[9]).FirstOrDefault();
                        }

                        // Exemption Application Primary Applicant Other Passport Detail
                        if (ldtset.Tables[10] != null && ldtset.Tables[10].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantOtherPassports = blBase.GetList<busExemptionApplicationPrimaryApplicantOtherPassports>(ldtset.Tables[10]).FirstOrDefault();
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationPrimaryApplicantOtherPassports = blBase.GetList<busExemptionApplicationPrimaryApplicantOtherPassports>(ldtset.Tables[10]).ToList();


                        }
                        // Exemption Application Parent Detail in Fiji

                        if (ldtset.Tables[11] != null && ldtset.Tables[11].Rows.Count > 0)
                        {
                            lstApplicantParent = blBase.GetList<busExemptionApplicationParentsDetailsInFiji>(ldtset.Tables[11]).ToList();

                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationParentsDetailsInFiji = blBase.GetList<busExemptionApplicationParentsDetailsInFiji>(ldtset.Tables[11]).ToList();

                        }
                        // Exemption Application Guardian Detail in Fiji
                        if (ldtset.Tables[12] != null && ldtset.Tables[12].Rows.Count > 0)
                        {
                            lstApplicantGuardian = blBase.GetList<busExemptionApplicationGuardianDetailsInFiji>(ldtset.Tables[12]).ToList();

                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationGuardianDetailsInFiji = blBase.GetList<busExemptionApplicationGuardianDetailsInFiji>(ldtset.Tables[12]).ToList();

                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationGuardianDetailsInFiji != null &&
                                 ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationGuardianDetailsInFiji.Count > 0)
                            {
                                foreach (var singleGuardian in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationGuardianDetailsInFiji)
                                {

                                    singleGuardian.ientResidentialAddress = new srvMasterServiceUtility().OpenAddress(singleGuardian.idoBase.residential_id);
                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        singleGuardian.ilstbusExemptionApplicationGuardianDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_guardian &&
                                        x.idoBase.document_for_source_id == singleGuardian.idoBase.exemption_application_guardian_details_in_fiji_id
                                        &&
                                        x.idoBase.exemption_application_id == ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id
                                        ).ToList();

                                        if (singleGuardian.ilstbusExemptionApplicationGuardianDocuments != null && singleGuardian.ilstbusExemptionApplicationGuardianDocuments.Count > 0 && lstApplicationDocDetail != null)
                                        {
                                            foreach (var document in singleGuardian.ilstbusExemptionApplicationGuardianDocuments)
                                            {
                                                document.ilstbusExemptionApplicationDocumentDetail = lstApplicationDocDetail
                                                    .Where(x => x.idoBase.exemption_application_document_id == document.idoBase.exemption_application_document_id).ToList();

                                                // var DocFile = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[14]).ToList();

                                                foreach (var docDetail in document.ilstbusExemptionApplicationDocumentDetail)
                                                {
                                                    if (docDetail.ientDocumentFile == null)
                                                        docDetail.ientDocumentFile = new entDocumentFile();

                                                    //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                                    CalculateDocumentExpiryDays(docDetail);
                                                }
                                            }

                                        }
                                    }

                                }

                            }


                        }
                        if (ldtset.Tables[15] != null && ldtset.Tables[15].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail = blBase.GetList<busExemptionApplicationPrimaryApplicantFamilyMemberDetail>(ldtset.Tables[15]).FirstOrDefault();

                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail != null)
                            {
                                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase.proof_of_citizenship_status_value != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase.proof_of_citizenship_status_value != null)
                                {
                                    string[] values = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase.proof_of_citizenship_status_value.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

                                    entConfigValue lentConfigValue = new entConfigValue();
                                    List<string> strings = new List<string>();

                                    // Iterate over each value
                                    foreach (string value in values)
                                    {
                                        lentConfigValue = new entConfigValue();
                                        lentConfigValue = AdminWrapper.GetConfigValueByConfigIdandConfigConst(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase.proof_of_citizenship_status_id, value);

                                        if (lentConfigValue != null)
                                        {
                                            string description = lentConfigValue.ConfigConstDescription;
                                            strings.Add(description);


                                        }
                                    }
                                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase.proof_of_citizenship_status_description = string.Join(", ", strings);

                                }
                                //Document
                                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase.exemption_application_primary_applicant_detail_id > 0)
                                {
                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.ilstbusExemptionApplicationPrimaryApplicantFamilyMemberDetailDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_family_member).ToList();

                                        if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.ilstbusExemptionApplicationPrimaryApplicantFamilyMemberDetailDocuments != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.ilstbusExemptionApplicationPrimaryApplicantFamilyMemberDetailDocuments.Count > 0 && lstApplicationDocDetail != null)
                                        {
                                            foreach (var documentforfamily in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.ilstbusExemptionApplicationPrimaryApplicantFamilyMemberDetailDocuments)
                                            {
                                                documentforfamily.ilstbusExemptionApplicationDocumentDetail = lstApplicationDocDetail
                                                    .Where(x => x.idoBase.exemption_application_document_id == documentforfamily.idoBase.exemption_application_document_id
                                                    && documentforfamily.idoBase.document_for_source_id == ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase.exemption_application_primary_applicant_family_member_detail_id).ToList();

                                                //  var DocFile = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[17]).ToList();

                                                foreach (var docDetail in documentforfamily.ilstbusExemptionApplicationDocumentDetail)
                                                {
                                                    if (docDetail.ientDocumentFile == null)
                                                        docDetail.ientDocumentFile = new entDocumentFile();

                                                    //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                                    CalculateDocumentExpiryDays(docDetail);
                                                }
                                            }

                                        }
                                    }
                                }
                            }
                        }

                        if (ldtset.Tables[19] != null && ldtset.Tables[19].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail = blBase.GetList<busExemptionApplicationAuthorizedPersonDetail>(ldtset.Tables[19]).FirstOrDefault();
                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.idoBase.business_or_residential_address_id > 0)
                            {
                                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.ientBusinessorResidentialAddress = new srvMasterServiceUtility().OpenAddress(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.idoBase.business_or_residential_address_id);
                                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.ientCorrespondenceAddress = new srvMasterServiceUtility().OpenAddress(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.idoBase.address_of_correspondence_id);

                            }
                        }
                        if (ldtset.Tables[21] != null && ldtset.Tables[21].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail = blBase.GetList<busExemptionApplicationAssistingPersonDetail>(ldtset.Tables[21]).FirstOrDefault();

                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.idoBase.business_location_address_id > 0)
                            {
                                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.ientBusinesslocationAddress = new srvMasterServiceUtility().OpenAddress(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.idoBase.business_location_address_id);

                            }

                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail != null)
                            {
                                //Document
                                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.idoBase.exemption_application_primary_applicant_detail_id > 0)
                                {
                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.ilstbusExemptionApplicationAssistingPersonDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_assist_value).ToList();

                                        if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.ilstbusExemptionApplicationAssistingPersonDocuments != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.ilstbusExemptionApplicationAssistingPersonDocuments.Count > 0 && lstApplicationDocDetail != null)
                                        {
                                            foreach (var documentforfamily in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.ilstbusExemptionApplicationAssistingPersonDocuments)
                                            {
                                                documentforfamily.ilstbusExemptionApplicationDocumentDetail = lstApplicationDocDetail
                                                    .Where(x => x.idoBase.exemption_application_document_id == documentforfamily.idoBase.exemption_application_document_id
                                                    && documentforfamily.idoBase.document_for_source_id == ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.idoBase.exemption_application_assisting_person_detail_id).ToList();

                                                //  var DocFile = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[17]).ToList();

                                                foreach (var docDetail in documentforfamily.ilstbusExemptionApplicationDocumentDetail)
                                                {
                                                    if (docDetail.ientDocumentFile == null)
                                                        docDetail.ientDocumentFile = new entDocumentFile();

                                                    //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);

                                                    CalculateDocumentExpiryDays(docDetail);
                                                }
                                            }

                                        }
                                    }
                                    // }
                                }
                            }


                        }

                        if (ldtset.Tables[24] != null && ldtset.Tables[24].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationAdditionalInfoDocuments = blBase.GetList<busExemptionApplicationDocuments>(ldtset.Tables[24]).ToList();
                        }

                        if (ldtset.Tables[25] != null && ldtset.Tables[25].Rows.Count > 0)
                        {
                            List<busExemptionApplicationDocumentDetail> llstApplicationDocDetaill = new List<busExemptionApplicationDocumentDetail>();
                            llstApplicationDocDetaill = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[25]).ToList();

                            if (llstApplicationDocDetaill != null && llstApplicationDocDetaill.Count > 0)
                            {

                                foreach (var docDetail in llstApplicationDocDetaill)
                                {
                                    if (docDetail.ientDocumentFile == null)
                                        docDetail.ientDocumentFile = new entDocumentFile();

                                    //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                    CalculateDocumentExpiryDays(docDetail);
                                }
                            }
                        }
                        if (ldtset.Tables[27] != null && ldtset.Tables[27].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail = blBase.GetList<busExemptionApplicationPrimaryApplicantDependentsDetail>(ldtset.Tables[27]).ToList();


                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail != null &&
                                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail.Count > 0)
                            {
                                foreach (var dependent in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail)
                                {
                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        dependent.ilstbusExemptionApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value &&
                                        x.idoBase.document_for_source_id == dependent.idoBase.exemption_application_primary_applicant_dependents_detail_id
                                        &&
                                        x.idoBase.exemption_application_id == ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id
                                        ).ToList();

                                        if (dependent.ilstbusExemptionApplicationDocuments != null && dependent.ilstbusExemptionApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                        {
                                            foreach (var document in dependent.ilstbusExemptionApplicationDocuments)
                                            {
                                                document.ilstbusExemptionApplicationDocumentDetail = lstApplicationDocDetail
                                                    .Where(x => x.idoBase.exemption_application_document_id == document.idoBase.exemption_application_document_id).ToList();

                                                // var DocFile = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[14]).ToList();

                                                foreach (var docDetail in document.ilstbusExemptionApplicationDocumentDetail)
                                                {
                                                    if (docDetail.ientDocumentFile == null)
                                                        docDetail.ientDocumentFile = new entDocumentFile();

                                                    //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                                    CalculateDocumentExpiryDays(docDetail);
                                                }
                                            }

                                        }
                                    }

                                }

                            }

                        }
                        if (ldtset.Tables[28] != null && ldtset.Tables[28].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail = blBase.GetList<busExemptionApplicationPrimaryApplicantExemptedPersonDetail>(ldtset.Tables[28]).FirstOrDefault();
                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail != null)

                            {

                                if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                {
                                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail.ilstbusExemptionApplicationExemptedpersonDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_exempted &&
                                        x.idoBase.document_for_source_id == ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail.idoBase.exemption_application_primary_applicant_exempted_person_detail_id
                                        &&
                                        x.idoBase.exemption_application_id == ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id
                                        ).ToList();

                                    if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail.ilstbusExemptionApplicationExemptedpersonDocuments != null
                                        && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail.ilstbusExemptionApplicationExemptedpersonDocuments.Count > 0 && lstApplicationDocDetail != null)
                                    {
                                        foreach (var document in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail.ilstbusExemptionApplicationExemptedpersonDocuments)
                                        {
                                            document.ilstbusExemptionApplicationDocumentDetail = lstApplicationDocDetail
                                                .Where(x => x.idoBase.exemption_application_document_id == document.idoBase.exemption_application_document_id).ToList();

                                            // var DocFile = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[14]).ToList();

                                            foreach (var docDetail in document.ilstbusExemptionApplicationDocumentDetail)
                                            {
                                                if (docDetail.ientDocumentFile == null)
                                                    docDetail.ientDocumentFile = new entDocumentFile();

                                                //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);

                                                CalculateDocumentExpiryDays(docDetail);
                                            }
                                        }

                                    }
                                }



                            }


                        }
                        if (ldtset.Tables[29] != null && ldtset.Tables[29].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantEmploymentDetail = blBase.GetList<busExemptionApplicationPrimaryApplicantEmploymentDetail>(ldtset.Tables[29]).FirstOrDefault();
                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantEmploymentDetail != null)

                            {

                                if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                {
                                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantEmploymentDetail.ilstbusExemptionApplicationEmployemnetPersonDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_employer_value &&
                                        x.idoBase.document_for_source_id == ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantEmploymentDetail.idoBase.exemption_application_primary_applicant_employment_detail_id
                                        &&
                                        x.idoBase.exemption_application_id == ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id
                                        ).ToList();

                                    if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantEmploymentDetail.ilstbusExemptionApplicationEmployemnetPersonDocuments != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantEmploymentDetail.ilstbusExemptionApplicationEmployemnetPersonDocuments.Count > 0 && lstApplicationDocDetail != null)
                                    {
                                        foreach (var document in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantEmploymentDetail.ilstbusExemptionApplicationEmployemnetPersonDocuments)
                                        {
                                            document.ilstbusExemptionApplicationDocumentDetail = lstApplicationDocDetail
                                                .Where(x => x.idoBase.exemption_application_document_id == document.idoBase.exemption_application_document_id).ToList();

                                            // var DocFile = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[14]).ToList();

                                            foreach (var docDetail in document.ilstbusExemptionApplicationDocumentDetail)
                                            {
                                                if (docDetail.ientDocumentFile == null)
                                                    docDetail.ientDocumentFile = new entDocumentFile();

                                                //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                                docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);

                                                CalculateDocumentExpiryDays(docDetail);
                                            }
                                        }

                                    }
                                }



                            }


                        }
                        if (ldtset.Tables[30] != null && ldtset.Tables[30].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionFamilyLineageForPrincipalCitizenFamilyMember = blBase.GetList<busExemptionFamilyLineageForPrincipalCitizenFamilyMember>(ldtset.Tables[30]).ToList();
                        }

                        //document for exemption application cancellation 
                        if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCurrentPermitCancellationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_currrent_cancellation_letter).FirstOrDefault();

                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCurrentPermitCancellationDocuments != null && lstApplicationDocDetail != null)
                            {
                                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCurrentPermitCancellationDocuments.ilstbusExemptionApplicationDocumentDetail = lstApplicationDocDetail
                                    .Where(x => x.idoBase.exemption_application_document_id == ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCurrentPermitCancellationDocuments.idoBase.exemption_application_document_id
                                    && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCurrentPermitCancellationDocuments.idoBase.document_for_source_id == ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id).ToList();
                                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCurrentPermitCancellationDocuments.ilstbusExemptionApplicationDocumentDetail != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCurrentPermitCancellationDocuments.ilstbusExemptionApplicationDocumentDetail.Count > 0)
                                {
                                    //var DocFile = blBase.GetList<busExemptionApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                    foreach (var docDetail in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCurrentPermitCancellationDocuments.ilstbusExemptionApplicationDocumentDetail)
                                    {
                                        if (docDetail.ientDocumentFile == null)
                                            docDetail.ientDocumentFile = new entDocumentFile();

                                        //docDetail.ientDocumentFile = lstdocfile.Where(x => x.DocumentFileId == docDetail.idoBase.document_file_id).FirstOrDefault();
                                        docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        CalculateDocumentExpiryDays(docDetail);
                                    }
                                }


                            }
                        }
                        //APP_EXEMPTION_EXISTING_PERMIT_APPLICATION
                        if (ldtset.Tables[31] != null && ldtset.Tables[31].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionExistingPermitApplication = blBase.GetList<busExemptionExistingPermitApplication>(ldtset.Tables[31]).FirstOrDefault();
                        }



                    }
                    CheckPermitStatusValue();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CalculateDocumentExpiryDays(busExemptionApplicationDocumentDetail abusExemptionApplicationDocumentDetail)
        {
            try
            {
                if (abusExemptionApplicationDocumentDetail?.idoBase?.issued_date != null)
                {
                    long obj = ((long)(abusExemptionApplicationDocumentDetail.idoBase.issued_date.Value.Date - DateTime.Now).TotalDays);

                    if (obj > 0)
                    {
                        abusExemptionApplicationDocumentDetail.idoBase.str_expiry_comment = string.Format("{0} Days To Expiry", obj);
                    }
                    else
                    {
                        abusExemptionApplicationDocumentDetail.idoBase.str_expiry_comment = string.Format("Expired");
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //newly added.....s
        private void CheckPermitStatusValue()
        {
            var category = ibusPermitApplication.idoBase.permit_category_value;
            var permitApplicationId = ibusPermitApplication.idoBase.permit_application_id;

            if (category == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
            {
                var visa = dlBase.Select<busVisa>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.visa_id).FirstOrDefault();

                if (visa?.idoBase?.visa_id > 0) SetPermitStatus(visa.idoBase.permit_status_value, visa.idoBase.ibms_permit_ref_no, visa.idoBase.permit_number);
            }
            else if (category == PermitApplicationConstants.PermitApplication.exemption_category)
            {
                var exemption = dlBase.Select<busExemption>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.exemption_id).FirstOrDefault();

                if (exemption?.idoBase?.exemption_id > 0) SetPermitStatus(exemption.idoBase.exemption_status_value, exemption.idoBase.ibms_exemption_ref_no, exemption.idoBase.exemption_number);
            }
            else if (category == PermitApplicationConstants.PermitApplication.citizenship_category)
            {
                var citizenship = dlBase.Select<busCitizenship>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.citizenship_id).FirstOrDefault();

                if (citizenship?.idoBase?.citizenship_id > 0) SetPermitStatus(citizenship.idoBase.permit_status_value, citizenship.idoBase.ibms_permit_ref_no, citizenship.idoBase.permit_number);
            }
            else
            {
                var permit = dlBase.Select<busPermit>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { permitApplicationId }).OrderBy(x => x.idoBase.permit_id).FirstOrDefault();

                if (permit?.idoBase?.permit_id > 0) SetPermitStatus(permit.idoBase.permit_status_value, permit.idoBase.ibms_permit_ref_no, permit.idoBase.permit_number);
            }
        }

        private void SetPermitStatus(string status, string refNo, string permitNumber)
        {
            ibusPermitApplication.idoBase.permit_status_value = status;

            ibusPermitApplication.idoBase.is_permit_active = (status == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit && !string.IsNullOrEmpty(refNo) && !string.IsNullOrEmpty(permitNumber)) ? "Y" : "N";
        }
    }
}