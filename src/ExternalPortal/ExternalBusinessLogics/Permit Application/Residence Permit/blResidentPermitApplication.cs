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
using IBMSIntegrationEntity;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{

    [DataContract]
    [Serializable]
    public class blResidentPermitApplication : blPermitApplication
    {
        public blResidentPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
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


        public void CreateNewResidentPermitApplication()
        {
            try
            {
                ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.pending_submission_status_value;
                ibusPermitApplication.idoBase.applied_date = DateTime.Now;

                ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new srvMasterServiceUtility().CreateNewAddress();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


       

        public void SaveResidentPermitApplication()
        {
            try
            {
                blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(ibusPermitApplication);

                if (lblResidentPermitApplication != null)
                {
                    lblResidentPermitApplication.SavePermitApplication();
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
                        case PermitApplicationConstants.ResidentPermitSteps.PrimryApplicant:
                            {
                                SavePrimaryApplicantDetail();
                                break;
                            }
                        case PermitApplicationConstants.ResidentPermitSteps.PassportrDetail:
                            {
                                SavePrimaryApplicantpassportDetail();
                                break;
                            }
                        case PermitApplicationConstants.ResidentPermitSteps.ApplicantAddressDetails:
                            {
                                SaveResidentPermitPrimaryApplicantAddressDetails();
                                break;
                            }
                        case PermitApplicationConstants.ResidentPermitSteps.ApplicantDependentsDetails:
                            {
                                SaveResidentPermitApplicationPrimaryApplicantDetails();
                                break;
                            }

                        case PermitApplicationConstants.ResidentPermitSteps.ApplicantAssuredIncomeDetails:
                            {
                                SaveResidentPermitApplicationPrimaryApplicantstayDetails();
                                break;
                            }

                        case PermitApplicationConstants.ResidentPermitSteps.ApplicantSpecialPurposeDetails:
                            {
                                SaveResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails();
                                break;
                            }
                        case PermitApplicationConstants.ResidentPermitSteps.AdditionalDetails:
                            {
                                SaveResidentPermitAdditionalInfo();
                                break;
                            }
                        case PermitApplicationConstants.ResidentPermitSteps.requiredInfo:
                            {
                                SaveResidentPermitRequiredInfoComments();
                                break;
                            }
                        case PermitApplicationConstants.StudyPermitSteps.PIDocumentDetails:
                            {
                                SaveResidentPermitPiUpliftDocumentInfo();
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

        private void SaveResidentPermitPiUpliftDocumentInfo()
        {
            try
            {
                Save();
                if (ibusPermitApplication.idoBase.is_pi_uplift_applied == "Y")
                {
                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments != null && ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.idoBase != null)
                    {

                        ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                        ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.resident_permit_category;
                        ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                        ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_PI_uplift;

                        ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                        ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;
                        ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.idoBase.resident_permit_application_id = ibusPermitApplication.ibusResidentPermitApplication.idoBase.resident_permit_application_id;

                        blResidentPermitApplicationDocuments lblResidentPermitApplicationDocuments = new blResidentPermitApplicationDocuments(ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments);
                        lblResidentPermitApplicationDocuments.SaveResidentPermitApplicationDocuments();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails != null &&
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails.idoBase != null)
                {
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails.idoBase.resident_permit_application_primary_applicant_detail_id =
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;

                    blResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails lblResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails = new blResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails);
                    lblResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails.SavePrimaryApplicantSpecialPurposeDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveResidentPermitApplicationPrimaryApplicantstayDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji != null &&
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji.idoBase != null)
                {
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji.idoBase.resident_permit_application_primary_applicant_detail_id =
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;

                    blResidentPermitApplicationPrimaryApplicantDetailsStayInFiji lblResidentPermitApplicationPrimaryApplicantDetailsStayInFiji = new blResidentPermitApplicationPrimaryApplicantDetailsStayInFiji(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji);
                    lblResidentPermitApplicationPrimaryApplicantDetailsStayInFiji.SaveResidentPermitApplicationPrimaryApplicantDetailsStayInFiji();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveResidentPermitRequiredInfoComments()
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
                        if (ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusResidentPermitApplicationDocuments.Count > 0 && ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusResidentPermitApplicationDocuments != null)
                        {
                            foreach (var obj in ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusResidentPermitApplicationDocuments)
                            {
                                blResidentPermitApplicationDocuments lblResidentPermitApplicationDocuments = new blResidentPermitApplicationDocuments(obj);
                                lblResidentPermitApplicationDocuments.SaveResidentPermitApplicationDocuments();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void SaveResidentPermitAdditionalInfo()
        {
            try
            {
                blResidentPermitApplicationInformation lblResidentPermitApplicationInformation = new blResidentPermitApplicationInformation(ibusPermitApplication.ibusResidentPermitApplication);
                lblResidentPermitApplicationInformation.SaveResidentPermitApplicationApplication();

                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.idoBase != null)
                {

                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.resident_permit_category;
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;

                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.idoBase.resident_permit_application_id = ibusPermitApplication.ibusResidentPermitApplication.idoBase.resident_permit_application_id;

                    blResidentPermitApplicationDocuments lblResidentPermitApplicationDocuments = new blResidentPermitApplicationDocuments(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments);
                    lblResidentPermitApplicationDocuments.SaveResidentPermitApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        public void SaveResidentPermitApplicationPrimaryApplicantDetails()
        {
            try
            {
                //ValidateMandatoryFieldsOfResidentPermitApplicationPrimaryApplicantDetail();
                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blResidentPermitApplicationPrimaryApplicantDetail lblResidentPermitApplicationPrimaryApplicantDetail = new blResidentPermitApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail);
                    lblResidentPermitApplicationPrimaryApplicantDetail.SaveResidentPermitApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void SaveResidentPermitPrimaryApplicantAddressDetails()
        {
            try
            {
                if (ibusPermitApplication.ibusResidentPermitApplication.idoBase.resident_permit_application_id > 0 &&
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientResidentialAddress != null &&
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientPostalAddress != null &&
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress != null &&
                     ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress != null)
                {
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientResidentialAddress);
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientPostalAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientPostalAddress);
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress);
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = SavePrimaryApplicantAddress(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress);


                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientPostalAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientPostalAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientPostalAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new Master.Entity.entAddress();
                    }
                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress.AddressId > 0)
                    {
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress.AddressId;
                    }
                    else
                    {
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new Master.Entity.entAddress();
                    }

                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        blResidentPermitApplicationPrimaryApplicantDetail lblResidentPermitApplicationPrimaryApplicantDetail = new blResidentPermitApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail);
                        lblResidentPermitApplicationPrimaryApplicantDetail.SaveResidentPermitApplicationPrimaryApplicantDetail();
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
                    base.SaveResidentPermitPrimaryApplicantDetail();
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
                ValidatePassportnumberforResidentPermitpendingApplication();

                ValidatePrimaryApplicanrDetailsWithPrincipleDetails();

                if (ibusPermitApplication.idoBase != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        base.SaveResidentPermitApplicationPrimaryApplicantPassportDetail();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal virtual void ValidatePassportnumberforResidentPermitpendingApplication()
        {
            if (ibusPermitApplication.errorMsgList == null)
                ibusPermitApplication.errorMsgList = new List<uMessage>();
            try
            {
                DataSet ldt = dlBase.SelectSP("APP_SP_VALIDATE_RESIDENT_PENDING_APPLICATION_for_PASSPORTNUMBER",
                new string[] { "@PASSPORT_NUMBER", "@NATIONALITY_VALUE", "@RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                new object[] {ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.nationality_value,
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id});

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
                throw ex;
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
                    ValidateGivenPermitPassportDetails(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value);
                }
                if (string.Equals(ibusPermitApplication.idoBase.application_type_value, PermitApplicationConstants.PermitApplication.Application_New)
                   && ApplicationWrapper.IsValidateToBeCheck(PermitApplicationConstants.PermitApplication.PermitApplicationConfigIDForDMS,
                   PermitApplicationConstants.PermitApplication.PermitApplicationConfigValueforDMS,
                   PermitApplicationConstants.PermitApplication.ISExistingPermitValidation))
                {
                    ValidateResidentPermitNationality(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception("Border Management service is down.Please Contact Adminstrator");
            }

        }

        public void ValidateResidentPermitNationality(string passportNo, string nationality)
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


        public entResidentPermitApplicationDeclarationList LoadApplicationDeclarationBasedonReferenceType()
        {
            entResidentPermitApplicationDeclarationList lentResidentPermitApplicationDeclarationList = new entResidentPermitApplicationDeclarationList();
            List<busResidentPermitApplicationDeclaration> lstbusResidentPermitApplicationDeclaration = new List<busResidentPermitApplicationDeclaration>();
            try
            {
                if (ibusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplicationType.StudentPermit)
                {
                    // ibusPermitApplication.idoBase.Reference_Type = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.sponsership_type_value;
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

                if (ibusPermitApplication.ibusResidentPermitApplication != null &&
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail != null
                    && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                {
                    lstbusResidentPermitApplicationDeclaration = dlBase.Select<busResidentPermitApplicationDeclaration>(
                                new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" },
                                new object[] { ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id }).ToList();

                }

                if (lstbusResidentPermitApplicationDeclaration == null || lstbusResidentPermitApplicationDeclaration.Count == 0)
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
                                busResidentPermitApplicationDeclaration lbusResidentPermitApplicationDeclaration = new busResidentPermitApplicationDeclaration();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationDeclaration.idoBase.permit_master_application_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();

                                    if (lbusResidentPermitApplicationDeclaration.idoBase.declaration != null && lbusResidentPermitApplicationDeclaration.idoBase.declaration.Contains("{0}") && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail != null &&
                                   ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                                   ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.given_names != null &&
                                   ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.surname != null)
                                    {
                                        string FUllName = "<b>" + ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                                            ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.surname + "</b>";
                                        lbusResidentPermitApplicationDeclaration.idoBase.declaration = string.Format(lbusResidentPermitApplicationDeclaration.idoBase.declaration, FUllName);
                                    }
                                    if (lbusResidentPermitApplicationDeclaration.idoBase.declaration != null && lbusResidentPermitApplicationDeclaration.idoBase.declaration.Contains("{1}"))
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
                                        lbusResidentPermitApplicationDeclaration.idoBase.declaration = lbusResidentPermitApplicationDeclaration.idoBase.declaration.Replace("{1}", ContactName);
                                    }
                                    if (lbusResidentPermitApplicationDeclaration.idoBase.declaration != null && lbusResidentPermitApplicationDeclaration.idoBase.declaration.Contains("{2}"))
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
                                        lbusResidentPermitApplicationDeclaration.idoBase.declaration = lbusResidentPermitApplicationDeclaration.idoBase.declaration.Replace("{2}", Position_Name);

                                    }
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lbusResidentPermitApplicationDeclaration.idoBase.is_application_declaration = lDataRow["IS_APPLICATION_DECLARATION"].ToString();
                                lbusResidentPermitApplicationDeclaration.idoBase.is_document_required = lDataRow["IS_DOCUMENT_REQUIRED"].ToString();
                                lstbusResidentPermitApplicationDeclaration.Add(lbusResidentPermitApplicationDeclaration);
                            }

                        }
                    }
                }


                if (lstbusResidentPermitApplicationDeclaration != null && lstbusResidentPermitApplicationDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusResidentPermitApplicationDeclaration)
                    {

                        if (obj.idoBase.is_mandatory == MasterConstants.YesConst)
                        {
                            if (obj.idoBase.declaration != null && obj.idoBase.declaration.Contains("<b>") && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.given_names != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.surname != null)
                            {
                                string pattern = @"<b>(.*?)</b>";

                                string FUllName = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.surname;

                                obj.idoBase.declaration = Regex.Replace(obj.idoBase.declaration, pattern, $"<b>{FUllName}</b>");
                            }

                        }

                        lentResidentPermitApplicationDeclarationList.PlstentResidentPermitApplicationDeclaration.Add(obj.GetProto());
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentResidentPermitApplicationDeclarationList;
        }

        public entResidentPermitApplicationCharactorDeclarationList LoadResidentPermitCharactorDeclarationBasedonReferenceType()
        {
            long sourceid = 0;
            string sourcetype = string.Empty;
            entResidentPermitApplicationCharactorDeclarationList lstentResidentPermitApplicationCharactorDeclarationList = new entResidentPermitApplicationCharactorDeclarationList();
            List<busResidentPermitApplicationCharactorDeclaration> lstbusResidentPermitApplicationCharactorDeclaration = new List<busResidentPermitApplicationCharactorDeclaration>();
            try
            {
                if (ibusPermitApplication.ibusResidentPermitApplication != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail != null &&
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        sourceid = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.idoBase.permit_application_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }



                    lstbusResidentPermitApplicationCharactorDeclaration = dlBase.Select<busResidentPermitApplicationCharactorDeclaration>(
                                new string[] { "DECLARATION_SOURCE_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                new object[] { sourceid, sourcetype }).ToList();
                }

                if (lstbusResidentPermitApplicationCharactorDeclaration == null || lstbusResidentPermitApplicationCharactorDeclaration.Count == 0)
                {
                    string Is_qualified = "N";
                    string permit_type_value = string.Empty;

                    if (ibusPermitApplication.idoBase.permit_type_value == "RPASI" || ibusPermitApplication.idoBase.permit_type_value == "COEXT")
                    {
                        permit_type_value = ibusPermitApplication.idoBase.permit_type_value;
                    }
                    else
                    {
                        permit_type_value = ibusPermitApplication.ibusResidentPermitApplication.idoBase.special_purpose_value;
                    }

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllCharactorDeclarationBasedOnReferenceTypefromMaster", new string[]
                    { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                      new object[] { permit_type_value, "NEW", "REGLR", Is_qualified, ibusPermitApplication.idoBase.permit_type_value });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {

                            if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                                {
                                    busResidentPermitApplicationCharactorDeclaration lbusResidentPermitApplicationCharactorDeclaration = new busResidentPermitApplicationCharactorDeclaration();

                                    if (lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"] != DBNull.Value)
                                    {
                                        lbusResidentPermitApplicationCharactorDeclaration.idoBase.permit_master_character_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"].ToString());
                                    }
                                    if (lDataRow["DECLARATION"] != DBNull.Value)
                                    {
                                        lbusResidentPermitApplicationCharactorDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                    }
                                    if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                    {
                                        lbusResidentPermitApplicationCharactorDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                    }
                                    lstbusResidentPermitApplicationCharactorDeclaration.Add(lbusResidentPermitApplicationCharactorDeclaration);
                                }
                            }
                        }
                    }
                }


                if (lstbusResidentPermitApplicationCharactorDeclaration != null && lstbusResidentPermitApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusResidentPermitApplicationCharactorDeclaration)
                    {
                        lstentResidentPermitApplicationCharactorDeclarationList.PstentResidentPermitApplicationCharactorDeclaration.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstentResidentPermitApplicationCharactorDeclarationList;
        }

        public void LoadCharactorDeclarationComments()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail != null
                    && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments != null &&
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                {
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments.
                        idoBase.resident_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;

                    blResidentPermitApplicationCharactorDeclarationComments lblResidentPermitApplicationCharactorDeclarationComments = new blResidentPermitApplicationCharactorDeclarationComments(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments);
                    // ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments = lblResidentPermitApplicationCharactorDeclarationComments.LoadCharactorDeclarationComments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SubmitResidentPermitApplication()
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
                        DeleteApplicantDependentDetails();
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
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        // delete dependent details if is_dependent_is_include == N after giving details
        public void DeleteApplicantDependentDetails()
        {
            try
            {
                if(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_family_member_included_in_application != "Y")
                {
                    //delete dependent document details
                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null &&
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                    {
                        foreach (var obj in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails)
                        {
                            if (obj.idoBase != null && obj.idoBase.resident_permit_application_primary_applicant_dependent_details_id > 0)
                            {
                                    DataSet lstChilds = dlBase.SelectSP("APP_SP_DeleteResidentPermitDependentChilds",
                             new string[] { "@RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DEPENDENTS_DETAIL_ID" }, new object[] { obj.idoBase.resident_permit_application_primary_applicant_dependent_details_id });

                                blResidentPermitApplicationPrimaryApplicantDependentDetails lblResidentPermitApplicationPrimaryApplicantDependentDetails = new blResidentPermitApplicationPrimaryApplicantDependentDetails(obj);
                                lblResidentPermitApplicationPrimaryApplicantDependentDetails.DeleteResidentPermitApplicationPrimaryApplicantDependents();
                            }
                        }
                    }
                }

                if(ibusPermitApplication.idoBase.did_you_overstay_with_existing_permit == "N" || string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.did_you_overstay_with_existing_permit))
                {
                    if(ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments != null && ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.idoBase != null)
                    {
                        if(ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.ilstbusResidentPermitApplicationDocumentDetail != null && ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.ilstbusResidentPermitApplicationDocumentDetail.Count > 0)
                        {
                            foreach(var obj in ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.ilstbusResidentPermitApplicationDocumentDetail)
                            {
                                blResidentPermitApplicationDocumentDetail lblResidentPermitApplicationDocumentDetail = new blResidentPermitApplicationDocumentDetail(obj);
                                lblResidentPermitApplicationDocumentDetail.DeleteResidentPermitAppDocumentFile();
                                lblResidentPermitApplicationDocumentDetail.DeleteResidentPermitAppDocumentDetail();
                            }
                            blResidentPermitApplicationDocuments lblResidentPermitApplicationDocuments = new blResidentPermitApplicationDocuments(ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments);
                            lblResidentPermitApplicationDocuments.DeleteResidentPermitApplicationDocuments();
                        } 
                    }
                }

                if (ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_additional_info_include == "N" || string.IsNullOrWhiteSpace(ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_additional_info_include))
                {
                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.idoBase != null)
                    {
                        if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail.Count > 0)
                        {
                            foreach (var obj in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail)
                            {
                                blResidentPermitApplicationDocumentDetail lblResidentPermitApplicationDocumentDetail = new blResidentPermitApplicationDocumentDetail(obj);
                                lblResidentPermitApplicationDocumentDetail.DeleteResidentPermitAppDocumentFile();
                                lblResidentPermitApplicationDocumentDetail.DeleteResidentPermitAppDocumentDetail();
                            }
                            blResidentPermitApplicationDocuments lblResidentPermitApplicationDocuments = new blResidentPermitApplicationDocuments(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments);
                            lblResidentPermitApplicationDocuments.DeleteResidentPermitApplicationDocuments();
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
                        if (DateTime.Now > ibusPermitApplication.idoBase.appeal_submit_till_date)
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

        private void SendEmailForSucessfullSubmission()
        {
            try
            {
                string PrimaryContactMail1 = "";
                string ContactName = "";
                string CC_EMAIL = "";

                busIndividualUser lbusIndividualUser = new busIndividualUser();
                busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
                busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
                busEmbassy lbusEmbassy = new busEmbassy();
                busInstitution lbusInstitution = new busInstitution();
                busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
                busAgentContact lbusAgentContact = new busAgentContact();
                busEmployer lbusEmployer = new busEmployer();
                busAgent lbusAgent = new busAgent();


                ////string ccmailids = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id;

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
                    ContactName = lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.last_name;

                    CC_EMAIL = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id;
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

                    PrimaryContactMail1 = lbusEmbassyContacts.idoBase.verified_email_id;                

                    if (!string.IsNullOrWhiteSpace(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id))
                    {
                        CC_EMAIL = string.Concat(lbusEmbassy.idoBase.email_id,
                                 string.IsNullOrEmpty(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id) ? "" : "," + ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id);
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

                    PrimaryContactMail1 = lbusInstitutionContacts.idoBase.verified_email_id;

                    if (!string.IsNullOrWhiteSpace(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id))
                    {
                        CC_EMAIL = string.Concat(lbusInstitution.idoBase.email_id,
                                 string.IsNullOrEmpty(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id) ? "" : "," + ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id);
                    }
                }

                else if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value)
                {
                    lbusEmployerContacts = new busEmployerContacts()
                    {
                        idoBase = new cdoEmployerContacts()
                        {
                            employer_contact_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blEmployerContacts(lbusEmployerContacts).Refresh();

                    lbusEmployer = new busEmployer()
                    {
                        idoBase = new cdoEmployer()
                        {
                            employer_id = lbusEmployerContacts.idoBase.employer_id
                        }
                    };

                    new blEmployer(lbusEmployer).Refresh();

                    PrimaryContactMail1 = lbusEmployerContacts.idoBase.verified_email_id;

                    if (!string.IsNullOrWhiteSpace(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id))
                    {
                        CC_EMAIL = string.Concat(lbusEmployer.idoBase.email_id,
                                 string.IsNullOrEmpty(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id) ? "" : "," + ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id);
                    }
                }

                else if (ibusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
                {
                    lbusAgentContact = new busAgentContact()
                    {
                        idoBase = new cdoAgentContact()
                        {
                            agent_contact_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blAgentContact(lbusAgentContact).Refresh();

                    lbusEmployer = new busEmployer()
                    {
                        idoBase = new cdoEmployer()
                        {
                            employer_id = ibusPermitApplication.idoBase.applied_for_employer_id
                        }
                    };

                    new blEmployer(lbusEmployer).Refresh();

                    PrimaryContactMail1 = lbusAgentContact.idoBase.verified_email_id;

                    if (!string.IsNullOrWhiteSpace(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id))
                    {
                        CC_EMAIL = string.Concat(lbusEmployer.idoBase.email_id,
                                 string.IsNullOrEmpty(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id) ? "" : "," + ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.email_id);
                    }
                }

                if (!string.IsNullOrWhiteSpace(PrimaryContactMail1))
                {
                    List<string> paramerters = GetParametersForApplicationSumbissionEmail(ibusPermitApplication, lbusIndividualUser, lbusEmbassyContacts, lbusInstitutionContacts,lbusEmployerContacts,lbusAgentContact);


                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(PrimaryContactMail1, paramerters, EmailTemplatesConstants.ResidentPermitApplicationSubmmitted, ibusPermitApplication.userInfo, null, CC_EMAIL);

                    InsertPermitApplicationEmailHistory(lcdoCommunicationTracking, ibusPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForApplicationSumbissionEmail(busPermitApplication abusPermitApplication, busIndividualUser abusIndividualUser,
            busEmbassyContacts abusEmbassyContacts, busInstitutionContacts abusInstitutionContacts, busEmployerContacts abusEmployerContacts, busAgentContact abusAgentContact)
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

                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value)
                {
                    if (abusEmployerContacts != null)
                    {

                        individual_User_Name = string.Concat(abusEmployerContacts.idoBase.contact_first_name + "  " + abusEmployerContacts.idoBase.contact_sur_name);
                    }
                }

                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
                {
                    if (abusAgentContact != null)
                    {
                        individual_User_Name = string.Concat(abusAgentContact.idoBase.contact_first_name + "  " + abusAgentContact.idoBase.contact_sur_name);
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

                if (abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null &&
                    abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                {
                    dependentCount = abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count().ToString();
                }

                lststring.Add(permitType);
                string fullname = abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.given_names + "  " + abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.surname;
                lststring.Add(fullname);
                lststring.Add(ibusPermitApplication.idoBase.permit_application_no);
                lststring.Add(individual_User_Name);
                lststring.Add(ibusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                lststring.Add(fullname);
                lststring.Add(abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.passport_number);
                lststring.Add(dependentCount);
                lststring.Add("");

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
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
                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_dependent_include_in_principal_applicant == "Y" || ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_applicant_included_in_principle_application == "Y")
                    {
                        ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_regional_country = ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_applicant_included_in_principle_application;
                    }


                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_still_deponds_on_principal_applicant == "Y")
                    {
                        ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_regional_country = "N";
                    }

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadResidentPermitFeesBasedOnTypefromMaster",
                        new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID", "@REGIONAL_COUNTRY" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id,ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_regional_country});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        ibusPermitApplication.ibusResidentPermitApplication.ilstbusResidentPermitApplicationFees = new List<busResidentPermitApplicationFees>();

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busResidentPermitApplicationFees lbusResidentPermitApplicationFees = new busResidentPermitApplicationFees();

                                lbusResidentPermitApplicationFees.idoBase.resident_permit_application_id = ibusPermitApplication.ibusResidentPermitApplication.idoBase.resident_permit_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.fee_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.total_fee = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }

                                if (lDataRow["DECLARATION_FOR_VALUE"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.declaration_for_value = Convert.ToString(lDataRow["DECLARATION_FOR_VALUE"]);
                                }

                                CalculateFeeAmount(ldtset, lbusResidentPermitApplicationFees, feeType, lbusResidentPermitApplicationFees.idoBase.declaration_for_value, ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_family_member_included_in_application);


                                if(lbusResidentPermitApplicationFees.idoBase.declaration_for_value == "DEPEN" && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_family_member_included_in_application != "Y")
                                {
                                    continue;
                                }
                                blResidentPermitApplicationFees lblResidentPermitApplicationFees = new blResidentPermitApplicationFees(lbusResidentPermitApplicationFees);
                                lbusResidentPermitApplicationFees.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                lblResidentPermitApplicationFees.SaveResidentPermitApplicationFees();

                                ibusPermitApplication.ibusResidentPermitApplication.ilstbusResidentPermitApplicationFees.Add(lbusResidentPermitApplicationFees);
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

        private static void CalculateFeeAmount(DataSet ldtset, busResidentPermitApplicationFees abusResidentPermitApplicationFees, string feeType, string declaration_for_value, string is_family_member_included_in_application)
        {
            int dependent_count_for_fees = 0;
            try
            {
                decimal Fee_Amount = abusResidentPermitApplicationFees.idoBase.fee_amount;

                if (!string.IsNullOrWhiteSpace(declaration_for_value) && string.Equals(declaration_for_value, "DEPEN"))
                {
                    int Total_Dependents = 0;

                    if (ldtset.Tables[0] != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        Total_Dependents = Convert.ToInt32(ldtset.Tables[1].Rows[0][0]);
                    }

                    if (is_family_member_included_in_application == "Y")
                    {
                        dependent_count_for_fees = Total_Dependents;
                    }
                    else
                    {
                        dependent_count_for_fees = 0;
                        abusResidentPermitApplicationFees.idoBase.total_fee = 0;
                    }


                    Fee_Amount = Fee_Amount * dependent_count_for_fees;
                }

                if (abusResidentPermitApplicationFees.idoBase.tax_percentage > 0)
                {
                    abusResidentPermitApplicationFees.idoBase.tax_amount = (Fee_Amount) * (abusResidentPermitApplicationFees.idoBase.tax_percentage / 100);
                }
                else
                {
                    abusResidentPermitApplicationFees.idoBase.tax_amount = 0;
                }

                abusResidentPermitApplicationFees.idoBase.fee_amount = Math.Round(Fee_Amount, 2);
               // abusResidentPermitApplicationFees.idoBase.tax_amount = Math.Round(abusResidentPermitApplicationFees.idoBase.tax_amount, 2);
               // abusResidentPermitApplicationFees.idoBase.total_fee = abusResidentPermitApplicationFees.idoBase.fee_amount + abusResidentPermitApplicationFees.idoBase.tax_amount;

                abusResidentPermitApplicationFees.idoBase.total_fee = Math.Round(abusResidentPermitApplicationFees.idoBase.total_fee, 2);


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
                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationCharactorDeclaration != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (busResidentPermitApplicationCharactorDeclaration lbusResidentPermitApplicationCharactorDeclaration in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationCharactorDeclaration)
                    {
                        lbusResidentPermitApplicationCharactorDeclaration.idoBase.declaration_source_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;
                        lbusResidentPermitApplicationCharactorDeclaration.idoBase.declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;

                        blResidentPermitApplicationCharactorDeclaration lblResidentPermitApplicationCharactorDeclaration = new blResidentPermitApplicationCharactorDeclaration(lbusResidentPermitApplicationCharactorDeclaration);
                        lblResidentPermitApplicationCharactorDeclaration.SaveCharacterDeclaration();
                    }
                }


                //Character Declaration Comments
                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments != null && !string.IsNullOrWhiteSpace(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments.idoBase.comments))
                {
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments.idoBase.resident_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments.idoBase.declaration_source_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;

                    blResidentPermitApplicationCharactorDeclarationComments lblResidentPermitApplicationCharactorDeclarationComments = new blResidentPermitApplicationCharactorDeclarationComments(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments);
                    lblResidentPermitApplicationCharactorDeclarationComments.SaveDeclarationComment();
                }
                else
                {
                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments.idoBase.resident_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;

                    //blResidentPermitApplicationCharactorDeclarationComments lblResidentPermitApplicationCharactorDeclarationComments = new blResidentPermitApplicationCharactorDeclarationComments(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments);
                    //lblResidentPermitApplicationCharactorDeclarationComments.DeleteResidentPermitApplicationCharactorDeclarationComments();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public entAddress SaveAddress(entAddress aentAddress)
        //{
        //    try
        //    {
        //        if (aentAddress != null)
        //        {
        //            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
        //            aentAddress = lExternalServiceLogics.SavePortalAddress(aentAddress);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw ex;
        //    }

        //    return aentAddress;
        //}

        public entResidentPermitApplicationDocumentsList LoadDocumentBasedonReferenceType(long RESIDENT_PERMIT_application_id)
        {
            entResidentPermitApplicationDocumentsList lentResidentPermitApplicationDocumentsList = new entResidentPermitApplicationDocumentsList();
            lentResidentPermitApplicationDocumentsList.PlstentResidentPermitApplicationDocuments.Clear();
            try
            {
                List<busResidentPermitApplicationDocuments> lstbusResidentPermitApplicationDocuments = new List<busResidentPermitApplicationDocuments>();

                if (RESIDENT_PERMIT_application_id > 0)
                {
                    lstbusResidentPermitApplicationDocuments = LoadbusDocumentBasedonReferenceType(RESIDENT_PERMIT_application_id);
                    if (lstbusResidentPermitApplicationDocuments != null && lstbusResidentPermitApplicationDocuments.Count > 0)
                    {
                        entDDL lentDDL = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);
                        foreach (var obj in lstbusResidentPermitApplicationDocuments)
                        {
                            obj.ientDDLClass = lentDDL.Value.Where(x => x.Constant == obj.idoBase.document_type_value).FirstOrDefault();
                            lentResidentPermitApplicationDocumentsList.PlstentResidentPermitApplicationDocuments.Add(obj.GetProto());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentResidentPermitApplicationDocumentsList;
        }

        public List<busResidentPermitApplicationDocuments> LoadbusDocumentBasedonReferenceType(long RESIDENT_PERMIT_application_id)
        {
            List<busResidentPermitApplicationDocuments> lstbusResidentPermitApplicationDocuments = new List<busResidentPermitApplicationDocuments>();
            try
            {
                long sourceid = 0;
                string sourcetype = string.Empty;
                if (RESIDENT_PERMIT_application_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.resident_permit_application_primary_applicant_dependent_details_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    lstbusResidentPermitApplicationDocuments = LoadResidentPermitApplicationDocument(RESIDENT_PERMIT_application_id, sourceid, sourcetype);

                }
                LoadDocumentfromMasterConfig(lstbusResidentPermitApplicationDocuments);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstbusResidentPermitApplicationDocuments;
        }

        private List<busResidentPermitApplicationDocuments> LoadResidentPermitApplicationDocument(long RESIDENT_PERMIT_application_id, long sourceid, string sourcetype)
        {
            List<busResidentPermitApplicationDocuments> lstbusResidentPermitApplicationDocuments = new List<busResidentPermitApplicationDocuments>();
            try
            {

                DataSet ldtset = dlBase.SelectSP("APP_SP_ResidentPermit_LoadDocumentsAndChild_New", new string[] { "@RESIDENT_PERMIT_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { RESIDENT_PERMIT_application_id, sourceid, sourcetype });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusResidentPermitApplicationDocuments = blBase.GetList<busResidentPermitApplicationDocuments>(ldtset.Tables[0]).ToList();


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busResidentPermitApplicationDocumentDetail> lstbusResidentPermitApplicationDocumentDetail = blBase.GetList<busResidentPermitApplicationDocumentDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusResidentPermitApplicationDocuments != null && lstbusResidentPermitApplicationDocuments.Count > 0)
                        {
                            if (lstbusResidentPermitApplicationDocumentDetail != null && lstbusResidentPermitApplicationDocumentDetail.Count > 0)
                            {
                                foreach (busResidentPermitApplicationDocuments lbusResidentPermitApplicationDocuments in lstbusResidentPermitApplicationDocuments)
                                {
                                    List<busResidentPermitApplicationDocumentDetail> llsbusResidentPermitApplicationDocumentDetail = lstbusResidentPermitApplicationDocumentDetail.Where(documnetid => documnetid.idoBase.resident_permit_application_document_id == lbusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id).ToList();


                                    if (llsbusResidentPermitApplicationDocumentDetail != null && llsbusResidentPermitApplicationDocumentDetail.Count > 0)
                                    {
                                        lbusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail = llsbusResidentPermitApplicationDocumentDetail;


                                        foreach (busResidentPermitApplicationDocumentDetail lbusResidentPermitApplicationDocumentDetail in lbusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail)
                                        {
                                            lbusResidentPermitApplicationDocumentDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusResidentPermitApplicationDocumentDetail.idoBase.document_file_id);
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
                throw ex;
            }
            return lstbusResidentPermitApplicationDocuments;
        }

        public void LoadDocumentfromMasterConfig(List<busResidentPermitApplicationDocuments> lstbusResidentPermitApplicationDocuments)
        {
            try
            {
                string Is_qualified = "N";
                string Permit_type_value = string.Empty;
                if (ibusPermitApplication.idoBase.permit_type_value == "RPASI" || ibusPermitApplication.idoBase.permit_type_value == "COEXT")
                {
                    Permit_type_value = ibusPermitApplication.idoBase.permit_type_value;
                }
                else
                {
                    Permit_type_value = ibusPermitApplication.ibusResidentPermitApplication.idoBase.special_purpose_value;
                }

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@STR_DOB" },
                 new object[] { ibusPermitApplication.idoBase.Reference_Type, Permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "", ibusPermitApplication.idoBase.ReferenceDOB });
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
                            if (!CheckTheDocumentAlreadyExists(lstbusResidentPermitApplicationDocuments, DocumentTypeValue, Mandatory))
                            {
                                busResidentPermitApplicationDocuments lbusResidentPermitApplicationDocuments = new busResidentPermitApplicationDocuments();
                                lbusResidentPermitApplicationDocuments.idoBase.resident_permit_application_id = ibusPermitApplication.ibusResidentPermitApplication.idoBase.resident_permit_application_id;
                                lbusResidentPermitApplicationDocuments.idoBase.document_for_value = ibusPermitApplication.idoBase.Reference_Type;

                                if (!string.IsNullOrEmpty(DocumentTypeValue))
                                {
                                    lbusResidentPermitApplicationDocuments.idoBase.document_type_value = DocumentTypeValue;
                                }
                                if (lDataRow["DOCUMENT_TYPE"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationDocuments.idoBase.document_type_description = lDataRow["DOCUMENT_TYPE"].ToString();

                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }

                                lbusResidentPermitApplicationDocuments = ValidateResidentPermitDocument(lbusResidentPermitApplicationDocuments);
                                lstbusResidentPermitApplicationDocuments.Add(lbusResidentPermitApplicationDocuments);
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

        public busResidentPermitApplicationDocuments ValidateResidentPermitDocument(busResidentPermitApplicationDocuments lbusResidentPermitApplicationDocuments)
        {
            try
            {

                if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "COPLY" || lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "COIMG" || lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "COPLY")
                {
                    if (ibusPermitApplication.ibusResidentPermitApplication.idoBase.currently_outside_of_fiji == "Y")
                    {
                        lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                //if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "PRCOI")
                //{
                //    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_major_applicant == "N")
                //    {
                //        lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                //        lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                //        lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                //    }
                //}

                //// NEW COEXT DEPENDENT RULE
                //if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "PRCOI" && ibusPermitApplication.idoBase.permit_type_value == "COEXT" && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_major_applicant == "N")
                //{
                //    DateTime? dob = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail
                //            .ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.date_of_birth;

                //    if (dob.HasValue)
                //    {
                //        int age = DateTime.Today.Year - dob.Value.Year;
                //        if (dob.Value.Date > DateTime.Today.AddYears(-age))
                //            age--;

                //        if (age >= 18)
                //        {
                //            lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "Y";
                //        }
                //        else
                //        {
                //            lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                //            lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                //            lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                //        }
                //    }
                //}
                //// NEW COEXT DEPENDENT RULE
                //if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "PRCOI" && ibusPermitApplication.idoBase.permit_type_value == "RPASI" && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_major_applicant == "N")
                //{
                //    DateTime? dob = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail
                //            .ibusResidentPermitApplicationPrimaryApplicantDependentDetails.idoBase.date_of_birth;

                //    if (dob.HasValue)
                //    {
                //        int age = DateTime.Today.Year - dob.Value.Year;
                //        if (dob.Value.Date > DateTime.Today.AddYears(-age))
                //            age--;

                //        if (age >= 18)
                //        {
                //            lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "Y";
                //        }
                //        else
                //        {
                //            lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                //            lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                //            lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                //        }
                //    }
                //}
                // PRIMARY APPLICANT CHECK
                if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "PRCOI"
                    && ibusPermitApplication.idoBase.Reference_Type == "PRIAP")
                {
                    if (ibusPermitApplication.ibusResidentPermitApplication
                            .ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_major_applicant == "N")
                    {
                        lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                // DEPENDENT CHECK - COEXT or RPASI
                if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "PRCOI"
                    && (ibusPermitApplication.idoBase.permit_type_value == "COEXT" || ibusPermitApplication.idoBase.permit_type_value == "RPASI")
                    && ibusPermitApplication.idoBase.Reference_Type == "DEPEN")
                {
                    DateTime? dob = ibusPermitApplication.ibusResidentPermitApplication
                                        .ibusResidentPermitApplicationPrimaryApplicantDetail
                                        .ibusResidentPermitApplicationPrimaryApplicantDependentDetails?.idoBase?.date_of_birth;

                    if (dob.HasValue)
                    {
                        int age = DateTime.Today.Year - dob.Value.Year;
                        if (dob.Value.Date > DateTime.Today.AddYears(-age))
                            age--;

                        if (age >= 18)
                        {
                            lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "Y";
                        }
                        else
                        {
                            lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                        }
                    }
                    else
                    {
                        // No DOB available, consider not mandatory
                        lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                    }
                }

                if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "CPAPL")
                {
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.principal_applicant_permit_number) || ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_current_citizen_of_fiji == "Y")
                    {
                        lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                    else
                    {
                        lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "Y";
                        //  lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                        //  lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }


                }

                if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "CPAPL")
                {
                    Console.WriteLine(1);
                }

                if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "CPIPS")
                {
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.principal_applicant_permit_number) || ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_current_citizen_of_fiji == "Y")
                    {
                        lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }


                if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "CPPOR")
                {
                    if (ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_current_citizen_of_fiji == "N")
                    {
                        lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }


                if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "BSPAA")
                {
                    if (ibusPermitApplication.idoBase.principal_applicant_permit_type_value == "STUPR")
                    {
                        lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                        //  lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                        //  lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
                if (lbusResidentPermitApplicationDocuments.idoBase.document_type_value == "SALSH")
                {
                    if (ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_study_permit == "N")
                    {

                        lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                    else if (ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_study_permit == "Y")
                    {
                        lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = "Y";
                        //lbusResidentPermitApplicationDocuments.idoBase.document_type_value = string.Empty;
                        //lbusResidentPermitApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lbusResidentPermitApplicationDocuments;
        }

        private bool CheckTheDocumentAlreadyExists(List<busResidentPermitApplicationDocuments> lstbusResidentPermitApplicationDocuments, string? documentTypeValue, string? mandatory)
        {
            bool Result = false;
            if (lstbusResidentPermitApplicationDocuments != null && lstbusResidentPermitApplicationDocuments.Count > 0)
            {
                busResidentPermitApplicationDocuments lbusResidentPermitApplicationDocuments = lstbusResidentPermitApplicationDocuments.Where(x => x.
                idoBase.document_type_value == documentTypeValue).FirstOrDefault();

                if (lbusResidentPermitApplicationDocuments != null)
                {
                    //lbusResidentPermitApplicationDocuments.idoBase.is_mandatory = mandatory;
                    Result = true;
                }

            }
            return Result;
        }

        public void SaveApplicationDeclaration()
        {
            try
            {
                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationDeclaration != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationDeclaration.Count > 0)
                {
                    foreach (busResidentPermitApplicationDeclaration lbusResidentPermitApplicationDeclaration in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationDeclaration)
                    {
                        lbusResidentPermitApplicationDeclaration.idoBase.resident_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id;
                        //lbusResidentPermitApplicationDeclaration.idoBase.declaration_for_value = ibusPermitApplication.idoBase.Reference_Type;

                        blResidentPermitApplicationDeclaration lblResidentPermitApplicationDeclaration = new blResidentPermitApplicationDeclaration(lbusResidentPermitApplicationDeclaration);
                        lblResidentPermitApplicationDeclaration.SaveApplicationDeclaration();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entResidentPermitApplicationTermsAndConditionsList LoadTermsAndConditionsBasedonReferenceType()
        {

            entResidentPermitApplicationTermsAndConditionsList lentResidentPermitApplicationTermsAndConditionsList = new entResidentPermitApplicationTermsAndConditionsList();
            List<busResidentPermitApplicationTermsAndConditions> lstbusResidentPermitApplicationTermsAndConditions = new List<busResidentPermitApplicationTermsAndConditions>();
            try
            {
                if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                {
                    if (ibusPermitApplication.ibusResidentPermitApplication != null &&
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail != null
                        && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                    {
                        lstbusResidentPermitApplicationTermsAndConditions = dlBase.Select<busResidentPermitApplicationTermsAndConditions>(
                                    new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                    new object[] { ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id, ibusPermitApplication.idoBase.Reference_Type }).ToList();

                    }
                }
                if (lstbusResidentPermitApplicationTermsAndConditions == null || lstbusResidentPermitApplicationTermsAndConditions.Count == 0)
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
                                busResidentPermitApplicationTermsAndConditions lbusResidentPermitApplicationTermsAndConditions = new busResidentPermitApplicationTermsAndConditions();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_TERMS_AND_CONDITIONS_ID"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationTermsAndConditions.idoBase.permit_master_application_terms_and_conditions_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_TERMS_AND_CONDITIONS_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationTermsAndConditions.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationTermsAndConditions.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusResidentPermitApplicationTermsAndConditions.Add(lbusResidentPermitApplicationTermsAndConditions);
                            }

                        }
                    }
                }

                if (lstbusResidentPermitApplicationTermsAndConditions != null && lstbusResidentPermitApplicationTermsAndConditions.Count > 0)
                {
                    foreach (var obj in lstbusResidentPermitApplicationTermsAndConditions)
                    {
                        lentResidentPermitApplicationTermsAndConditionsList.PlstentResidentPermitApplicationTermsAndConditions.Add(obj.GetProto());
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentResidentPermitApplicationTermsAndConditionsList;
        }

        public void OpenResidentPermitApplication()
        {
            List<busResidentPermitApplicationDocuments> lstApplicationDoc = new List<busResidentPermitApplicationDocuments>();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    iDLBase.UpdateConfigValueDescription();


                    if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                    {
                        DataSet ldtset = dlBase.SelectSP("APP_SP_Load_Resident_Permit_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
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
                            if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusResidentPermitApplication = blBase.GetList<busResidentPermitApplication>(ldtset.Tables[4]).FirstOrDefault();
                            }


                            List<busResidentPermitApplicationDocuments> lstApplicantionDOc = new List<busResidentPermitApplicationDocuments>();
                            List<busResidentPermitApplicationDocumentDetail> lstApplicationDocDetail = new List<busResidentPermitApplicationDocumentDetail>();

                            if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                            {
                                lstApplicantionDOc = blBase.GetList<busResidentPermitApplicationDocuments>(ldtset.Tables[5]).ToList();

                            }

                            if (ldtset.Tables[6] != null && ldtset.Tables[6].Rows.Count > 0)
                            {
                                lstApplicationDocDetail = blBase.GetList<busResidentPermitApplicationDocumentDetail>(ldtset.Tables[6]).ToList();
                            }
                            // Primary Applicant details
                            if (ldtset.Tables[8] != null && ldtset.Tables[8].Rows.Count > 0)
                            {

                                ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail = blBase.GetList<busResidentPermitApplicationPrimaryApplicantDetail>(ldtset.Tables[8]).FirstOrDefault();

                                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.modified_by != null)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.modified_by);
                                }

                                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = OpenAddress(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientPostalAddress = OpenAddress(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientPostalAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = OpenAddress(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = OpenAddress(ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id);
                                }
                                else
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new entAddress();
                                }

                                if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail != null)
                                {

                                    //Document
                                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                                    {
                                        if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                        {
                                            ibusPermitApplication.ibusResidentPermitApplication.ilstbusResidentPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value).ToList();

                                            if (ibusPermitApplication.ibusResidentPermitApplication.ilstbusResidentPermitApplicationDocuments != null && ibusPermitApplication.ibusResidentPermitApplication.ilstbusResidentPermitApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                            {
                                                foreach (var documents in ibusPermitApplication.ibusResidentPermitApplication.ilstbusResidentPermitApplicationDocuments)
                                                {
                                                    documents.ilstbusResidentPermitApplicationDocumentDetail = lstApplicationDocDetail
                                                        .Where(x => x.idoBase.resident_permit_application_document_id == documents.idoBase.resident_permit_application_document_id
                                                        && documents.idoBase.document_for_source_id == ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.resident_permit_application_primary_applicant_detail_id).ToList();

                                                    foreach (var docDetail in documents.ilstbusResidentPermitApplicationDocumentDetail)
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
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails = blBase.GetList<busResidentPermitApplicationPrimaryApplicantDependentDetails>(ldtset.Tables[9]).ToList();
                                }

                                if (ldtset.Tables[10] != null && ldtset.Tables[10].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = blBase.GetList<busResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji>(ldtset.Tables[10]).ToList();
                                }

                                if (ldtset.Tables[11] != null && ldtset.Tables[11].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = blBase.GetList<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji>(ldtset.Tables[11]).ToList();


                                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
                                    {
                                        foreach (var obj in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji)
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
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationDeclaration = blBase.GetList<busResidentPermitApplicationDeclaration>(ldtset.Tables[12]).ToList();
                                }

                                if (ldtset.Tables[13] != null && ldtset.Tables[13].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationCharactorDeclaration = blBase.GetList<busResidentPermitApplicationCharactorDeclaration>(ldtset.Tables[13]).ToList();
                                }

                                if (ldtset.Tables[14] != null && ldtset.Tables[14].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationCharactorDeclarationComments = blBase.GetList<busResidentPermitApplicationCharactorDeclarationComments>(ldtset.Tables[14]).FirstOrDefault();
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
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = blBase.GetList<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication>(ldtset.Tables[17]).ToList();

                                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Count > 0)
                                    {
                                        foreach (var obj in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
                                        {
                                            if (obj.idoBase.address_id > 0)
                                            {

                                                obj.ientAddress = OpenAddress(obj.idoBase.address_id);
                                            }
                                        }
                                    }
                                }
                                if (ldtset.Tables[18] != null && ldtset.Tables[18].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantOtherPassports = blBase.GetList<busResidentPermitApplicationPrimaryApplicantOtherPassports>(ldtset.Tables[18]).FirstOrDefault();
                                }

                                if (ldtset.Tables[19] != null && ldtset.Tables[19].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecades = blBase.GetList<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade>(ldtset.Tables[19]).ToList();

                                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecades != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecades.Count > 0)
                                    {
                                        foreach (var obj in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecades)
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

                                if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationTermsAndConditions = blBase.GetList<busResidentPermitApplicationTermsAndConditions>(ldtset.Tables[25]).ToList();
                                }

                                if (ldtset.Tables[21] != null && ldtset.Tables[21].Rows.Count > 0)
                                {
                                    lstApplicationDoc = blBase.GetList<busResidentPermitApplicationDocuments>(ldtset.Tables[21]).ToList();
                                }

                                if (ldtset.Tables[22] != null && ldtset.Tables[22].Rows.Count > 0)
                                {
                                    List<busResidentPermitApplicationDocumentDetail> lstApplicationDocDetaill = new List<busResidentPermitApplicationDocumentDetail>();
                                    lstApplicationDocDetaill = blBase.GetList<busResidentPermitApplicationDocumentDetail>(ldtset.Tables[22]).ToList();

                                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments != null && lstApplicationDocDetaill != null)
                                    {
                                        if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null &&
                                            ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                                        {
                                            foreach (var obj in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails)
                                            {

                                                obj.ilstbusResidentPermitApplicationDocuments = lstApplicationDoc.Where(x => x.idoBase.document_for_source_id == obj.idoBase.resident_permit_application_primary_applicant_dependent_details_id).ToList();

                                                foreach (var documents in obj.ilstbusResidentPermitApplicationDocuments)
                                                {
                                                    documents.ilstbusResidentPermitApplicationDocumentDetail = lstApplicationDocDetaill
                                                        .Where(x => x.idoBase.resident_permit_application_document_id == documents.idoBase.resident_permit_application_document_id
                                                        && documents.idoBase.document_for_source_id == obj.idoBase.resident_permit_application_primary_applicant_dependent_details_id).ToList();

                                                    foreach (var docDetail in documents.ilstbusResidentPermitApplicationDocumentDetail)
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
                                if (ldtset.Tables[23] != null && ldtset.Tables[23].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusAppealApplicationRequiredInformation = blBase.GetList<busAppealApplicationRequiredInformation>(ldtset.Tables[23]).FirstOrDefault();
                                }

                                if (ldtset.Tables[24] != null && ldtset.Tables[24].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusrequiredinforesidentpermitdocuments = blBase.GetList<busResidentPermitApplicationDocuments>(ldtset.Tables[24]).FirstOrDefault();

                                }

                                if (ldtset.Tables[25] != null && ldtset.Tables[25].Rows.Count > 0)
                                {
                                    List<busResidentPermitApplicationDocumentDetail> lstApplicationDocDetaill = new List<busResidentPermitApplicationDocumentDetail>();
                                    lstApplicationDocDetaill = blBase.GetList<busResidentPermitApplicationDocumentDetail>(ldtset.Tables[25]).ToList();

                                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusrequiredinforesidentpermitdocuments != null && lstApplicationDocDetaill != null)
                                    {
                                        ibusPermitApplication.ibusResidentPermitApplication.ibusrequiredinforesidentpermitdocuments.ilstbusResidentPermitApplicationDocumentDetail = lstApplicationDocDetaill
                                            .Where(x => x.idoBase.resident_permit_application_document_id == ibusPermitApplication.ibusResidentPermitApplication.ibusrequiredinforesidentpermitdocuments.idoBase.resident_permit_application_document_id
                                            && ibusPermitApplication.ibusResidentPermitApplication.ibusrequiredinforesidentpermitdocuments.idoBase.document_for_source_id == ibusPermitApplication.ibusResidentPermitApplication.idoBase.resident_permit_application_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusResidentPermitApplication.ibusrequiredinforesidentpermitdocuments.ilstbusResidentPermitApplicationDocumentDetail)
                                        {
                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }
                                    }
                                }


                                if (ldtset.Tables[26] != null && ldtset.Tables[26].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilsbusResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = blBase.GetList<busResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails>(ldtset.Tables[26]).ToList();
                                }

                                if (ldtset.Tables[27] != null && ldtset.Tables[27].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = blBase.GetList<busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails>(ldtset.Tables[27]).ToList();
                                }

                                if (ldtset.Tables[28] != null && ldtset.Tables[28].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji = blBase.GetList<busResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji>(ldtset.Tables[28]).ToList();
                                }


                                if (ldtset.Tables[29] != null && ldtset.Tables[29].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = blBase.GetList<busResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji>(ldtset.Tables[29]).ToList();
                                }

                                if (ldtset.Tables[30] != null && ldtset.Tables[30].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantDetailsStayInFiji = blBase.GetList<busResidentPermitApplicationPrimaryApplicantDetailsStayInFiji>(ldtset.Tables[30]).FirstOrDefault();
                                }


                                if (ldtset.Tables[31] != null && ldtset.Tables[31].Rows.Count > 0)
                                {
                                    List<busResidentPermitApplicationCharactorDeclaration> lstbusResidentPermitApplicationCharactorDeclaration = new List<busResidentPermitApplicationCharactorDeclaration>();
                                    lstbusResidentPermitApplicationCharactorDeclaration = blBase.GetList<busResidentPermitApplicationCharactorDeclaration>(ldtset.Tables[31]).ToList();

                                    if (lstbusResidentPermitApplicationCharactorDeclaration != null && lstbusResidentPermitApplicationCharactorDeclaration.Count > 0)
                                    {
                                        if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null &&
                                            ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                                        {
                                            foreach (var obj in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails)
                                            {
                                                obj.ilstbusResidentPermitApplicationCharactorDeclaration.AddRange(lstbusResidentPermitApplicationCharactorDeclaration.Where(x => x.idoBase.declaration_source_id == obj.idoBase.resident_permit_application_primary_applicant_dependent_details_id).ToList());
                                            }
                                        }
                                    }
                                }

                                if (ldtset.Tables[32] != null && ldtset.Tables[32].Rows.Count > 0)
                                {
                                    List<busResidentPermitApplicationCharactorDeclarationComments> lstbusResidentPermitApplicationCharactorDeclarationComments = new List<busResidentPermitApplicationCharactorDeclarationComments>();
                                    lstbusResidentPermitApplicationCharactorDeclarationComments = blBase.GetList<busResidentPermitApplicationCharactorDeclarationComments>(ldtset.Tables[32]).ToList();


                                    if (lstbusResidentPermitApplicationCharactorDeclarationComments != null && lstbusResidentPermitApplicationCharactorDeclarationComments.Count > 0)
                                    {
                                        if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null &&
                                            ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                                        {
                                            foreach (var obj in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails)
                                            {
                                                obj.ibusResidentPermitApplicationCharactorDeclarationComments = lstbusResidentPermitApplicationCharactorDeclarationComments.Where(x => x.idoBase.declaration_source_id == obj.idoBase.resident_permit_application_primary_applicant_dependent_details_id).FirstOrDefault();
                                            }
                                        }
                                    }
                                }
                                if (ldtset.Tables[33] != null && ldtset.Tables[33].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments = blBase.GetList<busResidentPermitApplicationDocuments>(ldtset.Tables[33]).FirstOrDefault();

                                }

                                if (ldtset.Tables[34] != null && ldtset.Tables[34].Rows.Count > 0)
                                {
                                    List<busResidentPermitApplicationDocumentDetail> lstApplicationDocDetaill = new List<busResidentPermitApplicationDocumentDetail>();
                                    lstApplicationDocDetaill = blBase.GetList<busResidentPermitApplicationDocumentDetail>(ldtset.Tables[34]).ToList();

                                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments != null && lstApplicationDocDetaill != null)
                                    {
                                        ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail = lstApplicationDocDetaill
                                            .Where(x => x.idoBase.resident_permit_application_document_id == ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail)
                                        {
                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }
                                    }
                                }
                                if (ldtset.Tables[35] != null && ldtset.Tables[35].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusOfflinePaymentTransaction = blBase.GetList<busOfflinePaymentTransaction>(ldtset.Tables[35]).FirstOrDefault();

                                }
                                if (ldtset.Tables[36] != null && ldtset.Tables[36].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ibusResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails = blBase.GetList<busResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails>(ldtset.Tables[36]).FirstOrDefault();

                                }


                                if (ldtset.Tables[37] != null && ldtset.Tables[37].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusAppealApplicationRequiredInformation = blBase.GetList<busAppealApplicationRequiredInformation>(ldtset.Tables[37]).FirstOrDefault();
                                }

                                if (ldtset.Tables[38] != null && ldtset.Tables[38].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusrequiredinforesidentpermitdocuments = blBase.GetList<busResidentPermitApplicationDocuments>(ldtset.Tables[38]).FirstOrDefault();
                                }

                                if (ldtset.Tables[39] != null && ldtset.Tables[39].Rows.Count > 0)
                                {
                                    List<busResidentPermitApplicationDocumentDetail> llstApplicationDocDetaill = new List<busResidentPermitApplicationDocumentDetail>();
                                    llstApplicationDocDetaill = blBase.GetList<busResidentPermitApplicationDocumentDetail>(ldtset.Tables[39]).ToList();

                                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusrequiredinforesidentpermitdocuments != null && llstApplicationDocDetaill != null)
                                    {
                                        ibusPermitApplication.ibusResidentPermitApplication.ibusrequiredinforesidentpermitdocuments.ilstbusResidentPermitApplicationDocumentDetail =
                                            llstApplicationDocDetaill.Where(x => x.idoBase.resident_permit_application_document_id ==
                                            ibusPermitApplication.ibusResidentPermitApplication.ibusrequiredinforesidentpermitdocuments.idoBase.resident_permit_application_document_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusResidentPermitApplication.ibusrequiredinforesidentpermitdocuments.ilstbusResidentPermitApplicationDocumentDetail)
                                        {

                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }
                                    }
                                }

                                if (ldtset.Tables[40] != null && ldtset.Tables[40].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusPermitApplicationRecommendationRejectReason = blBase.GetList<busPermitApplicationRecommendationRejectReason>(ldtset.Tables[40]).ToList();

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

                                if (ldtset.Tables[41] != null && ldtset.Tables[41].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments = blBase.GetList<busResidentPermitApplicationDocuments>(ldtset.Tables[41]).FirstOrDefault();
                                }

                                if (ldtset.Tables[42] != null && ldtset.Tables[42].Rows.Count > 0)
                                {
                                    List<busResidentPermitApplicationDocumentDetail> llstApplicationDocDetaill = new List<busResidentPermitApplicationDocumentDetail>();
                                    llstApplicationDocDetaill = blBase.GetList<busResidentPermitApplicationDocumentDetail>(ldtset.Tables[42]).ToList();

                                    if (ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments != null && llstApplicationDocDetaill != null)
                                    {
                                        ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.ilstbusResidentPermitApplicationDocumentDetail =
                                            llstApplicationDocDetaill.Where(x => x.idoBase.resident_permit_application_document_id ==
                                            ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.idoBase.resident_permit_application_document_id).ToList();

                                        foreach (var docDetail in ibusPermitApplication.ibusResidentPermitApplication.ibusPIUpliftDocuments.ilstbusResidentPermitApplicationDocumentDetail)
                                        {

                                            if (docDetail.ientDocumentFile == null)
                                                docDetail.ientDocumentFile = new entDocumentFile();
                                            docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);
                                        }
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
                throw ex;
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

        public entDDLData LoadResidentPermitDiclaimerEligibilityList()
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string Is_qualified = "N";

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadVisitorsVisaEligibilityBasedOnReferTypefromMaster",
               new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED" },
                    new object[] { ibusPermitApplication.idoBase.permit_type_value, "NEW", "REGLR", Is_qualified });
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

        public entDDLData LoadResidentPermitDiclaimerDocumentsList()
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string Is_qualified = "N";
                string reference_type = string.Empty;
                //if (ibusPermitApplication.idoBase.permit_type_value == "STUPT")
                //{
                //    reference_type = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.sponsership_type_value;
                //}
                //else
                //{
                //    reference_type = "PRIAP";
                //}

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@STR_DOB" },
                 new object[] { "PRIAP", ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "", ibusPermitApplication.idoBase.ReferenceDOB });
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
        public entDDLData LoadDiclaimerDocumentsList()
        {
            entDDLData lentDDLData = new entDDLData();
            string permit_type_value = string.Empty;

            try
            {
                if (ibusPermitApplication.idoBase.permit_type_value == "RPASI" || ibusPermitApplication.idoBase.permit_type_value == "COEXT")
                {
                    permit_type_value = ibusPermitApplication.idoBase.permit_type_value;
                }
                else
                {
                    permit_type_value = ibusPermitApplication.ibusResidentPermitApplication.idoBase.special_purpose_value;
                }



                string Is_qualified = "N";
                //CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMasterForResident",
               new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                    new object[] { permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    entDDL lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("primaryApplicant", ldtset.Tables[0]);
                    lentDDLData.Data.Add(lentDDL);

                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("dependentDocument", ldtset.Tables[1]);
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
                //if (ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationTermsAndConditions != null && ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationTermsAndConditions.Count > 0)
                //{
                //    foreach (busResidentPermitApplicationTermsAndConditions lbusResidentPermitApplicationTermsAndConditions in ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationTermsAndConditions)
                //    {
                //        lbusResidentPermitApplicationTermsAndConditions.idoBase.RESIDENT_PERMIT_application_primary_applicant_detail_id = ibusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.RESIDENT_PERMIT_application_primary_applicant_detail_id;
                //        lbusResidentPermitApplicationTermsAndConditions.idoBase.declaration_for_value = ibusPermitApplication.idoBase.Reference_Type;

                //        blResidentPermitApplicationTermsAndConditions lblResidentPermitApplicationTermsAndConditions = new blResidentPermitApplicationTermsAndConditions(lbusResidentPermitApplicationTermsAndConditions);
                //        lblResidentPermitApplicationTermsAndConditions.SaveApplicationTermsAndConditions();
                //    }
                //}
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public busPermitApplication LoadPermitApplicationByResidentPermitApplicationId(long ResidentPermitApplicationId)
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                string query = "select per.* from APP_PERMIT_APPLICATION per with(nolock) join APP_RESIDENT_PERMIT_APPLICATION wrk with(nolock)\r\non wrk.PERMIT_APPLICATION_ID=per.PERMIT_APPLICATION_ID \r\nwhere RESIDENT_PERMIT_APPLICATION_ID=@RESIDENT_PERMIT_APPLICATION_ID";

                lbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "@RESIDENT_PERMIT_APPLICATION_ID" }, new object[] { ResidentPermitApplicationId }).FirstOrDefault();
            }

            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusPermitApplication;
        }

        public entResidentPermitApplicationDocumentsList LoadDocumentBasedonReferenceTypeAfterDelete(long ResidentPermitApplicationId, long sourceId, string sourceValue)
        {
            entResidentPermitApplicationDocumentsList lstentResidentPermitApplicationDocumentsList = new entResidentPermitApplicationDocumentsList();
            List<busResidentPermitApplicationDocuments> lstbusResidentPermitApplicationDocuments = new List<busResidentPermitApplicationDocuments>();
            busPermitApplication lbusPermitApplication = new busPermitApplication();
            try
            {
                if (ResidentPermitApplicationId > 0)
                {
                    lstbusResidentPermitApplicationDocuments = LoadResidentPermitApplicationDocument(ResidentPermitApplicationId, sourceId, sourceValue);
                }
                ibusPermitApplication.idoBase.Reference_Type = sourceValue;
                LoadDocumentfromMasterConfig(lstbusResidentPermitApplicationDocuments);

                if (lstbusResidentPermitApplicationDocuments != null && lstbusResidentPermitApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lstbusResidentPermitApplicationDocuments)
                    {
                        lstentResidentPermitApplicationDocumentsList.PlstentResidentPermitApplicationDocuments.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstentResidentPermitApplicationDocumentsList;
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
                throw ex;
            }
        }
        public List<busResidentPermitApplicationDocuments> LoadPermitApplicationDocumentForResident(long alngResidentPermitApplicationID, long alngEmployeerSourceId, string astrSourceType)
        {
            List<busResidentPermitApplicationDocuments> lstbusResidentPermitApplicationDocuments = new List<busResidentPermitApplicationDocuments>();
            //if (alngResidentPermitApplicationID > 0)
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadDocumentsAndChild_NewForResident", new string[] { "@RESIDENT_PERMIT_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { alngResidentPermitApplicationID, alngEmployeerSourceId, astrSourceType });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusResidentPermitApplicationDocuments = blBase.GetList<busResidentPermitApplicationDocuments>(ldtset.Tables[0]).ToList();
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busResidentPermitApplicationDocumentDetail> lstbusResidentPermitApplicationDocumentsDetail = blBase.GetList<busResidentPermitApplicationDocumentDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusResidentPermitApplicationDocuments != null && lstbusResidentPermitApplicationDocuments.Count > 0)
                        {
                            if (lstbusResidentPermitApplicationDocumentsDetail != null && lstbusResidentPermitApplicationDocumentsDetail.Count > 0)
                            {
                                foreach (busResidentPermitApplicationDocuments LbusResidentPermitApplicationDocuments in lstbusResidentPermitApplicationDocuments)
                                {
                                    List<busResidentPermitApplicationDocumentDetail> alstbusResidentPermitApplicationDocumentsDetail =
                                        lstbusResidentPermitApplicationDocumentsDetail.Where(documnetid => documnetid.idoBase.resident_permit_application_document_id == LbusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id).ToList();
                                    if (alstbusResidentPermitApplicationDocumentsDetail != null && alstbusResidentPermitApplicationDocumentsDetail.Count > 0)
                                    {
                                        LbusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail = alstbusResidentPermitApplicationDocumentsDetail;
                                        foreach (busResidentPermitApplicationDocumentDetail lbusResidentPermitApplicationDocumentsDetail in LbusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail)
                                        {
                                            lbusResidentPermitApplicationDocumentsDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusResidentPermitApplicationDocumentsDetail.idoBase.document_file_id);
                                        }
                                    }
                                }
                            }


                        }
                    }

                }
            }
            return lstbusResidentPermitApplicationDocuments;
        }

        internal void LoadandRecalculateApplicationFees()
        {
            List<busResidentPermitApplicationFees> lstbusResidentPermitApplicationFees = new List<busResidentPermitApplicationFees>();
            List<busResidentPermitApplicationFees> llstbusResidentPermitApplicationFees = new List<busResidentPermitApplicationFees>();
            busResidentPermitApplicationPrimaryApplicantDetail lbusResidentPermitApplicationPrimaryApplicantDetail = new busResidentPermitApplicationPrimaryApplicantDetail();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    ibusPermitApplication.ibusResidentPermitApplication = dlBase.Select<busResidentPermitApplication>(
                    new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" },
                    new object[] { ibusPermitApplication.idoBase.permit_application_id }).LastOrDefault();

                    string Is_qualified = "N";
                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadResidentPermitFeesBasedOnTypefromMaster",
                         new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID", "@REGIONAL_COUNTRY" },
                       new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id,ibusPermitApplication.ibusResidentPermitApplication.idoBase.is_regional_country});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        llstbusResidentPermitApplicationFees = dlBase.Select<busResidentPermitApplicationFees>(
                                new string[] { "RESIDENT_PERMIT_APPLICATION_ID" }, new string[] { "=" },
                                 new object[] { ibusPermitApplication.ibusResidentPermitApplication.idoBase.resident_permit_application_id }).ToList();

                        if (llstbusResidentPermitApplicationFees != null && llstbusResidentPermitApplicationFees.Count > 0)
                        {
                            foreach (busResidentPermitApplicationFees lbusWorkPermitApplicationFee in llstbusResidentPermitApplicationFees)
                            {
                                blResidentPermitApplicationFees lblResidentPermitApplicationFees = new blResidentPermitApplicationFees(lbusWorkPermitApplicationFee);
                                lbusWorkPermitApplicationFee.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                                lblResidentPermitApplicationFees.Open();
                                lblResidentPermitApplicationFees.HardDelete();
                            }
                        }

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                           
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busResidentPermitApplicationFees lbusResidentPermitApplicationFees = new busResidentPermitApplicationFees();

                                lbusResidentPermitApplicationFees.idoBase.resident_permit_application_id = ibusPermitApplication.ibusResidentPermitApplication.idoBase.resident_permit_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.fee_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.total_fee = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }

                                if (lDataRow["DECLARATION_FOR_VALUE"] != DBNull.Value)
                                {
                                    lbusResidentPermitApplicationFees.idoBase.declaration_for_value = Convert.ToString(lDataRow["DECLARATION_FOR_VALUE"]);
                                }

                                lbusResidentPermitApplicationPrimaryApplicantDetail = dlBase.Select<busResidentPermitApplicationPrimaryApplicantDetail>(
                                  new string[] { "RESIDENT_PERMIT_APPLICATION_ID" }, new string[] { "=" },
                                new object[] { ibusPermitApplication.ibusResidentPermitApplication.idoBase.resident_permit_application_id }).FirstOrDefault();

                                CalculateFeeAmount(ldtset, lbusResidentPermitApplicationFees, feeType, lbusResidentPermitApplicationFees.idoBase.declaration_for_value, lbusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_family_member_included_in_application);

                                if (lbusResidentPermitApplicationFees.idoBase.declaration_for_value == "DEPEN" && lbusResidentPermitApplicationPrimaryApplicantDetail.idoBase.is_family_member_included_in_application != "Y")
                                {
                                    continue;
                                }


                                blResidentPermitApplicationFees lblResidentPermitApplicationFees = new blResidentPermitApplicationFees(lbusResidentPermitApplicationFees);
                                lbusResidentPermitApplicationFees.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                lblResidentPermitApplicationFees.SaveResidentPermitApplicationFees();
                                lstbusResidentPermitApplicationFees.Add(lbusResidentPermitApplicationFees);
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
