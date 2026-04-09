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
using ApplicationServiceUtility;
using ApplicationUtility;
using ApplicationObjects;
using ApplicationEntity;
using System.Data;
using Galaxy.DBUtility;
using Galaxy.BaseModules;
using ExternalServiceLogics;
using Master.Entity;
using ITGCommonServiceContract;
using AdminUtility;
using DocumentFormat.OpenXml.Office2016.Excel;
using ITGAdminServiceContract;
using static ApplicationConstants.PermitApplicationConstants;
using DocumentFormat.OpenXml.Bibliography;
using IBMSIntegrationEntity;
using System.Text.RegularExpressions;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplication : blPermitApplication
    {
        public blStudyPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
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


        public void CreateNewStudyPermitApplication()
        {
            try
            {
                ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.pending_submission_status_value;
                ibusPermitApplication.idoBase.applied_date = DateTime.Now;

                ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.ientResearchConductedAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.ientGuardianAddress = new srvMasterServiceUtility().CreateNewAddress();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveStudyPermitApplication()
        {
            try
            {
                blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(ibusPermitApplication);

                if (lblStudyPermitApplication != null)
                {
                    lblStudyPermitApplication.SavePermitApplication();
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
                                SaveStudyPermitPrimaryApplicantAddressDetails();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.ApplicantDependentsDetails:
                            {
                                SaveStudyPermitApplicationPrimaryApplicantDetails();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.institutionDetails:
                            {
                                SavestudyPermitSecondaryInstituteDetails();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.RearchDetails:
                            {
                                SavestudyPermitResearchstudyDetails();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.InternshipDetails:
                            {
                                SavestudyPermitInternshipstudyDetails();
                                break;
                            }

                        case PermitApplicationConstants.StudyPermitSteps.AdditionalDetails:
                            {
                                SaveStudyPermitAdditionalInfo();
                                break;
                            }
                        case PermitApplicationConstants.VisitorsVisaPermitSteps.requiredInfo:
                            {
                                SaveStudyPermitRequiredInfoComments();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.PIDocumentDetails:
                            {
                                SaveStudyPermitPiUpliftDocumentInfo();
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

        private void SaveStudyPermitRequiredInfoComments()
        {
            try
            {
                if (ibusPermitApplication.ibusAppealApplicationRequiredInformation != null && ibusPermitApplication.ibusAppealApplicationRequiredInformation.idoBase != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blAppealApplicationRequiredInformation lblAppealApplicationRequiredInformation = new blAppealApplicationRequiredInformation(ibusPermitApplication.ibusAppealApplicationRequiredInformation);
                    lblAppealApplicationRequiredInformation.Save();

                    if (ibusPermitApplication.ibusAppealApplicationRequiredInformation != null && ibusPermitApplication.ibusAppealApplicationRequiredInformation.idoBase.APPEAL_APPLICATION_REQUIRED_INFORMATION_ID > 0)
                    {
                        if (ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusStudyPermitApplicationDocuments.Count > 0 && ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusStudyPermitApplicationDocuments != null)
                        {
                            foreach (var obj in ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusStudyPermitApplicationDocuments)
                            {
                                blStudyPermitApplicationDocuments lblStudyPermitApplicationDocuments = new blStudyPermitApplicationDocuments(obj);
                                lblStudyPermitApplicationDocuments.SaveStudyPermitApplicationDocuments();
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

        public void SaveStudyPermitAdditionalInfo()
        {
            try
            {
                blStudyPermitApplicationInformation lblStudyPermitApplicationInformation = new blStudyPermitApplicationInformation(ibusPermitApplication.ibusStudyPermitApplication);
                lblStudyPermitApplicationInformation.SaveStudyPermitApplicationApplication();

                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.idoBase != null)
                {

                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value;
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;

                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.idoBase.study_permit_application_id = ibusPermitApplication.ibusStudyPermitApplication.idoBase.study_permit_application_id;

                    blStudyPermitApplicationDocuments lblStudyPermitApplicationDocuments = new blStudyPermitApplicationDocuments(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments);
                    lblStudyPermitApplicationDocuments.SaveStudyPermitApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveStudyPermitPiUpliftDocumentInfo()
        {
            try
            {
                Save();
                if(ibusPermitApplication.idoBase.is_pi_uplift_applied == "Y")
                {
                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments != null && ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.idoBase != null)
                    {

                        ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                        ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value;
                        ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                        ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_PI_uplift;

                        ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                        ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;
                        ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.idoBase.study_permit_application_id = ibusPermitApplication.ibusStudyPermitApplication.idoBase.study_permit_application_id;

                        blStudyPermitApplicationDocuments lblStudyPermitApplicationDocuments = new blStudyPermitApplicationDocuments(ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments);
                        lblStudyPermitApplicationDocuments.SaveStudyPermitApplicationDocuments();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SavestudyPermitInternshipstudyDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies != null &&
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies.idoBase != null)
                {
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies.idoBase.study_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;

                    blStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies lblStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies = new blStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies);
                    lblStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies.SaveStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SavestudyPermitResearchstudyDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies != null &&
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.idoBase != null)
                {
                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.ientResearchConductedAddress != null)
                    {
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.ientResearchConductedAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.ientResearchConductedAddress);

                        if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.ientResearchConductedAddress.AddressId > 0)
                        {
                            ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.idoBase.research_conducted_place_address_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.ientResearchConductedAddress.AddressId;
                        }
                    }

                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.idoBase.study_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;

                    blStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies lblStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies = new blStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies);
                    lblStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.SaveStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveStudyPermitPrimaryApplicantAddressDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusStudyPermitApplication.idoBase.study_permit_application_id > 0 &&
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientResidentialAddress != null &&
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientPostalAddress != null &&
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress != null &&
                     ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress != null)
                {
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientResidentialAddress);
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientPostalAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientPostalAddress);
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress);
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress);


                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientPostalAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientPostalAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientPostalAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new Master.Entity.entAddress();
                    }

                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        blStudyPermitApplicationPrimaryApplicantDetail lblStudyPermitApplicationPrimaryApplicantDetail = new blStudyPermitApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail);
                        lblStudyPermitApplicationPrimaryApplicantDetail.SaveStudyPermitApplicationPrimaryApplicantDetail();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SavePrimaryApplicantDetail()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    base.SaveStudyPermitPrimaryApplicantDetail();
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
                ValidatePassportnumberforStudyPermitpendingApplication();

                if (ibusPermitApplication.idoBase != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        base.SaveStudyPermitApplicationPrimaryApplicantPassportDetail();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        internal virtual void ValidatePassportnumberforStudyPermitpendingApplication()
        {
            if (ibusPermitApplication.errorMsgList == null)
                ibusPermitApplication.errorMsgList = new List<uMessage>();
            try
            {
                DataSet ldt = dlBase.SelectSP("APP_SP_VALIDATE_STUDY_PENDING_APPLICATION_for_PASSPORTNUMBER",
                new string[] { "@PASSPORT_NUMBER", "@NATIONALITY_VALUE", "@STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                new object[] {ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.nationality_value,
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id});

                if (ldt != null && ldt.Tables.Count > 0 && ldt.Tables[0] != null)
                {
                    busPermitApplication lbusPermitApplication = GetList<busPermitApplication>(ldt.Tables[0]).FirstOrDefault();

                    if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null && lbusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3524), errorMsgType = messageType.Error };
                        ibusPermitApplication.errorMsgList.Add(umsg);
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
                if ((string.Equals(ibusPermitApplication.idoBase.application_type_value, PermitApplicationConstants.PermitApplication.Application_Extention) || string.Equals(ibusPermitApplication.idoBase.application_type_value, PermitApplicationConstants.PermitApplication.Application_Balance))
                                && ApplicationWrapper.IsValidateToBeCheck(PermitApplicationConstants.PermitApplication.PermitApplicationConfigIDForDMS,
                                PermitApplicationConstants.PermitApplication.PermitApplicationConfigValueforDMS,
                                PermitApplicationConstants.PermitApplication.ISExistingPermitValidation))
                {
                    ValidateGivenPermitPassportDetails(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                       ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value);
                }
                if (string.Equals(ibusPermitApplication.idoBase.application_type_value, PermitApplicationConstants.PermitApplication.Application_New)
                   && ApplicationWrapper.IsValidateToBeCheck(PermitApplicationConstants.PermitApplication.PermitApplicationConfigIDForDMS,
                   PermitApplicationConstants.PermitApplication.PermitApplicationConfigValueforDMS,
                   PermitApplicationConstants.PermitApplication.ISExistingPermitValidation))
                {
                    ValidateStudyPermitNationality(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception("Border Management service is down.Please Contact Adminstrator");
            }

        }

        public void ValidateStudyPermitNationality(string passportNo, string nationality)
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

        public void ValidateGivenPermitPassportDetails(string passportNo, string nationality)
        {
            entPermitInfo lentPermitInfo = new entPermitInfo();
            try
            {
                entPermitInfoInput lentPermitInfoInput = new entPermitInfoInput();
                lentPermitInfoInput.PassportNo = passportNo;
                lentPermitInfoInput.Nationality = nationality;
                IBMSServiceUtility.IBMSServiceUtility liBMSServiceUtility = new IBMSServiceUtility.IBMSServiceUtility();
                lentPermitInfo = liBMSServiceUtility.GetPermitDetails(lentPermitInfoInput);
                if (lentPermitInfo.PermitList != null && lentPermitInfo.PermitList.Count > 0)
                {
                    entPermitInfoDetails lentPermitInfoDetails = lentPermitInfo.PermitList.Where(x => x.Permitno == ibusPermitApplication.idoBase.exisiting_permit_number).FirstOrDefault();

                    if (lentPermitInfoDetails == null)
                    {
                        uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2521), errorMsgType = messageType.Error };
                        ibusPermitApplication.errorMsgList.Add(umsg);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public entStudyPermitApplicationDeclarationList LoadApplicationDeclarationBasedonReferenceType()
        {
            entStudyPermitApplicationDeclarationList lentStudyPermitApplicationDeclarationList = new entStudyPermitApplicationDeclarationList();
            List<busStudyPermitApplicationDeclaration> lstbusStudyPermitApplicationDeclaration = new List<busStudyPermitApplicationDeclaration>();
            try
            {
                if (ibusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplicationType.StudentPermit)
                {
                    if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                    {
                        ibusPermitApplication.idoBase.Reference_Type = PermitApplicationConstants.PermitApplication.applied_by_embassy_value;

                    }
                    else if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                    {
                        ibusPermitApplication.idoBase.Reference_Type = PermitApplicationConstants.PermitApplication.applied_by_institution_value;
                    }
                    else
                    {
                        ibusPermitApplication.idoBase.Reference_Type = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.sponsership_type_value;
                    }

                }
                else
                {
                    if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                    {
                        ibusPermitApplication.idoBase.Reference_Type = PermitApplicationConstants.PermitApplication.applied_by_embassy_value;

                    }
                    else if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                    {
                        ibusPermitApplication.idoBase.Reference_Type = PermitApplicationConstants.PermitApplication.applied_by_institution_value;
                    }
                    else
                    {
                        ibusPermitApplication.idoBase.Reference_Type = PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value;
                    }
                }

                if (ibusPermitApplication.ibusStudyPermitApplication != null &&
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail != null
                    && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id > 0)
                {
                    lstbusStudyPermitApplicationDeclaration = dlBase.Select<busStudyPermitApplicationDeclaration>(
                                new string[] { "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                new object[] { ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id, ibusPermitApplication.idoBase.Reference_Type }).ToList();

                }

                if (lstbusStudyPermitApplicationDeclaration == null || lstbusStudyPermitApplicationDeclaration.Count == 0)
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
                                busStudyPermitApplicationDeclaration lbusStudyPermitApplicationDeclaration = new busStudyPermitApplicationDeclaration();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationDeclaration.idoBase.permit_master_application_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();

                                    if (lbusStudyPermitApplicationDeclaration.idoBase.declaration != null && lbusStudyPermitApplicationDeclaration.idoBase.declaration.Contains("{0}") && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail != null &&
                                   ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                                   ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.given_names != null &&
                                   ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.surname != null)
                                    {
                                        string FUllName = "<b>" + ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                                            ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.surname + "</b>";
                                        lbusStudyPermitApplicationDeclaration.idoBase.declaration = string.Format(lbusStudyPermitApplicationDeclaration.idoBase.declaration, FUllName);
                                    }
                                    if (lbusStudyPermitApplicationDeclaration.idoBase.declaration != null && lbusStudyPermitApplicationDeclaration.idoBase.declaration.Contains("{1}"))
                                    {
                                        string ContactName = string.Empty;
                                        string Position_Name = string.Empty;
                                        busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
                                        busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
                                        if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                                        {
                                            lbusEmbassyContacts = new busEmbassyContacts()
                                            {
                                                idoBase = new cdoEmbassyContacts()
                                                {
                                                    embassy_contact_id = ibusPermitApplication.idoBase.applied_by_source_id
                                                }
                                            };

                                            new blEmbassyContacts(lbusEmbassyContacts).Refresh();

                                            ContactName = " : <b> " + lbusEmbassyContacts.idoBase.contact_first_name + " " + lbusEmbassyContacts.idoBase.contact_sur_name + "</b>";
                                            Position_Name = " : <b> " + lbusEmbassyContacts.idoBase.contact_desingation + "</b>";
                                        }
                                        else if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                                        {
                                            lbusInstitutionContacts = new busInstitutionContacts()
                                            {
                                                idoBase = new cdoInstitutionContacts()
                                                {
                                                    institution_contact_id = ibusPermitApplication.idoBase.applied_by_source_id
                                                }
                                            };

                                            new blInstitutionContacts(lbusInstitutionContacts).Refresh();

                                            ContactName = " : <b> " + lbusInstitutionContacts.idoBase.contact_first_name + " " + lbusInstitutionContacts.idoBase.contact_sur_name + "</b>";
                                            Position_Name = " : <b> " + lbusInstitutionContacts.idoBase.contact_desingation + "</b>";
                                        }
                                        lbusStudyPermitApplicationDeclaration.idoBase.declaration = lbusStudyPermitApplicationDeclaration.idoBase.declaration.Replace("{1}", ContactName);
                                    }
                                    if (lbusStudyPermitApplicationDeclaration.idoBase.declaration != null && lbusStudyPermitApplicationDeclaration.idoBase.declaration.Contains("{2}"))
                                    {
                                        string ContactName = string.Empty;
                                        string Position_Name = string.Empty;
                                        busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
                                        busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
                                        if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                                        {
                                            lbusEmbassyContacts = new busEmbassyContacts()
                                            {
                                                idoBase = new cdoEmbassyContacts()
                                                {
                                                    embassy_contact_id = ibusPermitApplication.idoBase.applied_by_source_id
                                                }
                                            };

                                            new blEmbassyContacts(lbusEmbassyContacts).Refresh();

                                            ContactName = " : <b> " + lbusEmbassyContacts.idoBase.contact_first_name + " " + lbusEmbassyContacts.idoBase.contact_sur_name + "</b>";
                                            Position_Name = " : <b> " + lbusEmbassyContacts.idoBase.contact_desingation + "</b>";
                                        }
                                        else if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                                        {
                                            lbusInstitutionContacts = new busInstitutionContacts()
                                            {
                                                idoBase = new cdoInstitutionContacts()
                                                {
                                                    institution_contact_id = ibusPermitApplication.idoBase.applied_by_source_id
                                                }
                                            };

                                            new blInstitutionContacts(lbusInstitutionContacts).Refresh();

                                            ContactName = " : <b> " + lbusInstitutionContacts.idoBase.contact_first_name + " " + lbusInstitutionContacts.idoBase.contact_sur_name + "</b>";
                                            Position_Name = " : <b> " + lbusInstitutionContacts.idoBase.contact_desingation + "</b>";
                                        }
                                        lbusStudyPermitApplicationDeclaration.idoBase.declaration = lbusStudyPermitApplicationDeclaration.idoBase.declaration.Replace("{2}", Position_Name);

                                    }
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lbusStudyPermitApplicationDeclaration.idoBase.is_application_declaration = lDataRow["IS_APPLICATION_DECLARATION"].ToString();
                                lbusStudyPermitApplicationDeclaration.idoBase.is_document_required = lDataRow["IS_DOCUMENT_REQUIRED"].ToString();
                                lstbusStudyPermitApplicationDeclaration.Add(lbusStudyPermitApplicationDeclaration);
                            }

                        }
                    }
                }


                if (lstbusStudyPermitApplicationDeclaration != null && lstbusStudyPermitApplicationDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusStudyPermitApplicationDeclaration)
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
                        lentStudyPermitApplicationDeclarationList.PlstentStudyPermitApplicationDeclaration.Add(obj.GetProto());

                    }
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentStudyPermitApplicationDeclarationList;
        }

        public entStudyPermitApplicationCharactorDeclarationList LoadStudyPermitCharactorDeclarationBasedonReferenceType()
        {
            long sourceid = 0;
            string sourcetype = string.Empty;
            entStudyPermitApplicationCharactorDeclarationList lstentStudyPermitApplicationCharactorDeclarationList = new entStudyPermitApplicationCharactorDeclarationList();
            List<busStudyPermitApplicationCharactorDeclaration> lstbusStudyPermitApplicationCharactorDeclaration = new List<busStudyPermitApplicationCharactorDeclaration>();
            try
            {
                if (ibusPermitApplication.ibusStudyPermitApplication != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail != null &&
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id > 0)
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
                        sourceid = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.idoBase.permit_application_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }



                    lstbusStudyPermitApplicationCharactorDeclaration = dlBase.Select<busStudyPermitApplicationCharactorDeclaration>(
                                new string[] { "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                new object[] { sourceid, sourcetype }).ToList();
                }

                if (lstbusStudyPermitApplicationCharactorDeclaration == null || lstbusStudyPermitApplicationCharactorDeclaration.Count == 0)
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
                                    busStudyPermitApplicationCharactorDeclaration lbusStudyPermitApplicationCharactorDeclaration = new busStudyPermitApplicationCharactorDeclaration();

                                    if (lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"] != DBNull.Value)
                                    {
                                        lbusStudyPermitApplicationCharactorDeclaration.idoBase.permit_master_character_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"].ToString());
                                    }
                                    if (lDataRow["DECLARATION"] != DBNull.Value)
                                    {
                                        lbusStudyPermitApplicationCharactorDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                    }
                                    if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                    {
                                        lbusStudyPermitApplicationCharactorDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                    }
                                    lstbusStudyPermitApplicationCharactorDeclaration.Add(lbusStudyPermitApplicationCharactorDeclaration);
                                }
                            }
                        }
                    }
                }


                if (lstbusStudyPermitApplicationCharactorDeclaration != null && lstbusStudyPermitApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusStudyPermitApplicationCharactorDeclaration)
                    {
                        lstentStudyPermitApplicationCharactorDeclarationList.PstentStudyPermitApplicationCharactorDeclaration.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstentStudyPermitApplicationCharactorDeclarationList;
        }

        public void LoadCharactorDeclarationComments()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail != null
                    && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationCharactorDeclarationComments != null &&
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id > 0)
                {
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationCharactorDeclarationComments.
                        idoBase.study_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;

                    blStudyPermitApplicationCharactorDeclarationComments lblStudyPermitApplicationCharactorDeclarationComments = new blStudyPermitApplicationCharactorDeclarationComments(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationCharactorDeclarationComments);
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationCharactorDeclarationComments = lblStudyPermitApplicationCharactorDeclarationComments.LoadCharactorDeclarationComments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SubmitStudyPermitApplication()
        {
            if (ibusPermitApplication.userInfo == null)
                ibusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;

            if (ibusPermitApplication.errorMsgList == null)
                ibusPermitApplication.errorMsgList = new List<uMessage>();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    ValidationAppealApplicationSubmit();
                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        DeletePIUpliftDocumentIfApplicantsDidnotoverstay();
                        if (ibusPermitApplication.idoBase.application_type_value == PermitApplicationConstants.PermitApplication.Application_Balance
                        && ibusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.regular_application_category)
                        {
                            InitiateWorkflow();
                            ibusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "Y";
                            SendEmailForPaymentExemptedSucessfullSubmission();
                        }
                        else
                        {
                            CheckWhetherThisApplicantIsExemptedForPayment();
                            if (ibusPermitApplication.errorMsgList != null || ibusPermitApplication.errorMsgList.Count > 0)
                            {
                                if (ibusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment == "N" || (ibusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment == "Y" && ibusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.appeal_application_category))
                                {
                                    ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.application_payment_progress_status_value;
                                    ibusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                                    ibusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                                    ibusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                                    ibusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.application_payment_progress_status_value;
                                    ibusPermitApplication.idoBase.submitted_date = DateTime.Now;
                                    JWTUserData lJWTUserData = ApplicationWrapper.GetDesrializedJWTUserData();
                                    ibusPermitApplication.idoBase.submitted_by_source_value = lJWTUserData.Login_Type;
                                    ibusPermitApplication.idoBase.submitted_by_source_primary_key = lJWTUserData.user_serial_id;

                                    Save();

                                    LoadandSaveApplicationFees();
                                    SendEmailForSucessfullSubmission();
                                }
                                else
                                {
                                    new blWorkPermitApplication(ibusPermitApplication).UpdatePermitApplicationAfterPayment(ibusPermitApplication.idoBase.permit_application_id);
                                    SendEmailForPaymentExemptedSucessfullSubmission();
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
        }

        public void DeletePIUpliftDocumentIfApplicantsDidnotoverstay()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    if (ibusPermitApplication.idoBase.did_you_overstay_with_existing_permit == "N")
                    {
                        if (ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments != null && ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.idoBase != null)
                        {
                            if (ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.ilstbusStudyPermitApplicationDocumentsDetail != null && ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.ilstbusStudyPermitApplicationDocumentsDetail.Count > 0)
                            {
                                foreach (var obj in ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments.ilstbusStudyPermitApplicationDocumentsDetail)
                                {
                                    blStudyPermitApplicationDocumentsDetail lblStudyPermitApplicationDocumentsDetail = new blStudyPermitApplicationDocumentsDetail(obj);
                                    lblStudyPermitApplicationDocumentsDetail.DeleteStudyPermitAppDocumentFile();
                                    lblStudyPermitApplicationDocumentsDetail.DeleteStudyPermitAppDocumentDetail();
                                }
                                blStudyPermitApplicationDocuments lblStudyPermitApplicationDocuments = new blStudyPermitApplicationDocuments(ibusPermitApplication.ibusStudyPermitApplication.ibusPIUpliftDocuments);
                                lblStudyPermitApplicationDocuments.DeletestudyPermitApplicationDocuments();
                            }
                        }
                    }

                    if (ibusPermitApplication.ibusStudyPermitApplication.idoBase.is_additional_info_include == "N")
                    {
                        if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.idoBase != null)
                        {
                            if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail.Count > 0)
                            {
                                foreach (var obj in ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail)
                                {
                                    blStudyPermitApplicationDocumentsDetail lblStudyPermitApplicationDocumentsDetail = new blStudyPermitApplicationDocumentsDetail(obj);
                                    lblStudyPermitApplicationDocumentsDetail.DeleteStudyPermitAppDocumentFile();
                                    lblStudyPermitApplicationDocumentsDetail.DeleteStudyPermitAppDocumentDetail();
                                }
                                blStudyPermitApplicationDocuments lblStudyPermitApplicationDocuments = new blStudyPermitApplicationDocuments(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationDocuments);
                                lblStudyPermitApplicationDocuments.DeletestudyPermitApplicationDocuments();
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

        public void ValidationAppealApplicationSubmit()
        {
            try
            {
                if (ibusPermitApplication.idoBase.application_category_value == PermitApplicationConstants.PermitApplication.appeal_application_category)
                {
                    if (ibusPermitApplication.idoBase.is_appeal_submit_validation_required != "N")
                    {
                        var srvAdminUtility = new srvAdminServiceUtility();
                        var lentStringData = srvAdminUtility.GetMetadataValueBasedOnMetadataName(
                            PermitApplicationConstants.PermitApplication.Applicant_Category_id,
                            PermitApplicationConstants.PermitApplication.appeal_application_category,
                            PermitApplicationConstants.PermitApplication.appeal_application_category_Period);
                        if (int.TryParse(lentStringData.Data, out int allowedDays))
                        {
                            int appealDateDifference = (DateTime.Now - ibusPermitApplication.idoBase.applied_date.Value).Days;

                            if (appealDateDifference >= allowedDays)
                            {
                                var errorMessage = AdminWrapper.GetMessageBasedOnMessageNo(3558);
                                var umsg = new uMessage
                                {
                                    errorMsg = errorMessage,
                                    errorMsgType = messageType.Error
                                };
                                ibusPermitApplication.errorMsgList.Add(umsg);
                            }
                        }
                        else
                        {
                            var errorMessage = "Invalid metadata value for allowed days.";
                            var umsg = new uMessage
                            {
                                errorMsg = errorMessage,
                                errorMsgType = messageType.Error
                            };
                            ibusPermitApplication.errorMsgList.Add(umsg);
                        }
                    }
                    else
                    {
                        if(DateTime.Now > ibusPermitApplication.idoBase.appeal_submit_till_date)
                        {
                            var errorMessage = AdminWrapper.GetMessageBasedOnMessageNo(3558);
                            var umsg = new uMessage
                            {
                                errorMsg = errorMessage,
                                errorMsgType = messageType.Error
                            };
                            ibusPermitApplication.errorMsgList.Add(umsg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void CheckWhetherThisApplicantIsExemptedForPayment()
        {
            entConfigMetaDataList lentConfigMetaDataList = new entConfigMetaDataList();
            entConfigMetaDataList llentConfigMetaDataList = new entConfigMetaDataList();
            entconfigValueList lentconfigValueList = new entconfigValueList();
            entconfigValueList llentconfigValueList = new entconfigValueList();
            ibusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "N";
            try
            {
                if (ibusPermitApplication.ibusStudyPermitApplication.idoBase.study_institute_type_value == "TERTY")
                {
                    lentConfigMetaDataList = AdminWrapper.GetConfigMetaDataByConfigIdConfigValue(IndividualUserConstants.IndividualRegistration.Natinality_Id, ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.nationality_value);
                    if (lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                    {
                        entConfigMetaData lentConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == "IsExemptedForStudyPermitPayment").FirstOrDefault();

                        if (lentConfigMetaData != null)
                        {
                            if (lentConfigMetaData.MetaDataValue == "Y" && ibusPermitApplication.ibusStudyPermitApplication.idoBase.study_institute_type_value == "TERTY")
                            {
                                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.name_of_institution_value != "OTHER")
                                {
                                    ibusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "Y";


                                    llentConfigMetaDataList = AdminWrapper.GetConfigMetaDataByConfigIdConfigValue(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.name_of_institution_id, ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.name_of_institution_value);
                                    if (llentConfigMetaDataList.IlistentConfigMetaData != null && llentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                                    {
                                        entConfigMetaData llentConfigMetaData = llentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == "IsExemptedForStudyPermitPayment").FirstOrDefault();

                                        if (llentConfigMetaData != null)
                                        {
                                            if (llentConfigMetaData.MetaDataValue == "Y" && ibusPermitApplication.ibusStudyPermitApplication.idoBase.study_institute_type_value == "TERTY")
                                            {
                                                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.name_of_institution_value != "OTHER")
                                                {
                                                    ibusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "Y";
                                                }
                                            }
                                            else
                                            {
                                                ibusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "N";
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else if (ibusPermitApplication.ibusStudyPermitApplication.idoBase.study_institute_type_value == "SECDR")
                {
                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.nationality_value == "TUV")
                    {
                        ibusPermitApplication.ibusStudyPermitApplication.idoBase.is_exempted_for_payment = "Y";
                    }

                }

                blStudyPermitApplicationInformation lblStudyPermitApplicationInformation = new blStudyPermitApplicationInformation(ibusPermitApplication.ibusStudyPermitApplication);
                lblStudyPermitApplicationInformation.SaveStudyPermitApplicationApplication();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailForPaymentExemptedSucessfullSubmission()
        {
            string CC_EMAIL = string.Empty;
            try
            {
                string PrimaryContactMail = "", PrimaryContactMail1 = string.Empty, PrimaryContactMail2 = string.Empty,
                   PrimaryContactMail3 = string.Empty, PrimaryContactMail4 = string.Empty;
                busIndividualUser lbusIndividualUser = new busIndividualUser();
                busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
                busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
                busEmbassy lbusEmbassy = new busEmbassy();
                busInstitution lbusInstitution = new busInstitution();

                if (!string.IsNullOrWhiteSpace(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.sponsor_email_id))
                {
                    CC_EMAIL = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.sponsor_email_id;
                }

                if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
                {
                    lbusIndividualUser = new busIndividualUser()
                    {
                        idoBase = new cdoIndividualUser()
                        {
                            individual_user_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blIndividualUser(lbusIndividualUser).Refresh();

                    PrimaryContactMail1 = lbusIndividualUser.idoBase.verified_email_id;

                    if (!string.IsNullOrWhiteSpace(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.sponsor_email_id))
                    {
                        CC_EMAIL = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.sponsor_email_id;
                    }

                }
                else if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                {
                    lbusEmbassyContacts = new busEmbassyContacts()
                    {
                        idoBase = new cdoEmbassyContacts()
                        {
                            embassy_contact_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blEmbassyContacts(lbusEmbassyContacts).Refresh();

                    lbusEmbassy = new busEmbassy()
                    {
                        idoBase = new cdoEmbassy()
                        {
                            embassy_id = lbusEmbassyContacts.idoBase.embassy_id
                        }
                    };

                    new blEmbassy(lbusEmbassy).Refresh();

                    PrimaryContactMail = lbusEmbassyContacts.idoBase.verified_email_id;

                    if (!string.IsNullOrWhiteSpace(lbusEmbassy.idoBase.email_id))
                    {
                        CC_EMAIL = string.Concat(lbusEmbassy.idoBase.email_id,
                                 string.IsNullOrEmpty(CC_EMAIL) ? "" : "," + CC_EMAIL);
                    }
                }
                else if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                {
                    lbusInstitutionContacts = new busInstitutionContacts()
                    {
                        idoBase = new cdoInstitutionContacts()
                        {
                            institution_contact_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blInstitutionContacts(lbusInstitutionContacts).Refresh();

                    lbusInstitution = new busInstitution()
                    {
                        idoBase = new cdoInstitution()
                        {
                            institution_id = lbusInstitutionContacts.idoBase.institution_id
                        }
                    };

                    new blInstitution(lbusInstitution).Refresh();

                    PrimaryContactMail = lbusInstitutionContacts.idoBase.verified_email_id;

                    if (!string.IsNullOrWhiteSpace(lbusInstitution.idoBase.email_id))
                    {
                        CC_EMAIL = string.Concat(lbusInstitution.idoBase.email_id,
                                 string.IsNullOrEmpty(CC_EMAIL) ? "" : "," + CC_EMAIL);
                    }
                }



                PrimaryContactMail2 = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.email_id;

                AddDelimiter(ref PrimaryContactMail, PrimaryContactMail1);
                AddDelimiter(ref PrimaryContactMail, PrimaryContactMail2);
                AddDelimiter(ref PrimaryContactMail, PrimaryContactMail3);
                AddDelimiter(ref PrimaryContactMail, PrimaryContactMail4);

                //if (!string.IsNullOrWhiteSpace(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.sponsor_email_id))
                //{
                //    CC_EMAIL = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.sponsor_email_id;
                //}


                if (!string.IsNullOrWhiteSpace(PrimaryContactMail))
                {
                    List<string> paramerters = GetParametersForApplicationSumbissionEmail(ibusPermitApplication, lbusIndividualUser, lbusEmbassyContacts, lbusInstitutionContacts);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(PrimaryContactMail, paramerters, EmailTemplatesConstants.StudyPermitPaymentExempedApplicationsubmitted, ibusPermitApplication.userInfo, null, CC_EMAIL);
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


        private void SendEmailForSucessfullSubmission()
        {
            string CC_EMAIL = string.Empty;

            try
            {
                string PrimaryContactMail = "", PrimaryContactMail1 = string.Empty, PrimaryContactMail2 = string.Empty,
                    PrimaryContactMail3 = string.Empty, PrimaryContactMail4 = string.Empty;
                busIndividualUser lbusIndividualUser = new busIndividualUser();
                busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
                busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
                busEmbassy lbusEmbassy = new busEmbassy();
                busInstitution lbusInstitution = new busInstitution();


                if (!string.IsNullOrWhiteSpace(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.sponsor_email_id))
                {
                    CC_EMAIL = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.sponsor_email_id;
                }


                if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
                {
                    lbusIndividualUser = new busIndividualUser()
                    {
                        idoBase = new cdoIndividualUser()
                        {
                            individual_user_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blIndividualUser(lbusIndividualUser).Refresh();

                    PrimaryContactMail1 = lbusIndividualUser.idoBase.verified_email_id;
                }
                else if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                {
                    lbusEmbassyContacts = new busEmbassyContacts()
                    {
                        idoBase = new cdoEmbassyContacts()
                        {
                            embassy_contact_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blEmbassyContacts(lbusEmbassyContacts).Refresh();

                    lbusEmbassy = new busEmbassy()
                    {
                        idoBase = new cdoEmbassy()
                        {
                            embassy_id = lbusEmbassyContacts.idoBase.embassy_id
                        }
                    };

                    new blEmbassy(lbusEmbassy).Refresh();

                    PrimaryContactMail = lbusEmbassyContacts.idoBase.verified_email_id;

                    if (!string.IsNullOrWhiteSpace(lbusEmbassy.idoBase.email_id))
                    {
                        CC_EMAIL = string.Concat(lbusEmbassy.idoBase.email_id,
                                 string.IsNullOrEmpty(CC_EMAIL) ? "" : "," + CC_EMAIL);
                    }
                }
                else if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                {
                    lbusInstitutionContacts = new busInstitutionContacts()
                    {
                        idoBase = new cdoInstitutionContacts()
                        {
                            institution_contact_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blInstitutionContacts(lbusInstitutionContacts).Refresh();

                    lbusInstitution = new busInstitution()
                    {
                        idoBase = new cdoInstitution()
                        {
                            institution_id = lbusInstitutionContacts.idoBase.institution_id
                        }
                    };

                    new blInstitution(lbusInstitution).Refresh();

                    PrimaryContactMail = lbusInstitutionContacts.idoBase.verified_email_id;

                    if (!string.IsNullOrWhiteSpace(lbusInstitution.idoBase.email_id))
                    {
                        CC_EMAIL = string.Concat(lbusInstitution.idoBase.email_id,
                                 string.IsNullOrEmpty(CC_EMAIL) ? "" : "," + CC_EMAIL);
                    }
                }


                PrimaryContactMail2 = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.email_id;

                AddDelimiter(ref PrimaryContactMail, PrimaryContactMail1);
                AddDelimiter(ref PrimaryContactMail, PrimaryContactMail2);
                AddDelimiter(ref PrimaryContactMail, PrimaryContactMail3);
                AddDelimiter(ref PrimaryContactMail, PrimaryContactMail4);

                if (!string.IsNullOrWhiteSpace(PrimaryContactMail))
                {
                    List<string> paramerters = GetParametersForApplicationSumbissionEmail(ibusPermitApplication, lbusIndividualUser, lbusEmbassyContacts, lbusInstitutionContacts);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(PrimaryContactMail, paramerters, EmailTemplatesConstants.studyPermitSubmitted, ibusPermitApplication.userInfo, null, CC_EMAIL);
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

        private List<string> GetParametersForApplicationSumbissionEmail(busPermitApplication abusPermitApplication, busIndividualUser abusIndividualUser,
            busEmbassyContacts abusEmbassyContacts, busInstitutionContacts abusInstitutionContacts)
        {
            List<string> lststring = new List<string>();
            try
            {

                string individual_User_Name = "";

                if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
                {
                    if (abusIndividualUser != null)
                    {

                        individual_User_Name = string.Concat(abusIndividualUser.idoBase.first_name + "  " + abusIndividualUser.idoBase.last_name);
                    }
                }
                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                {
                    if (abusEmbassyContacts != null)
                    {

                        individual_User_Name = string.Concat(abusEmbassyContacts.idoBase.contact_first_name + "  " + abusEmbassyContacts.idoBase.contact_sur_name);
                    }
                }
                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                {
                    if (abusInstitutionContacts != null)
                    {

                        individual_User_Name = string.Concat(abusInstitutionContacts.idoBase.contact_first_name + "  " + abusInstitutionContacts.idoBase.contact_sur_name);
                    }
                }

                string permitType = "";
                if (!string.IsNullOrWhiteSpace(abusPermitApplication.idoBase.permit_type_description))
                {
                    permitType = abusPermitApplication.idoBase.permit_type_description;
                }
                else
                {
                    blPermitApplication lblPermitApplication = new blPermitApplication(abusPermitApplication);
                    lblPermitApplication.iDLBase.UpdateConfigValueDescription();
                    permitType = abusPermitApplication.idoBase.permit_type_description;
                }
                string dependentCount = "0";

                if (abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails != null &&
                    abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                {
                    dependentCount = abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails.Count().ToString();
                }

                lststring.Add(permitType);
                string fullname = abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.surname;
                lststring.Add(fullname);
                lststring.Add(ibusPermitApplication.idoBase.permit_application_no);
                lststring.Add(individual_User_Name);
                lststring.Add(ibusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                lststring.Add(fullname);
                lststring.Add(abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.passport_number);
                lststring.Add(dependentCount);
                lststring.Add("");

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lststring;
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
            }
        }

        private void LoadandSaveApplicationFees()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    string Is_qualified = "N";


                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllFeesBasedOnReferenceTypefromMaster",
                        new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        ibusPermitApplication.ibusStudyPermitApplication.ilstbusStudyPermitApplicationFees = new List<busStudyPermitApplicationFees>();

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busStudyPermitApplicationFees lbusStudyPermitApplicationFees = new busStudyPermitApplicationFees();

                                lbusStudyPermitApplicationFees.idoBase.study_permit_application_id = ibusPermitApplication.ibusStudyPermitApplication.idoBase.study_permit_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.fee_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.total_fee = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                CalculateFeeAmount(ldtset, lbusStudyPermitApplicationFees, feeType);


                                blStudyPermitApplicationFees lblStudyPermitApplicationFees = new blStudyPermitApplicationFees(lbusStudyPermitApplicationFees);
                                lblStudyPermitApplicationFees.SaveStudyPermitApplicationFees();

                                ibusPermitApplication.ibusStudyPermitApplication.ilstbusStudyPermitApplicationFees.Add(lbusStudyPermitApplicationFees);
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

        private static void CalculateFeeAmount(DataSet ldtset, busStudyPermitApplicationFees abusStudyPermitApplicationFees, string feeType)
        {
            try
            {
                decimal Fee_Amount = abusStudyPermitApplicationFees.idoBase.fee_amount;

                if (abusStudyPermitApplicationFees.idoBase.tax_percentage > 0)
                {
                    abusStudyPermitApplicationFees.idoBase.tax_amount = (Fee_Amount) * (abusStudyPermitApplicationFees.idoBase.tax_percentage / 100);
                }
                else
                {
                    abusStudyPermitApplicationFees.idoBase.tax_amount = 0;
                }

                abusStudyPermitApplicationFees.idoBase.fee_amount = Math.Round(Fee_Amount, 2);
                abusStudyPermitApplicationFees.idoBase.tax_amount = Math.Round(abusStudyPermitApplicationFees.idoBase.tax_amount, 2);
                abusStudyPermitApplicationFees.idoBase.total_fee = abusStudyPermitApplicationFees.idoBase.fee_amount + abusStudyPermitApplicationFees.idoBase.tax_amount;

                abusStudyPermitApplicationFees.idoBase.total_fee = Math.Round(abusStudyPermitApplicationFees.idoBase.total_fee, 2);


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveCharactorDeclarationWithComments()
        {
            try
            {
                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationCharactorDeclaration != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (busStudyPermitApplicationCharactorDeclaration lbusStudyPermitApplicationCharactorDeclaration in ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationCharactorDeclaration)
                    {
                        lbusStudyPermitApplicationCharactorDeclaration.idoBase.study_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;
                        lbusStudyPermitApplicationCharactorDeclaration.idoBase.declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;

                        blStudyPermitApplicationCharactorDeclaration lblStudyPermitApplicationCharactorDeclaration = new blStudyPermitApplicationCharactorDeclaration(lbusStudyPermitApplicationCharactorDeclaration);
                        lblStudyPermitApplicationCharactorDeclaration.SaveCharacterDeclaration();
                    }
                }


                //Character Declaration Comments
                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationCharactorDeclarationComments != null && !string.IsNullOrWhiteSpace(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationCharactorDeclarationComments.idoBase.comments))
                {
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationCharactorDeclarationComments.idoBase.study_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;

                    blStudyPermitApplicationCharactorDeclarationComments lblStudyPermitApplicationCharactorDeclarationComments = new blStudyPermitApplicationCharactorDeclarationComments(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationCharactorDeclarationComments);
                    lblStudyPermitApplicationCharactorDeclarationComments.SaveDeclarationComment();
                }
                else
                {
                    ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationCharactorDeclarationComments.idoBase.study_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;

                    blStudyPermitApplicationCharactorDeclarationComments lblStudyPermitApplicationCharactorDeclarationComments = new blStudyPermitApplicationCharactorDeclarationComments(ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationCharactorDeclarationComments);
                    lblStudyPermitApplicationCharactorDeclarationComments.DeleteVisitorsVisaApplicationCharactorDeclarationComments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public entAddress SaveAddress(entAddress aentAddress)
        {
            try
            {
                if (aentAddress != null)
                {
                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    aentAddress = lExternalServiceLogics.SavePortalAddress(aentAddress);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return aentAddress;
        }

        public entStudyPermitApplicationDocumentsList LoadDocumentBasedonReferenceType(long study_permit_application_id)
        {
            entStudyPermitApplicationDocumentsList lentStudyPermitApplicationDocumentsList = new entStudyPermitApplicationDocumentsList();
            lentStudyPermitApplicationDocumentsList.PlstentStudyPermitApplicationDocuments.Clear();
            try
            {
                List<busStudyPermitApplicationDocuments> lstbusStudyPermitApplicationDocuments = new List<busStudyPermitApplicationDocuments>();

                if (study_permit_application_id > 0)
                {
                    lstbusStudyPermitApplicationDocuments = LoadbusDocumentBasedonReferenceType(study_permit_application_id);
                    if (lstbusStudyPermitApplicationDocuments != null && lstbusStudyPermitApplicationDocuments.Count > 0)
                    {
                        entDDL lentDDL = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);
                        foreach (var obj in lstbusStudyPermitApplicationDocuments)
                        {
                            obj.ientDDLClass = lentDDL.Value.Where(x => x.Constant == obj.idoBase.document_type_value).FirstOrDefault();
                            lentStudyPermitApplicationDocumentsList.PlstentStudyPermitApplicationDocuments.Add(obj.GetProto());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentStudyPermitApplicationDocumentsList;
        }

        private List<busStudyPermitApplicationDocuments> LoadbusDocumentBasedonReferenceType(long study_permit_application_id)
        {
            List<busStudyPermitApplicationDocuments> lstbusStudyPermitApplicationDocuments = new List<busStudyPermitApplicationDocuments>();
            try
            {
                long sourceid = 0;
                string sourcetype = string.Empty;
                if (study_permit_application_id > 0)
                {
                    //if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    // {
                    //primary_Applicant_Id = primary_Applicant_Id;
                    sourceid = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;
                    sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    // }

                    lstbusStudyPermitApplicationDocuments = LoadStudyPermitApplicationDocument(study_permit_application_id, sourceid, sourcetype);

                }
                LoadDocumentfromMasterConfig(lstbusStudyPermitApplicationDocuments);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusStudyPermitApplicationDocuments;
        }

        private List<busStudyPermitApplicationDocuments> LoadStudyPermitApplicationDocument(long study_permit_application_id, long sourceid, string sourcetype)
        {
            List<busStudyPermitApplicationDocuments> lstbusStudyPermitApplicationDocuments = new List<busStudyPermitApplicationDocuments>();
            try
            {

                DataSet ldtset = dlBase.SelectSP("APP_SP_studyPermit_LoadDocumentsAndChild_New", new string[] { "@STUDY_PERMIT_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { study_permit_application_id, sourceid, sourcetype });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusStudyPermitApplicationDocuments = blBase.GetList<busStudyPermitApplicationDocuments>(ldtset.Tables[0]).ToList();


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busStudyPermitApplicationDocumentsDetail> lstbusStudyPermitApplicationDocumentsDetail = blBase.GetList<busStudyPermitApplicationDocumentsDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusStudyPermitApplicationDocuments != null && lstbusStudyPermitApplicationDocuments.Count > 0)
                        {
                            if (lstbusStudyPermitApplicationDocumentsDetail != null && lstbusStudyPermitApplicationDocumentsDetail.Count > 0)
                            {
                                foreach (busStudyPermitApplicationDocuments lbusStudyPermitApplicationDocuments in lstbusStudyPermitApplicationDocuments)
                                {
                                    List<busStudyPermitApplicationDocumentsDetail> llsbusStudyPermitApplicationDocumentsDetail = lstbusStudyPermitApplicationDocumentsDetail.Where(documnetid => documnetid.idoBase.study_permit_application_document_id == lbusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id).ToList();


                                    if (llsbusStudyPermitApplicationDocumentsDetail != null && llsbusStudyPermitApplicationDocumentsDetail.Count > 0)
                                    {
                                        lbusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail = llsbusStudyPermitApplicationDocumentsDetail;


                                        foreach (busStudyPermitApplicationDocumentsDetail lbusStudyPermitApplicationDocumentsDetail in lbusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail)
                                        {
                                            lbusStudyPermitApplicationDocumentsDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusStudyPermitApplicationDocumentsDetail.idoBase.document_file_id);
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
            return lstbusStudyPermitApplicationDocuments;
        }

        private void LoadDocumentfromMasterConfig(List<busStudyPermitApplicationDocuments> lstbusStudyPermitApplicationDocuments)
        {
            try
            {
                string Is_qualified = "N";
                string Permit_type_value = string.Empty;

                string reference_type = string.Empty;

                if (ibusPermitApplication.idoBase.Reference_Type == "REQIN")
                {
                    reference_type = ibusPermitApplication.idoBase.Reference_Type;
                }
                else
                {
                    if (ibusPermitApplication.idoBase.permit_type_value == "STUPT")
                    {
                        reference_type = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.sponsership_type_value;
                    }
                    else
                    {
                        reference_type = "PRIAP";
                    }
                }


                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@STR_DOB" },
                 new object[] { reference_type, ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "", ibusPermitApplication.idoBase.ReferenceDOB });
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
                            if (!CheckTheDocumentAlreadyExists(lstbusStudyPermitApplicationDocuments, DocumentTypeValue, Mandatory))
                            {
                                busStudyPermitApplicationDocuments lbusStudyPermitApplicationDocuments = new busStudyPermitApplicationDocuments();
                                lbusStudyPermitApplicationDocuments.idoBase.study_permit_application_id = ibusPermitApplication.ibusStudyPermitApplication.idoBase.study_permit_application_id;
                                lbusStudyPermitApplicationDocuments.idoBase.document_for_value = ibusPermitApplication.idoBase.Reference_Type;

                                if (!string.IsNullOrEmpty(DocumentTypeValue))
                                {
                                    lbusStudyPermitApplicationDocuments.idoBase.document_type_value = DocumentTypeValue;
                                }
                                if (lDataRow["DOCUMENT_TYPE"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationDocuments.idoBase.document_type_description = lDataRow["DOCUMENT_TYPE"].ToString();

                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationDocuments.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }

                                lbusStudyPermitApplicationDocuments = ValidateStudyPermitDocument(lbusStudyPermitApplicationDocuments);

                                lstbusStudyPermitApplicationDocuments.Add(lbusStudyPermitApplicationDocuments);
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

        public busStudyPermitApplicationDocuments ValidateStudyPermitDocument(busStudyPermitApplicationDocuments lbusStudyPermitApplicationDocuments)
        {
            try
            {
                if (lbusStudyPermitApplicationDocuments.idoBase.document_type_value == "PORTY")
                {
                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.is_major_applicant == "N")
                    {
                        lbusStudyPermitApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusStudyPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusStudyPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (lbusStudyPermitApplicationDocuments.idoBase.document_type_value == "COPLY" || lbusStudyPermitApplicationDocuments.idoBase.document_type_value == "COIMG")
                {
                    if (ibusPermitApplication.ibusStudyPermitApplication.idoBase.currently_outside_of_fiji == "Y")
                    {
                        lbusStudyPermitApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusStudyPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusStudyPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lbusStudyPermitApplicationDocuments;
        }

        private bool CheckTheDocumentAlreadyExists(List<busStudyPermitApplicationDocuments> lstbusStudyPermitApplicationDocuments, string? documentTypeValue, string? mandatory)
        {
            bool Result = false;
            if (lstbusStudyPermitApplicationDocuments != null && lstbusStudyPermitApplicationDocuments.Count > 0)
            {
                busStudyPermitApplicationDocuments lbusStudyPermitApplicationDocuments = lstbusStudyPermitApplicationDocuments.Where(x => x.
                idoBase.document_type_value == documentTypeValue).FirstOrDefault();

                if (lbusStudyPermitApplicationDocuments != null)
                {
                    lbusStudyPermitApplicationDocuments.idoBase.is_mandatory = mandatory;
                    Result = true;
                }

            }
            return Result;
        }

        public void SaveApplicationDeclaration()
        {
            try
            {
                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationDeclaration != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationDeclaration.Count > 0)
                {
                    foreach (busStudyPermitApplicationDeclaration lbusStudyPermitApplicationDeclaration in ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationDeclaration)
                    {
                        lbusStudyPermitApplicationDeclaration.idoBase.study_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;
                        lbusStudyPermitApplicationDeclaration.idoBase.declaration_for_value = ibusPermitApplication.idoBase.Reference_Type;

                        blStudyPermitApplicationDeclaration lblStudyPermitApplicationDeclaration = new blStudyPermitApplicationDeclaration(lbusStudyPermitApplicationDeclaration);
                        lblStudyPermitApplicationDeclaration.SaveApplicationDeclaration();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entStudyPermitApplicationTermsAndConditionsList LoadTermsAndConditionsBasedonReferenceType()
        {

            entStudyPermitApplicationTermsAndConditionsList lentStudyPermitApplicationTermsAndConditionsList = new entStudyPermitApplicationTermsAndConditionsList();
            List<busStudyPermitApplicationTermsAndConditions> lstbusStudyPermitApplicationTermsAndConditions = new List<busStudyPermitApplicationTermsAndConditions>();
            try
            {
                if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                {
                    if (ibusPermitApplication.ibusStudyPermitApplication != null &&
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail != null
                        && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                        ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id > 0)
                    {
                        lstbusStudyPermitApplicationTermsAndConditions = dlBase.Select<busStudyPermitApplicationTermsAndConditions>(
                                    new string[] { "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                    new object[] { ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id, ibusPermitApplication.idoBase.Reference_Type }).ToList();

                    }
                }
                if (lstbusStudyPermitApplicationTermsAndConditions == null || lstbusStudyPermitApplicationTermsAndConditions.Count == 0)
                {
                    string Is_qualified = "N";
                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllTersmAndConditionsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                       new object[] { ibusPermitApplication.idoBase.Reference_Type,ibusPermitApplication.idoBase.permit_type_value,"NEW", "REGLR", Is_qualified,
                           ibusPermitApplication.idoBase.permit_type_value });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            List<busMasterApplicationDeclaration> lstbusMasterApplicationDeclaration = blBase.GetList<busMasterApplicationDeclaration>(ldtset.Tables[0]).ToList();


                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busStudyPermitApplicationTermsAndConditions lbusStudyPermitApplicationTermsAndConditions = new busStudyPermitApplicationTermsAndConditions();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_TERMS_AND_CONDITIONS_ID"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationTermsAndConditions.idoBase.permit_master_application_terms_and_conditions_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_TERMS_AND_CONDITIONS_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationTermsAndConditions.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationTermsAndConditions.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusStudyPermitApplicationTermsAndConditions.Add(lbusStudyPermitApplicationTermsAndConditions);
                            }

                        }
                    }
                }

                if (lstbusStudyPermitApplicationTermsAndConditions != null && lstbusStudyPermitApplicationTermsAndConditions.Count > 0)
                {
                    foreach (var obj in lstbusStudyPermitApplicationTermsAndConditions)
                    {
                        lentStudyPermitApplicationTermsAndConditionsList.PlstentStudyPermitApplicationTermsAndConditions.Add(obj.GetProto());
                    }
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentStudyPermitApplicationTermsAndConditionsList;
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
                            //visiitor visa application
                            ErrorLog.Instance.WriteErrorLog("visiitor visa application");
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
                            ErrorLog.Instance.WriteErrorLog("ibusStudyPermitApplicationPrimaryApplicantDetail");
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
                                                        .Where(x => x.idoBase.study_permit_application_document_id == documents.idoBase.study_permit_application_document_id
                                                        && documents.idoBase.document_for_source_id == ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id).ToList();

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
                                    List<busStudyPermitApplicationDocumentsDetail> llstApplicationDocDetaill = new List<busStudyPermitApplicationDocumentsDetail>();
                                    llstApplicationDocDetaill = blBase.GetList<busStudyPermitApplicationDocumentsDetail>(ldtset.Tables[30]).ToList();

                                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusrequiredinfoStudypermitdocuments != null && llstApplicationDocDetaill != null)
                                    {
                                        ibusPermitApplication.ibusStudyPermitApplication.ibusrequiredinfoStudypermitdocuments.ilstbusStudyPermitApplicationDocumentsDetail =
                                            llstApplicationDocDetaill.Where(x => x.idoBase.study_permit_application_document_id ==
                                            ibusPermitApplication.ibusStudyPermitApplication.ibusrequiredinfoStudypermitdocuments.idoBase.study_permit_application_document_id).ToList();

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
                                                        string firstReplacement = ReplaceFirstOccurrence(obj.idoBase.reason_description, "<span></span>", obj.idoBase.section_suffix_1);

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
                        CheckPermitStatusValue();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        static string ReplaceFirstOccurrence(string text, string oldValue, string newValue)
        {
            int index = text.IndexOf(oldValue);
            if (index < 0)
            {
                return text; // Return the original text if the oldValue is not found
            }
            return text.Substring(0, index) + newValue + text.Substring(index + oldValue.Length);
        }

        public void SetRejectedApplicationNUmber()
        {
            try
            {
                if (ibusPermitApplication.idoBase.original_permit_application_id > 0)
                {
                    cdoPermitApplication lcdoPermitApplication = dlBase.Select<cdoPermitApplication>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { ibusPermitApplication.idoBase.original_permit_application_id }).FirstOrDefault();
                    if (lcdoPermitApplication != null)
                    {
                        ibusPermitApplication.idoBase.rejected_application_number = lcdoPermitApplication.permit_application_no;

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

        public entDDLData LoadstudyPermitDiclaimerEligibilityList()
        {
            entDDLData lentDDLData = new entDDLData();
            entDDL lentDDLl = new entDDL();
            try
            {
                string Is_qualified = "N";

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadVisitorsVisaEligibilityBasedOnReferTypefromMaster",
               new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED" },
                    new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    entDDL lentDDL = new entDDL().SetDDLValuefromDataTableForVisitorsVisaEligibility("primaryApplicant", ldtset.Tables[0]);

                    if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.sponsership_type_value == "SPONS")
                    {
                        lentDDLl.Key = "primaryApplicant";
                        // Filter out items with the specific constant text
                        lentDDLl.Value.AddRange(lentDDL.Value.Where(x => x.Constant != "Letter from sponsor, Copy of confirmed return air ticket/Bond and Current Financial Statement (Self-sponsored).").ToList());
                    }
                    else
                    {
                        lentDDLl.Key = "primaryApplicant";
                        // Filter out items with the specific constant text
                        lentDDLl.Value.AddRange(lentDDL.Value.Where(x => x.Constant != "Scholarship Letter (sponsored students).").ToList());
                    }

                    lentDDLData.Data.Add(lentDDLl);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentDDLData;
        }

        public entDDLData LoadstudyPermitDiclaimerDocumentsList()
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string Is_qualified = "N";
                string reference_type = string.Empty;
                if (ibusPermitApplication.idoBase.permit_type_value == "STUPT")
                {
                    reference_type = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.sponsership_type_value;
                }
                else
                {
                    reference_type = "PRIAP";
                }

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@STR_DOB" },
                 new object[] { reference_type, ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "", ibusPermitApplication.idoBase.ReferenceDOB });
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

        public void SaveApplicationTermsAndConditions()
        {
            try
            {
                if (ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationTermsAndConditions != null && ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationTermsAndConditions.Count > 0)
                {
                    foreach (busStudyPermitApplicationTermsAndConditions lbusStudyPermitApplicationTermsAndConditions in ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationTermsAndConditions)
                    {
                        lbusStudyPermitApplicationTermsAndConditions.idoBase.study_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.study_permit_application_primary_applicant_detail_id;
                        lbusStudyPermitApplicationTermsAndConditions.idoBase.declaration_for_value = ibusPermitApplication.idoBase.Reference_Type;

                        blStudyPermitApplicationTermsAndConditions lblStudyPermitApplicationTermsAndConditions = new blStudyPermitApplicationTermsAndConditions(lbusStudyPermitApplicationTermsAndConditions);
                        lblStudyPermitApplicationTermsAndConditions.SaveApplicationTermsAndConditions();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public busPermitApplication LoadPermitApplicationBystudyPermitApplicationId(long studyPermitApplicationId)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                string query = "select per.* from APP_PERMIT_APPLICATION per with(nolock) join APP_STUDY_PERMIT_APPLICATION wrk with(nolock)\r\non wrk.PERMIT_APPLICATION_ID=per.PERMIT_APPLICATION_ID \r\nwhere STUDY_PERMIT_APPLICATION_ID=@STUDY_PERMIT_APPLICATION_ID";

                lbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "@STUDY_PERMIT_APPLICATION_ID" }, new object[] { studyPermitApplicationId }).FirstOrDefault();
            }

            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusPermitApplication;
        }

        public entStudyPermitApplicationDocumentsList LoadDocumentBasedonReferenceTypeAfterDelete(long studyPermitApplicationId, long sourceId, string sourceValue)
        {
            entStudyPermitApplicationDocumentsList lstentStudyPermitApplicationDocumentsList = new entStudyPermitApplicationDocumentsList();
            List<busStudyPermitApplicationDocuments> lstbusStudyPermitApplicationDocuments = new List<busStudyPermitApplicationDocuments>();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (studyPermitApplicationId > 0)
                {
                    lstbusStudyPermitApplicationDocuments = LoadStudyPermitApplicationDocument(studyPermitApplicationId, sourceId, sourceValue);
                }
                ibusPermitApplication.idoBase.Reference_Type = sourceValue;
                LoadDocumentfromMasterConfig(lstbusStudyPermitApplicationDocuments);

                if (lstbusStudyPermitApplicationDocuments != null && lstbusStudyPermitApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lstbusStudyPermitApplicationDocuments)
                    {
                        lstentStudyPermitApplicationDocumentsList.PlstentStudyPermitApplicationDocuments.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstentStudyPermitApplicationDocumentsList;
        }

        public void LoadandRecalculateApplicationFees()
        {

            List<busStudyPermitApplicationFees> lstbusStudyPermitApplicationFees = new List<busStudyPermitApplicationFees>();
            List<busStudyPermitApplicationFees> llstbusStudyPermitApplicationFees = new List<busStudyPermitApplicationFees>();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    ibusPermitApplication.ibusStudyPermitApplication = dlBase.Select<busStudyPermitApplication>(
                    new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" },
                    new object[] { ibusPermitApplication.idoBase.permit_application_id }).LastOrDefault();

                    string Is_qualified = "N";


                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllFeesBasedOnReferenceTypefromMaster",
                                            new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID" },
                                          new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                        ibusPermitApplication.idoBase.permit_application_id});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        llstbusStudyPermitApplicationFees = dlBase.Select<busStudyPermitApplicationFees>(
                   new string[] { "STUDY_PERMIT_APPLICATION_ID" }, new string[] { "=" },
                    new object[] { ibusPermitApplication.ibusStudyPermitApplication.idoBase.study_permit_application_id }).ToList();

                        if (llstbusStudyPermitApplicationFees != null && llstbusStudyPermitApplicationFees.Count > 0)
                        {
                            foreach (busStudyPermitApplicationFees lbusWorkPermitApplicationFee in llstbusStudyPermitApplicationFees)
                            {
                                blStudyPermitApplicationFees lblStudyPermitApplicationFees = new blStudyPermitApplicationFees(lbusWorkPermitApplicationFee);
                                lbusWorkPermitApplicationFee.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                                lblStudyPermitApplicationFees.Open();
                                lblStudyPermitApplicationFees.HardDelete();
                            }
                        }



                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busStudyPermitApplicationFees lbusStudyPermitApplicationFees = new busStudyPermitApplicationFees();

                                lbusStudyPermitApplicationFees.idoBase.study_permit_application_id = ibusPermitApplication.ibusStudyPermitApplication.idoBase.study_permit_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.fee_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusStudyPermitApplicationFees.idoBase.total_fee = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                CalculateFeeAmount(ldtset, lbusStudyPermitApplicationFees, feeType);

                                lbusStudyPermitApplicationFees.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                blStudyPermitApplicationFees lblStudyPermitApplicationFees = new blStudyPermitApplicationFees(lbusStudyPermitApplicationFees);
                                lblStudyPermitApplicationFees.SaveStudyPermitApplicationFees();
                                lstbusStudyPermitApplicationFees.Add(lbusStudyPermitApplicationFees);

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
