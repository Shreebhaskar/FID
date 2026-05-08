using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{

    [DataContract]
    [Serializable]
    public class blCitizenshipApplication : blPermitApplication
    {
        public blCitizenshipApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {
            ibusPermitApplication = abusPermitApplication;
            iDLBase = new dlBase(abusPermitApplication.idoBase);
        }

        [DataMember]
        public busPermitApplication ibusPermitApplication { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            iDLBase.UpdateConfigValueDescription();
            ibusPermitApplication.idoBase.old_value = string.Empty;
            ibusPermitApplication.idoBase.old_value = JsonUtility.SerializeObject(ibusPermitApplication.idoBase);
            return base.BeforeSave();
        }

        public void CreateCitizenshipApplication()
        {
            try
            {
                ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.pending_submission_status_value;
                ibusPermitApplication.idoBase.applied_date = DateTime.Now;

                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ientbussinessAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientbussinessAddress = new srvMasterServiceUtility().CreateNewAddress();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SavePermitApplicationBasedOnStepNumber()
        {
            try
            {
                blCitizenshipApplication lblCitizenshipApplication = new blCitizenshipApplication(ibusPermitApplication);

                if (lblCitizenshipApplication != null)
                {
                    lblCitizenshipApplication.SavePermitApplication();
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
                                SaveCitizenshipPrimaryApplicantDetail();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.PassportrDetail:
                            {
                                SavePrimaryApplicantpassportDetail();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.ApplicantAddressDetails:
                            {
                                SaveCitizenshipPrimaryApplicantAddressDetails();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.parentsholdingfijiDetails:
                            {
                                SaveCitizenshipApplicationParentsHoldingFijiCitizenshipDetails();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.AuthorizedRecipientsInformation:
                            {
                                SaveCitizenshipApplicationAuthorizedRecipientsInformation();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.AssistanceDetails:
                            {
                                SaveCitizenshipApplicationAssistingPersonDetail();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.ForeignChildAdopted:
                            {
                                SaveCitizenshipApplicantLegalAdoptedDetail();
                                break;
                            }

                        case PermitApplicationConstants.StudyPermitSteps.AdditionalDetails:
                            {
                                SaveCitizenApplicationAdditionalInfo();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.ApplicantspreviousFijiCitizenship:
                            {
                                SaveCitizenApplicationspreviousFijiCitizenship();
                                break;
                            }

                        case PermitApplicationConstants.CitizenshipSteps.ReferenceDetails:
                            {
                                SaveCitizenApplicationsReferenceDetails();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.MarriageAndEntryIntoFijiDetails:
                            {
                                SaveCitizenApplicationsMarriageAndEntryIntoFijiDetails();
                                break;
                            }

                        case PermitApplicationConstants.CitizenshipSteps.CitizenshipByNaturalization:
                            {
                                SaveCitizenApplicationsCitizenshipByNaturalization();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.ApplicantParentsBecomingFijiCitizenDetails:
                            {
                                SaveCitizenApplicantParentsBecomingFijiCitizenDetails();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.ApplicantRenunciationDetails:
                            {
                                SaveCitizenApplicantRenunciationDetails();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.LoosePossessionOfCertificateDetails:
                            {
                                SaveCitizenApplicantLoosePossessionOfCertificateDetails();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.CitizenshipCollectionDetails:
                            {
                                SaveCitizenApplicantCitizenshipCollectionDetailsDetails();
                                break;
                            }
                        case PermitApplicationConstants.CitizenshipSteps.CitizenshipbyRegistration:
                            {
                                SaveCitizenApplicantCitizenshipbyRegistrationDetails();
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

        public void SaveCitizenApplicantCitizenshipbyRegistrationDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration.errorMsgList.Count == 0)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;

                    blCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration lblCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration = new blCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration);
                    lblCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration.SaveCitizenApplicantCitizenshipbyRegistrationDetails();
                }

                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                {
                    blCitizenshipApplicationPrimaryApplicantDetail lblCitizenshipApplicationPrimaryApplicantDetail = new blCitizenshipApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail);
                    lblCitizenshipApplicationPrimaryApplicantDetail.SaveCitizenshipApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCitizenApplicantCitizenshipCollectionDetailsDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.errorMsgList.Count == 0)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;


                    blCitizenshipApplicationPrimaryCitizenshipCollectionDetails lblCitizenshipApplicationPrimaryCitizenshipCollectionDetails = new blCitizenshipApplicationPrimaryCitizenshipCollectionDetails(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails);
                    lblCitizenshipApplicationPrimaryCitizenshipCollectionDetails.SaveCitizenshipApplicationPrimaryCitizenshipCollectionDetails();

                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.ilstbusCitizenshipApplicationDocuments != null && ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.ilstbusCitizenshipApplicationDocuments.Count > 0)
                    {
                        foreach (var document in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.ilstbusCitizenshipApplicationDocuments)
                        {
                            document.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                            document.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_Authorized_Person;
                            document.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                            //document.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.do;

                            //document.idoBase.is_mandatory = MasterConstants.NoConst;
                            document.idoBase.document_for_source_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.idoBase.citizenship_application_primary_citizenship_collection_details_id;
                            // document.idoBase.exemption_application_id = ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id;

                            blCitizenshipApplicationDocuments lblCitizenshipApplicationDocuments = new blCitizenshipApplicationDocuments(document);
                            lblCitizenshipApplicationDocuments.SaveCitizenshipApplicationDocuments();
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCitizenApplicantLoosePossessionOfCertificateDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicantLoosePossessionOfCertificateDetails.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicantLoosePossessionOfCertificateDetails.errorMsgList.Count == 0)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicantLoosePossessionOfCertificateDetails.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;

                    blCitizenshipApplicantLoosePossessionOfCertificateDetails lblCitizenshipApplicantLoosePossessionOfCertificateDetails = new blCitizenshipApplicantLoosePossessionOfCertificateDetails(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicantLoosePossessionOfCertificateDetails);
                    lblCitizenshipApplicantLoosePossessionOfCertificateDetails.SaveCitizenApplicantLoosePossessionOfCertificateDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCitizenApplicantRenunciationDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails.errorMsgList.Count == 0)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;


                    blCitizenshipApplicationPrimaryApplicantRenunciationDetails lblCitizenshipApplicationPrimaryApplicantRenunciationDetails = new blCitizenshipApplicationPrimaryApplicantRenunciationDetails(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails);
                    lblCitizenshipApplicationPrimaryApplicantRenunciationDetails.SaveCitizenApplicantRenunciationDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCitizenApplicantParentsBecomingFijiCitizenDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails.errorMsgList.Count == 0)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;


                    blCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails lblCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails = new blCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails);
                    lblCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails.SaveCitizenApplicantParentsBecomingFijiCitizenDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCitizenApplicationsCitizenshipByNaturalization()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization.errorMsgList.Count == 0)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;


                    blCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization lblCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization = new blCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization);
                    lblCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization.SaveCitizenApplicationsCitizenshipByNaturalization();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCitizenApplicationsMarriageAndEntryIntoFijiDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails.errorMsgList.Count == 0)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;


                    blCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails lblCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails = new blCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails);
                    lblCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails.SaveCitizenApplicationsMarriageAndEntryIntoFijiDetails();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCitizenApplicationsReferenceDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.errorMsgList.Count == 0)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;

                    blCitizenshipApplicationPrimaryApplicantReferenceDetails lblCitizenshipApplicationPrimaryApplicantReferenceDetails = new blCitizenshipApplicationPrimaryApplicantReferenceDetails(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails);
                    lblCitizenshipApplicationPrimaryApplicantReferenceDetails.SaveCitizenApplicationsReferenceDetails();


                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.ilstbusCitizenshipApplicationDocuments != null && ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.ilstbusCitizenshipApplicationDocuments.Count > 0)
                    {
                        foreach (var document in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.ilstbusCitizenshipApplicationDocuments)
                        {
                            document.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                            document.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_Reference_details;
                            document.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                            document.idoBase.document_for_source_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.idoBase.citizenship_application_primary_applicant_reference_details_id;
                            document.idoBase.citizenship_application_id = ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id;


                            if(!string.IsNullOrWhiteSpace( document.idoBase.document_type_value))
                            {
                                blCitizenshipApplicationDocuments lblCitizenshipApplicationDocuments = new blCitizenshipApplicationDocuments(document);
                                lblCitizenshipApplicationDocuments.SaveCitizenshipApplicationDocuments();
                            }
                        }
                    }

                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        blCitizenshipApplicationPrimaryApplicantDetail lblCitizenshipApplicationPrimaryApplicantDetail = new blCitizenshipApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail);
                        lblCitizenshipApplicationPrimaryApplicantDetail.SaveCitizenshipApplicationPrimaryApplicantDetail();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCitizenApplicationspreviousFijiCitizenship()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails.errorMsgList.Count == 0)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;


                    blCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails lblCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails = new blCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails);
                    lblCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails.SaveCitizenApplicationspreviousFijiCitizenship();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCitizenshipApplicantLegalAdoptedDetail()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail.errorMsgList.Count == 0)
                {
                    blCitizenshipApplicationPrimaryApplicantDetail lblCitizenshipApplicationPrimaryApplicantDetail = new blCitizenshipApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail);
                    lblCitizenshipApplicationPrimaryApplicantDetail.SaveCitizenshipApplicationPrimaryApplicantDetail();


                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;
                    blCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail lblCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail = new blCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail);
                    lblCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail.SaveCitizenshipApplicantLegalAdoptedDetail();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCitizenApplicationAdditionalInfo()
        {
            try
            {
                blCitizenshipApplicationInformation lblCitizenshipApplicationInformation = new blCitizenshipApplicationInformation(ibusPermitApplication.ibusCitizenshipApplication);
                lblCitizenshipApplicationInformation.SaveCitizenshipApplication();


                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments != null && ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments.idoBase != null)
                {

                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;

                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_id = ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id;

                    blCitizenshipApplicationDocuments lblCitizenshipApplicationDocuments = new blCitizenshipApplicationDocuments(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments);
                    lblCitizenshipApplicationDocuments.SaveCitizenshipApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCitizenshipPrimaryApplicantAddressDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id > 0 &&
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientResidentialAddress != null &&
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientPostalAddress != null &&
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress != null &&
                     ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedPostalAddress != null)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientResidentialAddress);
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientPostalAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientPostalAddress);
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedPostalAddress);
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress);


                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientResidentialAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientPostalAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientPostalAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientPostalAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedPostalAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedPostalAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new Master.Entity.entAddress();
                    }

                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        blCitizenshipApplicationPrimaryApplicantDetail lblCitizenshipApplicationPrimaryApplicantDetail = new blCitizenshipApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail);
                        lblCitizenshipApplicationPrimaryApplicantDetail.SaveCitizenshipApplicationPrimaryApplicantDetail();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SavePrimaryApplicantpassportDetail()
        {
            try
            {
                ibusPermitApplication.errorMsgList = new List<uMessage>();
                ValidatePassportnumberforpendingApplication();
                ValidateCitizenshipApplicationPrimaryApplicantPassportAndCitizenship();

                if (ibusPermitApplication.idoBase != null && ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        base.SaveCitizenshipApplicationPrimaryApplicantPassportDetail();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void ValidateCitizenshipApplicationPrimaryApplicantPassportAndCitizenship()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value))
                {

                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.country_of_citizenship_value != ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value)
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


        internal virtual void ValidatePassportnumberforpendingApplication()
        {
            if (ibusPermitApplication.errorMsgList == null)
                ibusPermitApplication.errorMsgList = new List<uMessage>();

            try
            {
                DataSet ldt = dlBase.SelectSP("APP_SP_VALIDATE_CITIZENSHIP_PENDING_APPLICATION_for_PASSPORTNUMBER",
                new string[] { "@PASSPORT_NUMBER", "@NATIONALITY_VALUE", "@CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                new object[] {ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.passport_number,
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.country_of_citizenship_value,
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id});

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

        public entDDLData LoadCitizenshipDiclaimerDocumentsList()
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string Is_qualified = "N";
                string permit_type = string.Empty;
                if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.ChildoftheFijiCitizenBelow18Years && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                {
                    permit_type = PermitApplicationConstants.PermitApplicationType.ChildofaFijiCitizenbornoutsideFijiAbove18;
                }
                else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.AdoptedForeignChildofaFijiCitizen && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                {
                    permit_type = PermitApplicationConstants.PermitApplicationType.AdoptedForeignChildofaFijiCitizenAbove18;
                }
                else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.AChildofwhoseParentsbecomeaFijiCitizen && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                {
                    permit_type = PermitApplicationConstants.PermitApplicationType.AChildofwhoseParentsbecomeaFijiCitizenAbove18;
                }
                else
                {
                    permit_type = ibusPermitApplication.idoBase.permit_type_value;
                }

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDisclaimerDocumentsBasedOnReferenceTypefromMaster_for_Exemption", new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                 new object[] { permit_type, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "" });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    entDDL lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("primaryApplicant", ldtset.Tables[0]);
                    lentDDLData.Data.Add(lentDDL);
                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("dependentDocument", ldtset.Tables[1]);
                    lentDDLData.Data.Add(lentDDL);
                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("employerDocument", ldtset.Tables[2]);
                    lentDDLData.Data.Add(lentDDL);
                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("guardianDocument", ldtset.Tables[3]);
                    lentDDLData.Data.Add(lentDDL);
                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("FijiCitizenFamilyMemberDocument", ldtset.Tables[4]);
                    lentDDLData.Data.Add(lentDDL);
                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("ExemptedDocument", ldtset.Tables[5]);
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

        public entDDLData LoadCitizenshipDiclaimerEligibilityList()
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string Is_qualified = "N";

                string permit_type = string.Empty;
                if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.ChildoftheFijiCitizenBelow18Years && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                {
                    permit_type = PermitApplicationConstants.PermitApplicationType.ChildofaFijiCitizenbornoutsideFijiAbove18;
                }
                else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.AdoptedForeignChildofaFijiCitizen && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                {
                    permit_type = PermitApplicationConstants.PermitApplicationType.AdoptedForeignChildofaFijiCitizenAbove18;
                }
                else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.AChildofwhoseParentsbecomeaFijiCitizen && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                {
                    permit_type = PermitApplicationConstants.PermitApplicationType.AChildofwhoseParentsbecomeaFijiCitizenAbove18;
                }
                else
                {
                    permit_type = ibusPermitApplication.idoBase.permit_type_value;
                }

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadVisitorsVisaEligibilityBasedOnReferTypefromMaster",
               new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED" },
                    new object[] { permit_type, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    entDDL lentDDL = new entDDL().SetDDLValuefromDataTableForVisitorsVisaEligibility("primaryApplicant", ldtset.Tables[0]);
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


        public void OpenCitizenshipPermitApplication()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    iDLBase.UpdateConfigValueDescription();


                    if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        DataSet ldtset = dlBase.SelectSP("APP_SP_Load_citizenship_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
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

                            if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusCitizenshipApplication = blBase.GetList<busCitizenshipApplication>(ldtset.Tables[4]).FirstOrDefault();
                            }


                            List<busCitizenshipApplicationDocuments> lstApplicantionDOc = new List<busCitizenshipApplicationDocuments>();
                            List<busCitizenshipApplicationDocumentDetail> lstApplicationDocDetail = new List<busCitizenshipApplicationDocumentDetail>();

                            if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                            {
                                lstApplicantionDOc = blBase.GetList<busCitizenshipApplicationDocuments>(ldtset.Tables[5]).ToList();

                            }

                            if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                            {
                                lstApplicationDocDetail = blBase.GetList<busCitizenshipApplicationDocumentDetail>(ldtset.Tables[6]).ToList();
                            }


                            // Primary Applicant details
                            if (ldtset.Tables[8] != null && ldtset.Tables[8].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail = blBase.GetList<busCitizenshipApplicationPrimaryApplicantDetail>(ldtset.Tables[8]).FirstOrDefault();

                                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.modified_by != null)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.modified_by);
                                }

                                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientResidentialAddress = OpenAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientResidentialAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientPostalAddress = OpenAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientPostalAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = OpenAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = OpenAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail != null)
                                {
                                    //Document
                                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id > 0)
                                    {
                                        if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                        {
                                            ibusPermitApplication.ibusCitizenshipApplication.ilstbusCitizenshipApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value).ToList();

                                            if (ibusPermitApplication.ibusCitizenshipApplication.ilstbusCitizenshipApplicationDocuments != null && ibusPermitApplication.ibusCitizenshipApplication.ilstbusCitizenshipApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                            {
                                                foreach (var documents in ibusPermitApplication.ibusCitizenshipApplication.ilstbusCitizenshipApplicationDocuments)
                                                {
                                                    documents.ilstbusCitizenshipApplicationDocumentDetail = lstApplicationDocDetail
                                                        .Where(x => x.idoBase.citizenship_application_document_id == documents.idoBase.citizenship_application_document_id
                                                        && documents.idoBase.document_for_source_id == ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id).ToList();

                                                    foreach (var docDetail in documents.ilstbusCitizenshipApplicationDocumentDetail)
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
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantOtherCurrentPassport = blBase.GetList<busCitizenshipApplicationPrimaryApplicantOtherCurrentPassport>(ldtset.Tables[9]).FirstOrDefault();
                                }

                                if (ldtset.Tables[10] != null && ldtset.Tables[10].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantOtherPreviousPassport = blBase.GetList<busCitizenshipApplicationPrimaryApplicantOtherPreviousPassport>(ldtset.Tables[10]).FirstOrDefault();
                                }

                                if (ldtset.Tables[11] != null && ldtset.Tables[11].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails = blBase.GetList<busCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails>(ldtset.Tables[11]).FirstOrDefault();
                                }

                                if (ldtset.Tables[12] != null && ldtset.Tables[12].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationDeclaration = blBase.GetList<busCitizenshipApplicationDeclaration>(ldtset.Tables[12]).ToList();
                                }

                                if (ldtset.Tables[13] != null && ldtset.Tables[13].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationCharactorDeclaration = blBase.GetList<busCitizenshipApplicationCharactorDeclaration>(ldtset.Tables[13]).ToList();
                                }

                                if (ldtset.Tables[14] != null && ldtset.Tables[14].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationCharactorDeclarationComments = blBase.GetList<busCitizenshipApplicationCharactorDeclarationComments>(ldtset.Tables[14]).FirstOrDefault();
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
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails = blBase.GetList<busCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails>(ldtset.Tables[17]).FirstOrDefault();


                                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase.current_residential_address_id > 0)
                                    {
                                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientResidentialAddress = OpenAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase.current_residential_address_id);
                                    }
                                    else
                                    {
                                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientResidentialAddress = new entAddress();
                                    }

                                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase.current_postal_address_id > 0)
                                    {
                                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientPostalAddress = OpenAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase.current_postal_address_id);
                                    }
                                    else
                                    {
                                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientPostalAddress = new entAddress();
                                    }



                                    string[] values = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase.relationship_of_fiji_citizenship_proof_type_value.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

                                    entConfigValue lentConfigValue = new entConfigValue();
                                    List<string> strings = new List<string>();

                                    // Iterate over each value
                                    foreach (string value in values)
                                    {
                                        lentConfigValue = new entConfigValue();
                                        lentConfigValue = AdminWrapper.GetConfigValueByConfigIdandConfigConst(7002, value);

                                        if (lentConfigValue != null)
                                        {
                                            string description = lentConfigValue.ConfigConstDescription;
                                            strings.Add(description);


                                        }
                                    }
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase.relationship_of_fiji_citizenship_proof_type_description = string.Join(", ", strings);

                                }

                                if (ldtset.Tables[18] != null && ldtset.Tables[18].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail = blBase.GetList<busCitizenshipApplicationAssistingPersonDetail>(ldtset.Tables[18]).FirstOrDefault();

                                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.idoBase.bussiness_address_id > 0)
                                    {
                                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ientbussinessAddress = OpenAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.idoBase.bussiness_address_id);
                                    }
                                }

                                if (ldtset.Tables[19] != null && ldtset.Tables[19].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation = blBase.GetList<busCitizenshipApplicationAuthorizedRecipientsInformation>(ldtset.Tables[19]).FirstOrDefault();

                                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.idoBase.address_of_correspondence_id > 0)
                                    {
                                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientbussinessAddress = OpenAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.idoBase.address_of_correspondence_id);
                                    }
                                    else
                                    {
                                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientbussinessAddress = new entAddress();
                                    }

                                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.idoBase.business_or_residential_address_id > 0)
                                    {
                                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress = OpenAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.idoBase.business_or_residential_address_id);
                                    }
                                    else
                                    {
                                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress = new entAddress();
                                    } 
                                }

                                if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail = blBase.GetList<busCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail>(ldtset.Tables[20]).FirstOrDefault();

                                }

                                if (ldtset.Tables[21] != null && ldtset.Tables[21].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails = blBase.GetList<busCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails>(ldtset.Tables[21]).FirstOrDefault();

                                }


                                if (ldtset.Tables[22] != null && ldtset.Tables[22].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails = blBase.GetList<busCitizenshipApplicationPrimaryApplicantReferenceDetails>(ldtset.Tables[22]).FirstOrDefault();
                                }

                                if (ldtset.Tables[23] != null && ldtset.Tables[23].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails = blBase.GetList<busCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails>(ldtset.Tables[23]).FirstOrDefault();
                                }

                                if (ldtset.Tables[24] != null && ldtset.Tables[24].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization = blBase.GetList<busCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization>(ldtset.Tables[24]).FirstOrDefault();

                                }

                                if (ldtset.Tables[25] != null && ldtset.Tables[25].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = blBase.GetList<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>(ldtset.Tables[25]).ToList();

                                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null && ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.Count > 0)
                                    {
                                        foreach (var obj in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
                                        {
                                            if (obj.idoBase.residential_address_id > 0)
                                            {

                                                obj.ientResidentialAddress = OpenAddress(obj.idoBase.residential_address_id);
                                            }
                                        }
                                    }
                                }


                                if (ldtset.Tables[26] != null && ldtset.Tables[26].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = blBase.GetList<busCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails>(ldtset.Tables[26]).ToList();
                                }


                                if (ldtset.Tables[27] != null && ldtset.Tables[27].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantLanguageDetails = blBase.GetList<busCitizenshipApplicationPrimaryApplicantLanguageDetails>(ldtset.Tables[27]).ToList();
                                }


                                if (ldtset.Tables[28] != null && ldtset.Tables[28].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = blBase.GetList<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>(ldtset.Tables[28]).ToList();

                                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears != null && ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.Count > 0)
                                    {
                                        foreach (var obj in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears)
                                        {
                                            if (obj.idoBase.address_id > 0)
                                            {

                                                obj.ientResidentialAddress = OpenAddress(obj.idoBase.address_id);
                                            }
                                        }
                                    }
                                }


                                if (ldtset.Tables[29] != null && ldtset.Tables[29].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments = blBase.GetList<busCitizenshipApplicationDocuments>(ldtset.Tables[29]).FirstOrDefault();

                                }

                                if (ldtset.Tables[30] != null && ldtset.Tables[30].Rows.Count > 0)
                                {
                                    List<busCitizenshipApplicationDocumentDetail> lstApplicationDocDetaill = new List<busCitizenshipApplicationDocumentDetail>();
                                    lstApplicationDocDetaill = blBase.GetList<busCitizenshipApplicationDocumentDetail>(ldtset.Tables[30]).ToList();

                                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments != null && lstApplicationDocDetaill != null)
                                    {
                                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail = lstApplicationDocDetaill
                                            .Where(x => x.idoBase.citizenship_application_document_id == ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail)
                                        {
                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }
                                    }
                                }

                                if (ldtset.Tables[32] != null && ldtset.Tables[32].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusOfflinePaymentTransaction = blBase.GetList<busOfflinePaymentTransaction>(ldtset.Tables[32]).FirstOrDefault();
                                }

                                if (ldtset.Tables[31] != null && ldtset.Tables[31].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason = blBase.GetList<busPermitApplicationRecommendationRejectReason>(ldtset.Tables[31]).ToList();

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

                                if (ldtset.Tables[33] != null && ldtset.Tables[33].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicantLoosePossessionOfCertificateDetails = blBase.GetList<busCitizenshipApplicantLoosePossessionOfCertificateDetails>(ldtset.Tables[33]).FirstOrDefault();
                                }

                                if (ldtset.Tables[34] != null && ldtset.Tables[34].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails = blBase.GetList<busCitizenshipApplicationPrimaryCitizenshipCollectionDetails>(ldtset.Tables[34]).FirstOrDefault();
                                }

                                if (ldtset.Tables[35] != null && ldtset.Tables[35].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantRenunciationDetails = blBase.GetList<busCitizenshipApplicationPrimaryApplicantRenunciationDetails>(ldtset.Tables[35]).FirstOrDefault();
                                }

                                List<busCitizenshipApplicationDocuments> lstApplicationGuardianDoc = new List<busCitizenshipApplicationDocuments>();

                                if (ldtset.Tables[36] != null && ldtset.Tables[36].Rows.Count > 0)
                                {
                                    lstApplicationGuardianDoc = blBase.GetList<busCitizenshipApplicationDocuments>(ldtset.Tables[36]).ToList();
                                }

                                if (ldtset.Tables[37] != null && ldtset.Tables[37].Rows.Count > 0)
                                {
                                    List<busCitizenshipApplicationDocumentDetail> lstApplicationGuardianDocDetaill = new List<busCitizenshipApplicationDocumentDetail>();
                                    lstApplicationGuardianDocDetaill = blBase.GetList<busCitizenshipApplicationDocumentDetail>(ldtset.Tables[37]).ToList();

                                    if (lstApplicationGuardianDocDetaill != null)
                                    {
                                        if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null &&
                                            ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.Count > 0)
                                        {
                                            foreach (var obj in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
                                            {

                                                obj.ilstbusCitizenshipApplicationDocuments = lstApplicationGuardianDoc.Where(x => x.idoBase.document_for_source_id == obj.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id).ToList();

                                                foreach (var documents in obj.ilstbusCitizenshipApplicationDocuments)
                                                {
                                                    documents.ilstbusCitizenshipApplicationDocumentDetail = lstApplicationGuardianDocDetaill
                                                        .Where(x => x.idoBase.citizenship_application_document_id == documents.idoBase.citizenship_application_document_id
                                                        && documents.idoBase.document_for_source_id == obj.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id).ToList();

                                                    foreach (var docDetail in documents.ilstbusCitizenshipApplicationDocumentDetail)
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


                                List<busCitizenshipApplicationDocuments> lstApplicationAuthorDoc = new List<busCitizenshipApplicationDocuments>();

                                if (ldtset.Tables[38] != null && ldtset.Tables[38].Rows.Count > 0)
                                {
                                    lstApplicationAuthorDoc = blBase.GetList<busCitizenshipApplicationDocuments>(ldtset.Tables[38]).ToList();
                                }

                                if (ldtset.Tables[39] != null && ldtset.Tables[39].Rows.Count > 0)
                                {
                                    List<busCitizenshipApplicationDocumentDetail> lstApplicationAuthorDocDetaill = new List<busCitizenshipApplicationDocumentDetail>();
                                    lstApplicationAuthorDocDetaill = blBase.GetList<busCitizenshipApplicationDocumentDetail>(ldtset.Tables[39]).ToList();

                                    if (lstApplicationAuthorDocDetaill != null)
                                    {
                                        if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails != null)
                                        {


                                            ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.ilstbusCitizenshipApplicationDocuments =
                                                lstApplicationAuthorDoc.Where(x => x.idoBase.document_for_source_id == ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.idoBase.citizenship_application_primary_citizenship_collection_details_id).ToList();

                                            foreach (var documents in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.ilstbusCitizenshipApplicationDocuments)
                                            {
                                                documents.ilstbusCitizenshipApplicationDocumentDetail = lstApplicationAuthorDocDetaill
                                                    .Where(x => x.idoBase.citizenship_application_document_id == documents.idoBase.citizenship_application_document_id
                                                    && documents.idoBase.document_for_source_id == ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.idoBase.citizenship_application_primary_citizenship_collection_details_id).ToList();

                                                foreach (var docDetail in documents.ilstbusCitizenshipApplicationDocumentDetail)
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

                                List<busCitizenshipApplicationDocuments> lstApplicationAssitingDocumentDoc = new List<busCitizenshipApplicationDocuments>();

                                if (ldtset.Tables[40] != null && ldtset.Tables[40].Rows.Count > 0)
                                {
                                    lstApplicationAssitingDocumentDoc = blBase.GetList<busCitizenshipApplicationDocuments>(ldtset.Tables[40]).ToList();
                                }

                                if (ldtset.Tables[41] != null && ldtset.Tables[41].Rows.Count > 0)
                                {
                                    List<busCitizenshipApplicationDocumentDetail> lstApplicationAuthorDocDetaill = new List<busCitizenshipApplicationDocumentDetail>();
                                    lstApplicationAuthorDocDetaill = blBase.GetList<busCitizenshipApplicationDocumentDetail>(ldtset.Tables[41]).ToList();

                                    if (lstApplicationAuthorDocDetaill != null)
                                    {
                                        if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail != null)
                                        {


                                            ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ilstbusCitizenshipApplicationDocuments =
                                                lstApplicationAssitingDocumentDoc.Where(x => x.idoBase.document_for_source_id == ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.idoBase.citizenship_application_assisting_person_detail_id).ToList();

                                            foreach (var documents in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ilstbusCitizenshipApplicationDocuments)
                                            {
                                                documents.ilstbusCitizenshipApplicationDocumentDetail = lstApplicationAuthorDocDetaill
                                                    .Where(x => x.idoBase.citizenship_application_document_id == documents.idoBase.citizenship_application_document_id
                                                    && documents.idoBase.document_for_source_id == ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.idoBase.citizenship_application_assisting_person_detail_id).ToList();

                                                foreach (var docDetail in documents.ilstbusCitizenshipApplicationDocumentDetail)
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



                                List<busCitizenshipApplicationDocuments> lstApplicationReferenceDoc = new List<busCitizenshipApplicationDocuments>();

                                if (ldtset.Tables[42] != null && ldtset.Tables[42].Rows.Count > 0)
                                {
                                    lstApplicationReferenceDoc = blBase.GetList<busCitizenshipApplicationDocuments>(ldtset.Tables[42]).ToList();
                                }

                                if (ldtset.Tables[43] != null && ldtset.Tables[43].Rows.Count > 0)
                                {
                                    List<busCitizenshipApplicationDocumentDetail> lstApplicationReferenceDocDetaill = new List<busCitizenshipApplicationDocumentDetail>();
                                    lstApplicationReferenceDocDetaill = blBase.GetList<busCitizenshipApplicationDocumentDetail>(ldtset.Tables[43]).ToList();

                                    if (lstApplicationReferenceDocDetaill != null)
                                    {
                                        if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails != null)
                                        {


                                            ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.ilstbusCitizenshipApplicationDocuments =
                                                lstApplicationReferenceDoc.Where(x => x.idoBase.document_for_source_id == ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.idoBase.citizenship_application_primary_applicant_reference_details_id).ToList();

                                            foreach (var documents in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.ilstbusCitizenshipApplicationDocuments)
                                            {
                                                documents.ilstbusCitizenshipApplicationDocumentDetail = lstApplicationReferenceDocDetaill
                                                    .Where(x => x.idoBase.citizenship_application_document_id == documents.idoBase.citizenship_application_document_id
                                                    && documents.idoBase.document_for_source_id == ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.idoBase.citizenship_application_primary_applicant_reference_details_id).ToList();

                                                foreach (var docDetail in documents.ilstbusCitizenshipApplicationDocumentDetail)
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

                                if (ldtset.Tables[44] != null && ldtset.Tables[44].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration = blBase.GetList<busCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration>(ldtset.Tables[44]).FirstOrDefault();

                                }
                            }
                        }
                        CheckPermitStatusValue();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SubmitCitizenshipApplication()
        {
            if (ibusPermitApplication.userInfo == null)
                ibusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
            if (ibusPermitApplication.errorMsgList == null)
                ibusPermitApplication.errorMsgList = new List<uMessage>();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    if(ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.Naturalization)
                    {
                        var errorMessage = AdminWrapper.GetMessageBasedOnMessageNo(3590);
                        var umsg = new uMessage
                        {
                            errorMsg = errorMessage,
                            errorMsgType = messageType.Error
                        };
                        ibusPermitApplication.errorMsgList.Add(umsg);
                    }
                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplication.RenunciationofCitizenshipofFiji)
                        {
                            InitiateWorkflow();
                            SendEmailForSucessfullSubmissionWithoutPayment();
                        }
                        else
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
                CC_EMAIL = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.email_id;

                CC_EMAIL2 = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.idoBase.email_id;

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


                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(PrimaryContactMail, paramerters, EmailTemplatesConstants.CitizenshipApplicationSubmittedMail, ibusPermitApplication.userInfo, null, CC_EMAIL);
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


        public void SendEmailForSucessfullSubmissionWithoutPayment()
        {
            try
            {
                string PrimaryContactMail = "";

                busIndividualUser lbusIndividualUser = new busIndividualUser();


                string ccmailids = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.email_id;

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


                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(PrimaryContactMail, paramerters, EmailTemplatesConstants.CitizenshipSubmissionwithoutPaymentMail, ibusPermitApplication.userInfo, null, ccmailids);
                    InsertPermitApplicationEmailHistory(lcdoCommunicationTracking, ibusPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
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
        private void LoadandSaveApplicationFees()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    string Is_qualified = "N";
                    //CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);
                    string permit_type = string.Empty;
                    if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.ChildoftheFijiCitizenBelow18Years && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                    {
                        permit_type = PermitApplicationConstants.PermitApplicationType.ChildofaFijiCitizenbornoutsideFijiAbove18;
                    }
                    else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.AdoptedForeignChildofaFijiCitizen && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                    {
                        permit_type = PermitApplicationConstants.PermitApplicationType.AdoptedForeignChildofaFijiCitizenAbove18;
                    }
                    else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.AChildofwhoseParentsbecomeaFijiCitizen && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                    {
                        permit_type = PermitApplicationConstants.PermitApplicationType.AChildofwhoseParentsbecomeaFijiCitizenAbove18;
                    }
                    else
                    {
                        permit_type = ibusPermitApplication.idoBase.permit_type_value;
                    }




                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllFeesBasedOnReferenceTypefromMaster",
                        new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID" },
                      new object[] { permit_type, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id,});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ilstbusCitizenshipApplicationFees = new List<busCitizenshipApplicationFees>();

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busCitizenshipApplicationFees lbusCitizenshipApplicationFees = new busCitizenshipApplicationFees();

                                lbusCitizenshipApplicationFees.idoBase.citizenship_application_id = ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.fee_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.total_fee = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }

                                blCitizenshipApplicationFees lblCitizenshipApplicationFees = new blCitizenshipApplicationFees(lbusCitizenshipApplicationFees);
                                lblCitizenshipApplicationFees.SaveCitizenshipApplicationFees();

                                ibusPermitApplication.ibusCitizenshipApplication.ilstbusCitizenshipApplicationFees.Add(lbusCitizenshipApplicationFees);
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
                string fullname = aibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.given_names + ' ' + aibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.surname;
                lststring.Add(fullname);
                lststring.Add(ibusPermitApplication.idoBase.permit_application_no);
                lststring.Add(individual_User_Name);
                lststring.Add(ibusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                lststring.Add(fullname);
                lststring.Add(aibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.passport_number);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return lststring;
        }



        public void SaveCitizenshipApplicationParentsHoldingFijiCitizenshipDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id > 0 &&
                   ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientResidentialAddress != null &&
                   ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientPostalAddress != null)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientResidentialAddress);
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientPostalAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientPostalAddress);



                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase.current_residential_address_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientResidentialAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientPostalAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase.current_postal_address_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientPostalAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.ientPostalAddress = new Master.Entity.entAddress();
                    }
                }



                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.errorMsgList.Count == 0)
                {
                    blCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails LblCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails = new blCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails);
                    LblCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.SaveCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        public void SaveCitizenshipApplicationAssistingPersonDetail()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.errorMsgList.Count == 0)
                {

                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;


                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ientbussinessAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ientbussinessAddress);


                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ientbussinessAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.idoBase.bussiness_address_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ientbussinessAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ientbussinessAddress = new Master.Entity.entAddress();
                    }


                    blCitizenshipApplicationAssistingPersonDetail lblCitizenshipApplicationAssistingPersonDetail = new blCitizenshipApplicationAssistingPersonDetail(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail);
                    lblCitizenshipApplicationAssistingPersonDetail.SaveCitizenshipApplicationAssistingPersonDetail();


                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ilstbusCitizenshipApplicationDocuments != null && ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ilstbusCitizenshipApplicationDocuments.Count > 0)
                    {
                        foreach (var document in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.ilstbusCitizenshipApplicationDocuments)
                        {
                            if (!string.IsNullOrWhiteSpace(document.idoBase.document_type_value))
                            {
                                document.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                                document.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_assist_value;
                                document.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                                document.idoBase.document_for_source_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.idoBase.citizenship_application_assisting_person_detail_id;

                                blCitizenshipApplicationDocuments lblCitizenshipApplicationDocuments = new blCitizenshipApplicationDocuments(document);
                                lblCitizenshipApplicationDocuments.SaveCitizenshipApplicationDocuments();
                            }
                        }

                    }

                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        blCitizenshipApplicationPrimaryApplicantDetail lblCitizenshipApplicationPrimaryApplicantDetail = new blCitizenshipApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail);
                        lblCitizenshipApplicationPrimaryApplicantDetail.SaveCitizenshipApplicationPrimaryApplicantDetail();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        public void SaveCitizenshipApplicationAuthorizedRecipientsInformation()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.errorMsgList == null || ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.errorMsgList.Count == 0)
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientbussinessAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientbussinessAddress);
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress);

                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientbussinessAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.idoBase.address_of_correspondence_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientbussinessAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientbussinessAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.idoBase.business_or_residential_address_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation.ientBusinessorResidentialAddress = new Master.Entity.entAddress();
                    }
                    blCitizenshipApplicationAuthorizedRecipientsInformation lblCitizenshipApplicationAuthorizedRecipientsInformation = new blCitizenshipApplicationAuthorizedRecipientsInformation(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAuthorizedRecipientsInformation);
                    lblCitizenshipApplicationAuthorizedRecipientsInformation.SaveCitizenshipApplicationAuthorizedRecipientsInformation();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public entCitizenshipApplicationDocumentsList LoadDocumentBasedonReferenceType(long citizenship_application_id)
        {
            entCitizenshipApplicationDocumentsList lentCitizenshipApplicationDocumentsList = new entCitizenshipApplicationDocumentsList();
            lentCitizenshipApplicationDocumentsList.PlstentCitizenshipApplicationDocuments.Clear();
            try
            {
                List<busCitizenshipApplicationDocuments> lstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();

                if (citizenship_application_id > 0)
                {
                    lstbusCitizenshipApplicationDocuments = LoadbusDocumentBasedonReferenceType(citizenship_application_id);
                    if (lstbusCitizenshipApplicationDocuments != null && lstbusCitizenshipApplicationDocuments.Count > 0)
                    {
                        entDDL lentDDL = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);
                        foreach (var obj in lstbusCitizenshipApplicationDocuments)
                        {
                            obj.ientDDLClass = lentDDL.Value.Where(x => x.Constant == obj.idoBase.document_type_value).FirstOrDefault();
                            lentCitizenshipApplicationDocumentsList.PlstentCitizenshipApplicationDocuments.Add(obj.GetProto());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentCitizenshipApplicationDocumentsList;
        }


        public List<busCitizenshipApplicationDocuments> LoadbusDocumentBasedonReferenceType(long study_permit_application_id)
        {
            List<busCitizenshipApplicationDocuments> lstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
            try
            {
                long sourceid = 0;
                string sourcetype = string.Empty;
                if (study_permit_application_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        sourceid = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_guardian)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_family_member)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase.exemption_application_primary_applicant_family_member_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_assist_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationAssistingPersonDetail.idoBase.citizenship_application_assisting_person_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_Authorized_Person)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryCitizenshipCollectionDetails.idoBase.citizenship_application_primary_citizenship_collection_details_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_Reference_details)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.idoBase.citizenship_application_primary_applicant_reference_details_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }


                    lstbusCitizenshipApplicationDocuments = LoadCitizenshipApplicationDocument(study_permit_application_id, sourceid, sourcetype);

                }
                LoadDocumentfromMasterConfig(lstbusCitizenshipApplicationDocuments);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusCitizenshipApplicationDocuments;
        }

        private bool CheckTheDocumentAlreadyExists(List<busCitizenshipApplicationDocuments> lstbusCitizenshipApplicationDocuments, string? documentTypeValue, string? mandatory)
        {
            bool Result = false;
            if (lstbusCitizenshipApplicationDocuments != null && lstbusCitizenshipApplicationDocuments.Count > 0)
            {
                busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = lstbusCitizenshipApplicationDocuments.Where(x => x.
                idoBase.document_type_value == documentTypeValue).FirstOrDefault();

                if (lbusCitizenshipApplicationDocuments != null)
                {
                    lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = mandatory;
                    //lbusCitizenshipApplicationDocuments = ValidateCitizenshipDocument(lbusCitizenshipApplicationDocuments);
                    Result = true;
                }

            }
            return Result;
        }

        private void LoadDocumentfromMasterConfig(List<busCitizenshipApplicationDocuments> lstbusCitizenshipApplicationDocuments)
        {
            try
            {
                string Is_qualified = "N";
                string reference_type = string.Empty;
                string permit_type = string.Empty;
                if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.ChildoftheFijiCitizenBelow18Years && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                {
                    permit_type = PermitApplicationConstants.PermitApplicationType.ChildofaFijiCitizenbornoutsideFijiAbove18;
                }
                else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.AdoptedForeignChildofaFijiCitizen && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                {
                    permit_type = PermitApplicationConstants.PermitApplicationType.AdoptedForeignChildofaFijiCitizenAbove18;
                }
                else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.AChildofwhoseParentsbecomeaFijiCitizen && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                {
                    permit_type = PermitApplicationConstants.PermitApplicationType.AChildofwhoseParentsbecomeaFijiCitizenAbove18;
                }
                else
                {
                    permit_type = ibusPermitApplication.idoBase.permit_type_value;
                }


                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@STR_DOB" },
                 new object[] { ibusPermitApplication.idoBase.Reference_Type, permit_type, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "", ibusPermitApplication.idoBase.ReferenceDOB });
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
                            if (!CheckTheDocumentAlreadyExists(lstbusCitizenshipApplicationDocuments, DocumentTypeValue, Mandatory))
                            {
                                busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
                                lbusCitizenshipApplicationDocuments.idoBase.citizenship_application_id = ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id;
                                lbusCitizenshipApplicationDocuments.idoBase.document_for_value = ibusPermitApplication.idoBase.Reference_Type;

                                if (!string.IsNullOrEmpty(DocumentTypeValue))
                                {
                                    lbusCitizenshipApplicationDocuments.idoBase.document_type_value = DocumentTypeValue;
                                }
                                if (lDataRow["DOCUMENT_TYPE"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationDocuments.idoBase.document_type_description = lDataRow["DOCUMENT_TYPE"].ToString();

                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }

                                //lbusStudyPermitApplicationDocuments = ValidateStudyPermitDocument(lbusStudyPermitApplicationDocuments);

                                lbusCitizenshipApplicationDocuments = ValidateCitizenshipDocument(lbusCitizenshipApplicationDocuments);

                                lstbusCitizenshipApplicationDocuments.Add(lbusCitizenshipApplicationDocuments);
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


        public busCitizenshipApplicationDocuments ValidateCitizenshipDocument(busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments)
        {
            try
            {
                if (lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "PLOYT")
                {
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicantLoosePossessionOfCertificateDetails.idoBase.type_of_certificate_loose_value == "STOLE")
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {

                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "STADF")
                {
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicantLoosePossessionOfCertificateDetails.idoBase.type_of_certificate_loose_value == "LOST")
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {

                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "CRADO")
                {
                    lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                }

                if (lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "PRFKN")
                {
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase.is_any_other_name == "Y")
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "CRPMG")
                {
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.idoBase.relationship_of_fiji_citizenship_value == "STPRT")
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "PFRTH")
                {
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.is_above_21 == "Y")
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "CRTPI")
                {
                    if (ibusPermitApplication.idoBase.permit_type_value == "NATUR")
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "REFE1" || lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "REFE2")
                {
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.idoBase.are_you_a_commonwealth_citizen == "Y")
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "REFE3")
                {
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationPrimaryApplicantReferenceDetails.idoBase.are_you_a_commonwealth_citizen == "N")
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "UFOTH")
                {
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.is_any_other_name == "Y")
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }


                if (lbusCitizenshipApplicationDocuments.idoBase.document_type_value == "PRVUS")
                {
                    if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.are_u_hoild_valid_permit == "Y")
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "Y";
                    }
                    else
                    {
                        lbusCitizenshipApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusCitizenshipApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusCitizenshipApplicationDocuments;
        }

        private List<busCitizenshipApplicationDocuments> LoadCitizenshipApplicationDocument(long study_permit_application_id, long sourceid, string sourcetype)
        {
            List<busCitizenshipApplicationDocuments> lstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
            try
            {

                DataSet ldtset = dlBase.SelectSP("APP_SP_citizenship_LoadDocumentsAndChild_New", new string[] { "@CITIZENSHIP_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { study_permit_application_id, sourceid, sourcetype });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusCitizenshipApplicationDocuments = blBase.GetList<busCitizenshipApplicationDocuments>(ldtset.Tables[0]).ToList();


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busCitizenshipApplicationDocumentDetail> lstbusCitizenshipApplicationDocumentDetail = blBase.GetList<busCitizenshipApplicationDocumentDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusCitizenshipApplicationDocumentDetail != null && lstbusCitizenshipApplicationDocumentDetail.Count > 0)
                        {
                            if (lstbusCitizenshipApplicationDocumentDetail != null && lstbusCitizenshipApplicationDocumentDetail.Count > 0)
                            {
                                foreach (busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments in lstbusCitizenshipApplicationDocuments)
                                {
                                    List<busCitizenshipApplicationDocumentDetail> llsbusCitizenshipApplicationDocumentDetail = lstbusCitizenshipApplicationDocumentDetail.Where(documnetid => documnetid.idoBase.citizenship_application_document_id == lbusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id).ToList();


                                    if (llsbusCitizenshipApplicationDocumentDetail != null && llsbusCitizenshipApplicationDocumentDetail.Count > 0)
                                    {
                                        lbusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail = llsbusCitizenshipApplicationDocumentDetail;


                                        foreach (busCitizenshipApplicationDocumentDetail lbusCitizenshipApplicationDocumentDetail in lbusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail)
                                        {
                                            lbusCitizenshipApplicationDocumentDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusCitizenshipApplicationDocumentDetail.idoBase.document_file_id);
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
            return lstbusCitizenshipApplicationDocuments;
        }

        public entCitizenshipApplicationDeclarationList LoadApplicationDeclarationBasedonReferenceType()
        {
            entCitizenshipApplicationDeclarationList lstentCitizenshipApplicationDeclarationList = new entCitizenshipApplicationDeclarationList();
            List<busCitizenshipApplicationDeclaration> lstbusCitizenshipApplicationDeclaration = new List<busCitizenshipApplicationDeclaration>();
            try
            {
                if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                {
                    if (ibusPermitApplication.ibusCitizenshipApplication != null &&
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail != null
                        && ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase != null &&
                        ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id > 0)
                    {
                        lstbusCitizenshipApplicationDeclaration = dlBase.Select<busCitizenshipApplicationDeclaration>(
                                    new string[] { "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                    new object[] { ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id, ibusPermitApplication.idoBase.Reference_Type }).ToList();

                    }
                }
                if (lstbusCitizenshipApplicationDeclaration == null || lstbusCitizenshipApplicationDeclaration.Count == 0)
                {
                    string Is_qualified = "N";
                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllApplicationDeclarationBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                       new object[] { ibusPermitApplication.idoBase.Reference_Type,ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified,
                           ibusPermitApplication.idoBase.permit_type_value });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            List<busMasterApplicationDeclaration> lstbusMasterApplicationDeclaration = blBase.GetList<busMasterApplicationDeclaration>(ldtset.Tables[0]).ToList();


                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busCitizenshipApplicationDeclaration lbusCitizenshipApplicationDeclaration = new busCitizenshipApplicationDeclaration();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationDeclaration.idoBase.permit_master_application_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusCitizenshipApplicationDeclaration.Add(lbusCitizenshipApplicationDeclaration);
                            }

                        }
                    }
                }

                if (lstbusCitizenshipApplicationDeclaration != null && lstbusCitizenshipApplicationDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusCitizenshipApplicationDeclaration)
                    {
                        lstentCitizenshipApplicationDeclarationList.LstentCitizenshipApplicationDeclaration.Add(obj.GetProto());
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstentCitizenshipApplicationDeclarationList;
        }

        public entCitizenshipApplicationCharactorDeclarationlist LoadStudyPermitCharactorDeclarationBasedonReferenceType()
        {
            long sourceid = 0;
            string sourcetype = string.Empty;
            entCitizenshipApplicationCharactorDeclarationlist lstentCitizenshipApplicationCharactorDeclarationlist = new entCitizenshipApplicationCharactorDeclarationlist();
            List<busCitizenshipApplicationCharactorDeclaration> lstbusCitizenshipApplicationCharactorDeclaration = new List<busCitizenshipApplicationCharactorDeclaration>();
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication != null && ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail != null &&
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase != null &&
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        //primary_Applicant_Id = 0;
                        //sourceid = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ib.idoBase.visitors_visa_application_primary_applicant_dependents_detail_id;
                        //sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.idoBase.permit_application_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }



                    lstbusCitizenshipApplicationCharactorDeclaration = dlBase.Select<busCitizenshipApplicationCharactorDeclaration>(
                                new string[] { "DECLARATION_SOURCE_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                new object[] { sourceid, sourcetype }).ToList();
                }

                if (lstbusCitizenshipApplicationCharactorDeclaration == null || lstbusCitizenshipApplicationCharactorDeclaration.Count == 0)
                {
                    string Is_qualified = "N";

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllCharactorDeclarationBasedOnReferenceTypefromMaster", new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, "NEW", "REGLR", Is_qualified, ibusPermitApplication.idoBase.permit_type_value });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {

                            if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                                {
                                    busCitizenshipApplicationCharactorDeclaration lbusCitizenshipApplicationCharactorDeclaration = new busCitizenshipApplicationCharactorDeclaration();

                                    if (lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"] != DBNull.Value)
                                    {
                                        lbusCitizenshipApplicationCharactorDeclaration.idoBase.permit_master_character_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"].ToString());
                                    }
                                    if (lDataRow["DECLARATION"] != DBNull.Value)
                                    {
                                        lbusCitizenshipApplicationCharactorDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                    }
                                    if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                    {
                                        lbusCitizenshipApplicationCharactorDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                    }
                                    lstbusCitizenshipApplicationCharactorDeclaration.Add(lbusCitizenshipApplicationCharactorDeclaration);
                                }
                            }
                        }
                    }
                }


                if (lstbusCitizenshipApplicationCharactorDeclaration != null && lstbusCitizenshipApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusCitizenshipApplicationCharactorDeclaration)
                    {
                        lstentCitizenshipApplicationCharactorDeclarationlist.LstentCitizenshipApplicationCharactorDeclaration.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstentCitizenshipApplicationCharactorDeclarationlist;
        }

        public void SaveApplicationDeclaration()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationDeclaration != null && ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationDeclaration.Count > 0)
                {
                    foreach (busCitizenshipApplicationDeclaration lbusCitizenshipApplicationDeclaration in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationDeclaration)
                    {
                        lbusCitizenshipApplicationDeclaration.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;
                        lbusCitizenshipApplicationDeclaration.idoBase.declaration_for_value = ibusPermitApplication.idoBase.Reference_Type;

                        blCitizenshipApplicationDeclaration lblCitizenshipApplicationDeclaration = new blCitizenshipApplicationDeclaration(lbusCitizenshipApplicationDeclaration);
                        lblCitizenshipApplicationDeclaration.SaveApplicationDeclaration();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveCharactorDeclarationWithComments()
        {
            try
            {
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationCharactorDeclaration != null && ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (busCitizenshipApplicationCharactorDeclaration lbusCitizenshipApplicationCharactorDeclaration in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationCharactorDeclaration)
                    {
                        lbusCitizenshipApplicationCharactorDeclaration.idoBase.declaration_source_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;
                        lbusCitizenshipApplicationCharactorDeclaration.idoBase.declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;

                        blCitizenshipApplicationCharactorDeclaration lblCitizenshipApplicationCharactorDeclaration = new blCitizenshipApplicationCharactorDeclaration(lbusCitizenshipApplicationCharactorDeclaration);
                        lblCitizenshipApplicationCharactorDeclaration.SaveCharacterDeclaration();
                    }
                }


                //Character Declaration Comments
                if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationCharactorDeclarationComments != null && !string.IsNullOrWhiteSpace(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationCharactorDeclarationComments.idoBase.comments))
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationCharactorDeclarationComments.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;
                    blCitizenshipApplicationCharactorDeclarationComments lblCitizenshipApplicationCharactorDeclarationComments = new blCitizenshipApplicationCharactorDeclarationComments(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationCharactorDeclarationComments);
                    lblCitizenshipApplicationCharactorDeclarationComments.SaveDeclarationComment();
                }
                else
                {
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationCharactorDeclarationComments.idoBase.citizenship_application_primary_applicant_detail_id = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.citizenship_application_primary_applicant_detail_id;
                    blCitizenshipApplicationCharactorDeclarationComments lblCitizenshipApplicationCharactorDeclarationComments = new blCitizenshipApplicationCharactorDeclarationComments(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ibusCitizenshipApplicationCharactorDeclarationComments);
                    lblCitizenshipApplicationCharactorDeclarationComments.DeleteApplicationCharactorDeclarationComments();
                }


                blCitizenshipApplicationPrimaryApplicantDetail lblCitizenshipApplicationPrimaryApplicantDetail = new blCitizenshipApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail);
                lblCitizenshipApplicationPrimaryApplicantDetail.SaveCitizenshipApplicationPrimaryApplicantDetail();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public busPermitApplication LoadPermitApplicationBycitizenshipApplicationId(long studyPermitApplicationId)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                string query = "select per.* from APP_PERMIT_APPLICATION per with(nolock) join APP_CITIZENSHIP_APPLICATION wrk \r\nwith(nolock)on wrk.PERMIT_APPLICATION_ID=per.PERMIT_APPLICATION_ID where CITIZENSHIP_APPLICATION_ID=@CITIZENSHIP_APPLICATION_ID";

                lbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "@CITIZENSHIP_APPLICATION_ID" }, new object[] { studyPermitApplicationId }).FirstOrDefault();
            }

            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusPermitApplication;
        }

        public entCitizenshipApplicationDocumentsList LoadDocumentBasedonReferenceTypeAfterDelete(long studyPermitApplicationId, long sourceId, string sourceValue)
        {
            entCitizenshipApplicationDocumentsList lstentCitizenshipApplicationDocumentsList = new entCitizenshipApplicationDocumentsList();
            List<busCitizenshipApplicationDocuments> lstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (studyPermitApplicationId > 0)
                {
                    lstbusCitizenshipApplicationDocuments = LoadCitizenshipApplicationDocument(studyPermitApplicationId, sourceId, sourceValue);
                }
                ibusPermitApplication.idoBase.Reference_Type = sourceValue;
                LoadDocumentfromMasterConfig(lstbusCitizenshipApplicationDocuments);

                if (lstbusCitizenshipApplicationDocuments != null && lstbusCitizenshipApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lstbusCitizenshipApplicationDocuments)
                    {
                        lstentCitizenshipApplicationDocumentsList.PlstentCitizenshipApplicationDocuments.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstentCitizenshipApplicationDocumentsList;
        }

        public busCitizenshipApplicationPrimaryApplicantDetail ValidateGuardianInfomation()
        {
            entStringData lentStringData = new entStringData();

            if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();

            try
            {
                List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = LoadDependentDetailBasedonPermitApplicationId();

                ValidateGuardianDetail(ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail;
        }

        private void ValidateGuardianDetail(List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
        {
            if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
            try
            {
                if (ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null && ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.Count > 0)
                {
                    foreach (busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji in ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
                    {

                        ValidateDependentGuardianDocument(lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ValidateDependentGuardianDocument(busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
        {
            if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
            try
            {
                if (lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.ilstbusCitizenshipApplicationDocuments != null && lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.ilstbusCitizenshipApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.ilstbusCitizenshipApplicationDocuments)
                    {


                        if (obj.idoBase.is_mandatory == MasterConstants.YesConst)
                        {
                            if (obj.ilstbusCitizenshipApplicationDocumentDetail == null || obj.ilstbusCitizenshipApplicationDocumentDetail.Count == 0)
                            {
                                string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5505, false);
                                //string errorMsg = "Please add the Document for Guadian - {0}";
                                if (errorMsg.Contains("{0}"))
                                    errorMsg = string.Format(errorMsg,lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.full_name, obj.idoBase.document_type_description);
                                ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                            }
                        }
                    }
                }
                else
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5506, false);
                    //string errorMsg = "Please add the Document for Guadian - {0}";
                    if (errorMsg.Contains("{0}"))
                        errorMsg = string.Format(errorMsg,lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.idoBase.full_name);
                    ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> LoadDependentDetailBasedonPermitApplicationId()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    DataSet ldtset = dlBase.SelectSP("APP_SP_Load_citizenship_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
                             new object[] { ibusPermitApplication.idoBase.permit_application_id });
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        // Document and DocumentDetail
                        List<busCitizenshipApplicationDocuments> lstApplicantionDOc = new List<busCitizenshipApplicationDocuments>();
                        List<busCitizenshipApplicationDocumentDetail> lstApplicationDocDetail = new List<busCitizenshipApplicationDocumentDetail>();

                        // Exemption Application Information
                        if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusCitizenshipApplication = blBase.GetList<busCitizenshipApplication>(ldtset.Tables[4]).FirstOrDefault();
                        }

                        lstApplicantionDOc = LoadPermitApplicationDocument();

                        // Exemption Application Primary Applicant Dependents Detail

                        if (ldtset.Tables[25] != null && ldtset.Tables[25].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = blBase.GetList<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji>(ldtset.Tables[25]).ToList();


                            if (ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji != null &&
                                 ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.Count > 0)
                            {
                                foreach (var Dependent in ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
                                {
                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        foreach (busCitizenshipApplicationDocuments LbusExemptionApplicationDocuments in lstApplicantionDOc)
                                        {
                                            if (LbusExemptionApplicationDocuments.idoBase.document_for_source_id == 0)
                                            {
                                                LbusExemptionApplicationDocuments.idoBase.document_for_source_id = Dependent.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id;
                                                LbusExemptionApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_guardian;
                                            }

                                        }
                                    }

                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        Dependent.ilstbusCitizenshipApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_guardian &&
                                        x.idoBase.document_for_source_id == Dependent.idoBase.citizenship_application_primary_applicant_guardian_details_in_fiji_id
                                        &&
                                        x.idoBase.citizenship_application_id == ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id
                                        ).ToList();
                                        ibusPermitApplication.idoBase.ReferenceDOB = Dependent.idoBase.date_of_birth;
                                        new blCitizenshipApplication(ibusPermitApplication).LoadDocumentfromMasterConfig(Dependent.ilstbusCitizenshipApplicationDocuments);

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
                throw ex;
            }
            return ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.ilstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji;
        }

        public List<busCitizenshipApplicationDocuments> LoadPermitApplicationDocument()
        {
            List<busCitizenshipApplicationDocuments> lstApplicantionDOc = new List<busCitizenshipApplicationDocuments>();

            try
            {
                ibusPermitApplication.idoBase.Reference_Type = PermitApplicationConstants.PermitApplication.document_for_guardian;
                lstApplicantionDOc = new blCitizenshipApplication(ibusPermitApplication).LoadCitizenshipApplicationDocument(ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id,
     0, PermitApplicationConstants.PermitApplication.document_for_guardian);



            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstApplicantionDOc;
        }

        internal void LoadandRecalculateApplicationFees()
        {
            List<busCitizenshipApplicationFees> lstbusCitizenshipApplicationFees = new List<busCitizenshipApplicationFees>();
            List<busCitizenshipApplicationFees> llstbusCitizenshipApplicationFees = new List<busCitizenshipApplicationFees>();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    ibusPermitApplication.ibusCitizenshipApplication = dlBase.Select<busCitizenshipApplication>(
                    new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" },
                    new object[] { ibusPermitApplication.idoBase.permit_application_id }).LastOrDefault();

                    string Is_qualified = "N";
                    //CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);
                    string permit_type = string.Empty;
                    if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.ChildoftheFijiCitizenBelow18Years && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                    {
                        permit_type = PermitApplicationConstants.PermitApplicationType.ChildofaFijiCitizenbornoutsideFijiAbove18;
                    }
                    else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.AdoptedForeignChildofaFijiCitizen && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                    {
                        permit_type = PermitApplicationConstants.PermitApplicationType.AdoptedForeignChildofaFijiCitizenAbove18;
                    }
                    else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.AChildofwhoseParentsbecomeaFijiCitizen && ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_age_type_value == "ABVEG")
                    {
                        permit_type = PermitApplicationConstants.PermitApplicationType.AChildofwhoseParentsbecomeaFijiCitizenAbove18;
                    }
                    else
                    {
                        permit_type = ibusPermitApplication.idoBase.permit_type_value;
                    }
                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllFeesBasedOnReferenceTypefromMaster",
                        new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID" },
                      new object[] { permit_type, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id,});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        llstbusCitizenshipApplicationFees = dlBase.Select<busCitizenshipApplicationFees>(
                          new string[] { "CITIZENSHIP_APPLICATION_ID" }, new string[] { "=" },
                           new object[] { ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id }).ToList();

                        if(llstbusCitizenshipApplicationFees != null && llstbusCitizenshipApplicationFees.Count > 0)
                        {
                            foreach (busCitizenshipApplicationFees lbusWorkPermitApplicationFee in llstbusCitizenshipApplicationFees)
                            {
                                blCitizenshipApplicationFees lblCitizenshipApplicationFees = new blCitizenshipApplicationFees(lbusWorkPermitApplicationFee);
                                lbusWorkPermitApplicationFee.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                lblCitizenshipApplicationFees.DeleteApplicationFees();
                            }
                        }

                        //ibusPermitApplication.ibusResidentPermitApplication.ilstbusResidentPermitApplicationFees = new List<busResidentPermitApplicationFees>();

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busCitizenshipApplicationFees lbusCitizenshipApplicationFees = new busCitizenshipApplicationFees();

                                lbusCitizenshipApplicationFees.idoBase.citizenship_application_id = ibusPermitApplication.ibusCitizenshipApplication.idoBase.citizenship_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.fee_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusCitizenshipApplicationFees.idoBase.total_fee = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                blCitizenshipApplicationFees lblCitizenshipApplicationFees = new blCitizenshipApplicationFees(lbusCitizenshipApplicationFees);
                                lbusCitizenshipApplicationFees.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                 lblCitizenshipApplicationFees.SaveCitizenshipApplicationFees();


                                lstbusCitizenshipApplicationFees.Add(lbusCitizenshipApplicationFees);
                            }
                        }

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        //newly added...s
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
