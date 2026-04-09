using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using ApplicationConstants;
using Galaxy.BaseObjectLogics;
using ApplicationObjects;
using AdminUtility;
using ApplicationServiceUtility;
using ITGAdminServiceContract;
using Master.Entity;
using System.Data;
using ExternalServiceLogics;
using System.Text.RegularExpressions;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplication : blBase
    {
        public busPermitApplication ibusPermitApplication { get; set; }
        public blStudyPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {
            ibusPermitApplication = abusPermitApplication;
            iDLBase = new dlBase(abusPermitApplication.idoBase);
        }

        [DataMember]
        public busStudyPermitApplication ibusStudyPermitApplication { get; private set; }
       
        public void SetIsApproveddatevalidate()
        {
            try
            {
                if (ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    if (ibusPermitApplication.ilstbusPermitApplicationStatusHistory != null && ibusPermitApplication.ilstbusPermitApplicationStatusHistory.Count > 0)
                    {
                        busPermitApplicationStatusHistory lbusPermitApplicationStatusHistory = ibusPermitApplication.ilstbusPermitApplicationStatusHistory.Where(x => x.idoBase.status_value == PermitApplicationConstants.PermitApplication.approved_on_condition_status_value).OrderByDescending(x => x.idoBase.permit_application_status_history_id).FirstOrDefault();
                        if (lbusPermitApplicationStatusHistory != null && lbusPermitApplicationStatusHistory.idoBase != null)
                        {
                            ibusPermitApplication.idoBase.is_approved_date_validate = MasterConstants.YesConst;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void OpenStudyPermitApplication()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    iDLBase.UpdateConfigValueDescription();


                    if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        DataSet ldtset = dlBase.SelectSP("APP_SP_Load_Study_Permit_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
                            new object[] { ibusPermitApplication.idoBase.permit_application_id });
                        if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                        {
                            ibusPermitApplication.idoBase.appeal_submit_extended_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPermitApplication.idoBase.appeal_submit_extended_by);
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
                                    SetIsApproveddatevalidate();
                                }
                            }
                            //visiitor visa application
                            if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusStudyPermitApplication = blBase.GetList<busStudyPermitApplication>(ldtset.Tables[4]).FirstOrDefault();
                            }


                            List<busStudyPermitApplicationDocuments> lstApplicantionDOc = new List<busStudyPermitApplicationDocuments>();
                            List<busStudyPermitApplicationDocumentsDetail> lstApplicationDocDetail = new List<busStudyPermitApplicationDocumentsDetail>();

                            if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                            {
                                lstApplicantionDOc = blBase.GetList<busStudyPermitApplicationDocuments>(ldtset.Tables[5]).ToList();

                            }

                            if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                            {
                                lstApplicationDocDetail = blBase.GetList<busStudyPermitApplicationDocumentsDetail>(ldtset.Tables[6]).ToList();
                            }

                            //if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                            //{
                            //    ibusPermitApplication = blBase.GetList<busStudyPermitApplicationDocumentsDetail>(ldtset.Tables[6]).ToList();
                            //}

                            // Primary Applicant details
                            if (ldtset.Tables[8] != null && ldtset.Tables[8].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail = blBase.GetList<busStudyPermitApplicationPrimaryApplicantDetail>(ldtset.Tables[8]).FirstOrDefault();

                                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.modified_by != null)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.modified_by);
                                }

                                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = OpenAddress(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientPostalAddress = OpenAddress(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientPostalAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = OpenAddress(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = OpenAddress(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail != null)
                                {
                                    //Document
                                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id > 0)
                                    {
                                        if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                        {
                                            ibusPermitApplication.ibusStudyPermitApplication.ilstbusStudyPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value).ToList();

                                            if (ibusPermitApplication.ibusStudyPermitApplication.ilstbusStudyPermitApplicationDocuments != null && ibusPermitApplication.ibusStudyPermitApplication.ilstbusStudyPermitApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                            {
                                                foreach (var documents in ibusPermitApplication.ibusStudyPermitApplication.ilstbusStudyPermitApplicationDocuments)
                                                {
                                                    documents.ilstbusStudyPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                                        .Where(x => x.idoBase.study_permit_application_document_id == documents.idoBase.study_permit_application_document_id).ToList();

                                                    foreach (var docDetail in documents.ilstbusStudyPermitApplicationDocumentsDetail)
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
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails = blBase.GetList<busStudyPermitApplicationPrimaryApplicantDependentDetails>(ldtset.Tables[9]).ToList();
                                }

                                if (ldtset.Tables[10] != null && ldtset.Tables[10].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = blBase.GetList<busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji>(ldtset.Tables[10]).ToList();
                                }

                                if (ldtset.Tables[11] != null && ldtset.Tables[11].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = blBase.GetList<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji>(ldtset.Tables[11]).ToList();


                                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
                                    {
                                        foreach (var obj in ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji)
                                        {
                                            if (obj.idoBase.contact_person_residential_address_id > 0)
                                            {

                                                obj.ientResidentialAddress = OpenAddress(obj.idoBase.contact_person_residential_address_id);
                                            }
                                        }
                                    }
                                }

                                if (ldtset.Tables[12] != null && ldtset.Tables[12].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationDeclaration = blBase.GetList<busStudyPermitApplicationDeclaration>(ldtset.Tables[12]).ToList();
                                    foreach (var obj in ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationDeclaration)
                                    {
                                        if (obj.idoBase.is_mandatory == MasterConstants.YesConst)
                                        {
                                            if (obj.idoBase.declaration != null && obj.idoBase.declaration.Contains("<b>") && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.given_names != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.surname != null)
                                            {
                                                string pattern = @"<b>(.*?)</b>";

                                                string FUllName = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                                                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.surname;

                                                obj.idoBase.declaration = Regex.Replace(obj.idoBase.declaration, pattern, $"<b>{FUllName}</b>");
                                            }
                                        }
                                            
                                    }
                                       
                                }

                                if (ldtset.Tables[13] != null && ldtset.Tables[13].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationCharactorDeclaration = blBase.GetList<busStudyPermitApplicationCharactorDeclaration>(ldtset.Tables[13]).ToList();
                                }

                                if (ldtset.Tables[14] != null && ldtset.Tables[14].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationCharactorDeclarationComments = blBase.GetList<busStudyPermitApplicationCharactorDeclarationComments>(ldtset.Tables[14]).FirstOrDefault();
                                }

                                if (ldtset.Tables[15] != null && ldtset.Tables[15].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusReceipt = blBase.GetList<busReceipt>(ldtset.Tables[15]).FirstOrDefault();
                                }

                                if (ldtset.Tables[16] != null && ldtset.Tables[16].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ilstbusPermitApplicationEmailHistory = blBase.GetList<busPermitApplicationEmailHistory>(ldtset.Tables[16]).ToList();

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


                                if (ldtset.Tables[17] != null && ldtset.Tables[17].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = blBase.GetList<busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails>(ldtset.Tables[17]).ToList();
                                }

                                if (ldtset.Tables[18] != null && ldtset.Tables[18].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies = blBase.GetList<busStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies>(ldtset.Tables[18]).FirstOrDefault();
                                }

                                if (ldtset.Tables[19] != null && ldtset.Tables[19].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies = blBase.GetList<busStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies>(ldtset.Tables[19]).FirstOrDefault();

                                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.idoBase.research_conducted_place_address_id > 0)
                                    {
                                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.ientResearchConductedAddress = OpenAddress(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.idoBase.research_conducted_place_address_id);
                                    }
                                    else
                                    {
                                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.ientResearchConductedAddress = new entAddress();
                                    }
                                }

                                if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = blBase.GetList<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication>(ldtset.Tables[20]).ToList();

                                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Count > 0)
                                    {
                                        foreach (var obj in ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
                                        {
                                            if (obj.idoBase.address_id > 0)
                                            {

                                                obj.ientAddress = OpenAddress(obj.idoBase.address_id);
                                            }
                                        }
                                    }
                                }

                                if (ldtset.Tables[21] != null && ldtset.Tables[21].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails = blBase.GetList<busStudyPermitApplicationPrimaryApplicantInstitutionDetails>(ldtset.Tables[21]).FirstOrDefault();

                                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.guardian_address_id_in_fiji > 0)
                                    {
                                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.ientGuardianAddress = OpenAddress(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.guardian_address_id_in_fiji);
                                    }
                                }


                                if (ldtset.Tables[22] != null && ldtset.Tables[22].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails = blBase.GetList<busStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails>(ldtset.Tables[22]).FirstOrDefault();
                                }

                                if (ldtset.Tables[23] != null && ldtset.Tables[23].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantOtherPassports = blBase.GetList<busStudyPermitApplicationPrimaryApplicantOtherPassports>(ldtset.Tables[23]).FirstOrDefault();
                                }

                                if (ldtset.Tables[24] != null && ldtset.Tables[24].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecades = blBase.GetList<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade>(ldtset.Tables[24]).ToList();

                                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecades != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecades.Count > 0)
                                    {
                                        foreach (var obj in ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecades)
                                        {
                                            if (obj.idoBase.residential_address_id > 0)
                                            {

                                                obj.ientResidentialAddress = OpenAddress(obj.idoBase.residential_address_id);
                                            }

                                            if (obj.idoBase.spouse_address_id > 0)
                                            {
                                                obj.ientSpouseAddress = OpenAddress(obj.idoBase.spouse_address_id);
                                            }
                                        }
                                    }
                                }

                                if (ldtset.Tables[25] != null && ldtset.Tables[25].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationTermsAndConditions = blBase.GetList<busStudyPermitApplicationTermsAndConditions>(ldtset.Tables[25]).ToList();
                                }

                                if (ldtset.Tables[26] != null && ldtset.Tables[26].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments = blBase.GetList<busStudyPermitApplicationDocuments>(ldtset.Tables[26]).FirstOrDefault();

                                }

                                if (ldtset.Tables[27] != null && ldtset.Tables[27].Rows.Count > 0)
                                {
                                    List<busStudyPermitApplicationDocumentsDetail> lstApplicationDocDetaill = new List<busStudyPermitApplicationDocumentsDetail>();
                                    lstApplicationDocDetaill = blBase.GetList<busStudyPermitApplicationDocumentsDetail>(ldtset.Tables[27]).ToList();

                                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments != null && lstApplicationDocDetaill != null)
                                    {
                                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail = lstApplicationDocDetaill
                                            .Where(x => x.idoBase.study_permit_application_document_id == ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail)
                                        {
                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }
                                    }
                                }

                                if (ldtset.Tables[28] != null && ldtset.Tables[28].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusAppealApplicationRequiredInformation = blBase.GetList<busAppealApplicationRequiredInformation>(ldtset.Tables[28]).FirstOrDefault();
                                }

                                if (ldtset.Tables[29] != null && ldtset.Tables[29].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusrequiredinfoStudypermitdocuments = blBase.GetList<busStudyPermitApplicationDocuments>(ldtset.Tables[29]).FirstOrDefault();

                                }

                                if (ldtset.Tables[30] != null && ldtset.Tables[30].Rows.Count > 0)
                                {
                                    List<busStudyPermitApplicationDocumentsDetail> lstApplicationDocDetaill = new List<busStudyPermitApplicationDocumentsDetail>();
                                    lstApplicationDocDetaill = blBase.GetList<busStudyPermitApplicationDocumentsDetail>(ldtset.Tables[30]).ToList();

                                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusrequiredinfoStudypermitdocuments != null && lstApplicationDocDetaill != null)
                                    {
                                        ibusPermitApplication.ibusStudyPermitApplication.ibusrequiredinfoStudypermitdocuments.ilstbusStudyPermitApplicationDocumentsDetail = lstApplicationDocDetaill.Where(x => x.idoBase.study_permit_application_document_id == ibusPermitApplication.ibusStudyPermitApplication.ibusrequiredinfoStudypermitdocuments.idoBase.study_permit_application_document_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusStudyPermitApplication.ibusrequiredinfoStudypermitdocuments.ilstbusStudyPermitApplicationDocumentsDetail)
                                        {
                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }
                                    }
                                }

                                if (ldtset.Tables[31] != null && ldtset.Tables[31].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason = blBase.GetList<busPermitApplicationRecommendationRejectReason>(ldtset.Tables[31]).ToList();
                                }

                                if (ldtset.Tables[33] != null && ldtset.Tables[33].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments = blBase.GetList<busStudyPermitApplicationDocuments>(ldtset.Tables[33]).FirstOrDefault();
                                }

                                if (ldtset.Tables[34] != null && ldtset.Tables[34].Rows.Count > 0)
                                {
                                    List<busStudyPermitApplicationDocumentsDetail> llstApplicationDocDetaill = new List<busStudyPermitApplicationDocumentsDetail>();
                                    llstApplicationDocDetaill = blBase.GetList<busStudyPermitApplicationDocumentsDetail>(ldtset.Tables[34]).ToList();

                                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments != null && llstApplicationDocDetaill != null)
                                    {
                                        ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.ilstbusStudyPermitApplicationDocumentsDetail =
                                            llstApplicationDocDetaill.Where(x => x.idoBase.study_permit_application_document_id ==
                                           ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.idoBase.study_permit_application_document_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.ilstbusStudyPermitApplicationDocumentsDetail)
                                        {

                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    CheckPermitStatusValue();
                }
            }
            catch (Exception ex)
            {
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

        //Newly added.....s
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
