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
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using IBMSIntegrationEntity;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;

namespace ExternalBusinessLogics
{
    public class blExemptionApplication : blPermitApplication
    {

        public blExemptionApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {
            ibusPermitApplication = abusPermitApplication;
            iDLBase = new dlBase(abusPermitApplication.idoBase);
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
        public void SaveExemptionApplication()
        {
            try
            {
                blExemptionApplication lblExemptionApplication = GetExemptionbasedondType();

                if (lblExemptionApplication != null)
                {
                    lblExemptionApplication.SavePermitApplication();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #region CreateNewPermitinstance

        public blExemptionApplication GetExemptionbasedondType()
        {
            try
            {
                blExemptionApplication lblExemptionApplication = null;
                //ibusPermitApplication.idoBase.permit_type_value = PermitApplicationConstants.PermitApplicationType.One_year_Less;

                switch (ibusPermitApplication.idoBase.permit_type_value)
                {
                    case PermitApplicationConstants.PermitApplicationType.ChildFijiCitizen:
                        {
                            lblExemptionApplication = new blChildofaFijiCitizenExemptionApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.SpouseofFijiCitizen:
                        {
                            lblExemptionApplication = new blSpouseofaFijiCitizenExemptionApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.VKB:
                        {
                            lblExemptionApplication = new blRegisteredintheVolaniKawaBulaExemptionApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.ExemptionbyDescent:
                        {
                            lblExemptionApplication = new blExemptionbyDescentExemptionApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.DualCitizenship:
                        {
                            lblExemptionApplication = new blDualCitizenshipExemptionApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.MembersMilitaryForces:
                        {
                            lblExemptionApplication = new blMembersofMilitaryForcesExemptionApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.CivilServent:
                        {
                            lblExemptionApplication = new blNonFijiCitizenCivilServantExemptionApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.Gazette:
                        {
                            lblExemptionApplication = new blExemptionsNoticeintheGazetteExemptionApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.DiplomaticConsular:
                        {
                            lblExemptionApplication = new blDiplomaticorConsularExemptionApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.FamilyExemptedPerson:
                        {
                            lblExemptionApplication = new blFamilyofanExemptedPersonExemptionApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.officestaffDipolmaticConsular:
                        {
                            lblExemptionApplication = new blOfficialStaffofDiplomaticorConsularExemptionApplication(ibusPermitApplication);
                            break;
                        }
                }
                return lblExemptionApplication;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #endregion

        public virtual void SavePermitApplication()
        {
            try
            {

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public virtual void SaveExemptionPrimaryApplicantDetail()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    base.SaveExemptionPrimaryApplicantDetail();

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void LoadExemptionApplicationCurrentPermit()
        {
            entPermitInfo lentPermitInfo = new entPermitInfo();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail != null && ibusPermitApplication.idoBase.permit_type_value != PermitApplicationConstants.PermitApplication.exemption_category)
                {
                    if (ApplicationWrapper.IsValidateToBeCheck(PermitApplicationConstants.PermitApplication.PermitApplicationConfigIDForDMS,
                              PermitApplicationConstants.PermitApplication.PermitApplicationConfigValueforDMS,
                              PermitApplicationConstants.PermitApplication.IsIBMSPermitValidationRequired))
                    {
                        List<busExemptionExistingPermitApplication> lstbusExemptionExistingPermitApplication = dlBase.Select<busExemptionExistingPermitApplication>(new string[] { "FIRST_NAME", "LAST_NAME", "PASSPORT_NUMBER" },
                             new string[] { "=", "=", "=" }, new object[] { ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.given_names, 
                                 ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.surname, 
                                 ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.passport_number }).ToList();

                        if(lstbusExemptionExistingPermitApplication == null || lstbusExemptionExistingPermitApplication.Count == 0)
                        {
                            lentPermitInfo = ValidateGivenExemptionPassportDetails(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.passport_number,
                          ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value, ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.given_names,
                          ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.surname, ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.date_of_birth);
                        }

                    }
                    if (ibusPermitApplication.ibusExemptionApplication.ilstbusExemptionExistingPermitApplication == null)
                    {
                        ibusPermitApplication.ibusExemptionApplication.ilstbusExemptionExistingPermitApplication = new List<busExemptionExistingPermitApplication>();
                    }
                    if (lentPermitInfo != null && lentPermitInfo.PermitList != null && lentPermitInfo.PermitList.Count > 0)
                    {
                        foreach (var item in lentPermitInfo.PermitList)
                        {
                            if (item.Permitstatus ==  PermitApplicationConstants.PermitStatus.Activestatus)
                            {
                                busExemptionExistingPermitApplication lbusExemptionExistingPermitApplication = new busExemptionExistingPermitApplication();
                                lbusExemptionExistingPermitApplication.idoBase.end_date = item.Enddate;
                                lbusExemptionExistingPermitApplication.idoBase.start_date = item.Startdate;
                                lbusExemptionExistingPermitApplication.idoBase.permit_status_id = MasterConstants.permit_status_id;
                                lbusExemptionExistingPermitApplication.idoBase.permit_number = item.Permitno;
                                lbusExemptionExistingPermitApplication.idoBase.permit_type_id = MasterConstants.permit_type_id;
                                lbusExemptionExistingPermitApplication.idoBase.permit_type_value = item.Permittype;
                                lbusExemptionExistingPermitApplication.idoBase.permit_status_value = item.Permitstatus;
                                lbusExemptionExistingPermitApplication.idoBase.status_id = MasterConstants.permit_status_id;
                                lbusExemptionExistingPermitApplication.idoBase.status_value = item.Permitstatus;
                                lbusExemptionExistingPermitApplication.idoBase.first_name = lentPermitInfo.Firstname;
                                lbusExemptionExistingPermitApplication.idoBase.last_name = lentPermitInfo.Lastname;
                                lbusExemptionExistingPermitApplication.idoBase.date_of_birth = Convert.ToDateTime(lentPermitInfo.Dateofbirth);
                                lbusExemptionExistingPermitApplication.idoBase.passport_number = lentPermitInfo.Passportno;
                                lbusExemptionExistingPermitApplication.idoBase.permit_application_id = ibusPermitApplication.ibusExemptionApplication.idoBase.permit_application_id;
                                blExemptionExistingPermitApplication lblExemptionExistingPermitApplication = new blExemptionExistingPermitApplication(lbusExemptionExistingPermitApplication);
                                lblExemptionExistingPermitApplication.SavebusExemptionExistingPermitApplication();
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



        public void SaveExemptionApplications()
        {
            try
            {
                //ValidateMandatoryFieldsOfResidentPermitApplicationPrimaryApplicantDetail();
                if (ibusPermitApplication.ibusExemptionApplication != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blExemptionApplicationInformation lblExemptionApplication = new blExemptionApplicationInformation(ibusPermitApplication.ibusExemptionApplication);
                    lblExemptionApplication.SaveExemptionApplication();
                }
                if (ibusPermitApplication.ibusExemptionApplication != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0) && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCurrentPermitCancellationDocuments != null)
                {
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCurrentPermitCancellationDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id;
                    blExemptionApplicationDocuments lblExemptionApplicationDocuments = new blExemptionApplicationDocuments(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCurrentPermitCancellationDocuments);
                    lblExemptionApplicationDocuments.SaveExemptionApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void SaveExemptionApplicationCurrentPermit()
        {
            try
            {
                //ValidateMandatoryFieldsOfResidentPermitApplicationPrimaryApplicantDetail();
                if (ibusPermitApplication.ibusExemptionApplication.ilstbusExemptionExistingPermitApplication != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    foreach (busExemptionExistingPermitApplication lbusExemptionExistingPermitApplication in ibusPermitApplication.ibusExemptionApplication.ilstbusExemptionExistingPermitApplication)
                    {
                        blExemptionExistingPermitApplication lblExemptionExistingPermitApplication = new blExemptionExistingPermitApplication(lbusExemptionExistingPermitApplication);
                        lblExemptionExistingPermitApplication.SavebusExemptionExistingPermitApplication();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }




        internal virtual void SaveExemptionPrimaryApplicantpassportDetail()
        {
            try
            {
                ibusPermitApplication.errorMsgList = new List<uMessage>();
                ValidateDatawithIBMS();
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    if (ibusPermitApplication.idoBase != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase != null)
                        ValidateExemptionPassportnumberhavependingApplication();

                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                        base.SaveExemptionPrimaryApplicantpassportDetail();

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
                    ValidateGivenPermitPassportDetails(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.passport_number,
                       ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value);
                }
                if (string.Equals(ibusPermitApplication.idoBase.application_type_value, PermitApplicationConstants.PermitApplication.Application_New)
                   && ApplicationWrapper.IsValidateToBeCheck(PermitApplicationConstants.PermitApplication.PermitApplicationConfigIDForDMS,
                   PermitApplicationConstants.PermitApplication.PermitApplicationConfigValueforDMS,
                   PermitApplicationConstants.PermitApplication.ISExistingPermitValidation))
                {
                    ValidatexemptionNationality(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.passport_number,
                        ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value);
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
        public entPermitInfo ValidateGivenExemptionPassportDetails(string passportNo, string nationality, string given_names, string surname, DateTime? date_of_birth)
        {
            entPermitInfo lentPermitInfo = new entPermitInfo();
            try
            {
                entPermitInfoInput lentPermitInfoInput = new entPermitInfoInput();
                lentPermitInfoInput.PassportNo = passportNo;
                lentPermitInfoInput.Nationality = nationality;
                lentPermitInfoInput.FirstName = given_names;
                lentPermitInfoInput.LastName = surname;
                lentPermitInfoInput.DateOfBirth = date_of_birth.Value.ToString(ConfigurationManager.AppSettings["IBMS_DATE_FORMAT"]);
                IBMSServiceUtility.IBMSServiceUtility liBMSServiceUtility = new IBMSServiceUtility.IBMSServiceUtility();
                lentPermitInfo = liBMSServiceUtility.GetPermitDetails(lentPermitInfoInput);

                return lentPermitInfo;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void ValidatexemptionNationality(string passportNo, string nationality)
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
        internal virtual void ValidateExemptionPassportnumberhavependingApplication()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null)
                    ibusPermitApplication.errorMsgList = new List<uMessage>();


                DataSet ldt = dlBase.SelectSP("APP_SP_VALIDATE_PENDING_APPLICATION_for_PASSPORTNUMBER_EXEMPTION",
                new string[] { "@PASSPORT_NUMBER", "@NATIONALITY_VALUE", "@EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                new object[] {ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.passport_number,
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value,
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id});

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
        internal virtual void SaveExemptionPreviousPassportDetail()
        {
            try
            {
                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.is_any_previous_passports == MasterConstants.YesConst)
                {
                    if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantPreviousPassports != null &&
                        ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantPreviousPassports.idoBase != null &&
                       ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id > 0)
                    {
                        ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantPreviousPassports.idoBase.exemption_application_primary_applicant_detail_id =
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id;
                        blExemptionApplicationPrimaryApplicantPreviousPassports lblExemptionApplicationPrimaryApplicantPreviousPassports = new blExemptionApplicationPrimaryApplicantPreviousPassports(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantPreviousPassports);
                        lblExemptionApplicationPrimaryApplicantPreviousPassports.SaveExemptionApplicationPreviouspassportdetail();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public virtual void SaveExemptionPrimaryApplicantFamilyMemberDetails()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    base.SaveExemptionApplicationFamilyMembersDetails();

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public virtual void SaveExemptionPrimaryApplicantAuthorizedReceiptInformation()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    base.SaveExemptionPrimaryApplicantAuthorizedReceiptInformation();

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public virtual void SaveExemptionPrimaryApplicantionEmployementDetails()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    base.SaveExemptionPrimaryApplicantEmployementDetails();

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public virtual void SaveExemptionPrimaryApplicantExemptedDetail()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    base.SaveExemptionPrimaryApplicantExemptedDetail();

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public virtual void SaveExemptionPrimaryApplicantAssistancePerson()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    base.SaveExemptionPrimaryApplicantAssistencePerson();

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
                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationCharactorDeclaration != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (busExemptionApplicationCharactorDeclaration lbusExemptionApplicationCharacterDeclaration in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationCharactorDeclaration)
                    {
                        lbusExemptionApplicationCharacterDeclaration.idoBase.declaration_source_id = (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id);
                        lbusExemptionApplicationCharacterDeclaration.idoBase.declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;

                        blExemptionApplicationCharactorDeclaration lblExemptionApplicationCharactorDeclaration = new blExemptionApplicationCharactorDeclaration(lbusExemptionApplicationCharacterDeclaration);

                        lblExemptionApplicationCharactorDeclaration.SaveCharacterDeclaration();
                    }
                }


                //Character Declaration Comments
                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationDeclarationComment != null)
                {
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationDeclarationComment.idoBase.exemption_application_primary_applicant_detail_id = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id;
                    blExemptionApplicationDeclarationComment lblExemptionApplicationDeclarationComment = new blExemptionApplicationDeclarationComment(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationDeclarationComment);
                    lblExemptionApplicationDeclarationComment.SaveCharacterDeclarationComment();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void SaveApplicationDeclarationWithComments()
        {
            try
            {

                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationDeclaration != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationDeclaration.Count > 0)
                {
                    foreach (busExemptionApplicationDeclaration lbusExemptionApplicationDeclaration in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationDeclaration)
                    {
                        lbusExemptionApplicationDeclaration.idoBase.declaration_source_id = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id;
                        lbusExemptionApplicationDeclaration.idoBase.declaration_for_value = ibusPermitApplication.idoBase.Reference_Type;
                        lbusExemptionApplicationDeclaration.idoBase.exemption_application_primary_applicant_detail_id = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id;
                        blExemptionApplicationDeclaration lblExemptionApplicationDeclaration = new blExemptionApplicationDeclaration(lbusExemptionApplicationDeclaration);

                        lblExemptionApplicationDeclaration.SaveApplicationDeclaration();
                    }
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void SaveAdditionalInfoandDocument()
        {
            try
            {
                Save();
                blExemptionApplicationInformation lblExemptionApplicationInformation = new blExemptionApplicationInformation(ibusPermitApplication.ibusExemptionApplication);
                lblExemptionApplicationInformation.SaveExemptionApplication();

                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase != null)
                {
                    SetDocumentTypeValue();
                    SetDocumentForValue();
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id;
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.exemption_application_id = ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id;
                    blExemptionApplicationDocuments lblExemptionApplicationDocuments = new blExemptionApplicationDocuments(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments);
                    lblExemptionApplicationDocuments.SaveExemptionApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void SetDocumentTypeValue()
        {
            try
            {
                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SetDocumentForValue()
        {
            try
            {
                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_investor_value;
            }
            catch (Exception ex)
            {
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

                                                    //var docDetailLoader = new blExemptionApplicationDocumentsDetail(docDetail);
                                                    //docDetailLoader.LoadExemptionApplicationDocumentFile();
                                                    //docDetail.ientDocumentFile.FileContent = "";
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

                                                    //var docDetailLoader = new blWorkPermitApplicationDocumentsDetail(docDetail);
                                                    //docDetailLoader.LoadWorkPermitApplicationDocumentFile();
                                                    //docDetail.ientDocumentFile.FileContent = "";
                                                }
                                            }

                                        }
                                    }

                                }

                            }


                        }
                        //family member fiji holding foreign citizen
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

                                                    //var docDetailLoader = new blExemptionApplicationDocumentsDetail(docDetail);
                                                    //docDetailLoader.LoadExemptionApplicationDocumentFile();
                                                    //docDetail.ientDocumentFile.FileContent = "";
                                                }
                                            }

                                        }
                                    }
                                }
                            }
                        }
                        // authorized person
                        if (ldtset.Tables[19] != null && ldtset.Tables[19].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail = blBase.GetList<busExemptionApplicationAuthorizedPersonDetail>(ldtset.Tables[19]).FirstOrDefault();
                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.idoBase.business_or_residential_address_id > 0)
                            {
                                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.ientBusinessorResidentialAddress = new srvMasterServiceUtility().OpenAddress(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.idoBase.business_or_residential_address_id);
                                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.ientCorrespondenceAddress = new srvMasterServiceUtility().OpenAddress(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.idoBase.address_of_correspondence_id);

                            }
                        }
                        //asiting 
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

                                                    //var docDetailLoader = new blExemptionApplicationDocumentsDetail(docDetail);
                                                    //docDetailLoader.LoadExemptionApplicationDocumentFile();
                                                    //docDetail.ientDocumentFile.FileContent = "";
                                                }
                                            }

                                        }
                                    }
                                    // }
                                }
                            }


                        }
                        //additional 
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

                                    //var docDetailLoader = new blExemptionApplicationDocumentsDetail(docDetail);
                                    //docDetailLoader.LoadExemptionApplicationDocumentFile();
                                    //docDetail.ientDocumentFile.FileContent = "";
                                }
                            }
                        }
                        //dependent detail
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

                                                    //var docDetailLoader = new blWorkPermitApplicationDocumentsDetail(docDetail);
                                                    //docDetailLoader.LoadWorkPermitApplicationDocumentFile();
                                                    //docDetail.ientDocumentFile.FileContent = "";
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

                                                //var docDetailLoader = new blWorkPermitApplicationDocumentsDetail(docDetail);
                                                //docDetailLoader.LoadWorkPermitApplicationDocumentFile();
                                                //docDetail.ientDocumentFile.FileContent = "";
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

                                                //var docDetailLoader = new blWorkPermitApplicationDocumentsDetail(docDetail);
                                                //docDetailLoader.LoadWorkPermitApplicationDocumentFile();
                                                //docDetail.ientDocumentFile.FileContent = "";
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

                                        //var docDetailLoader = new blExemptionApplicationDocumentsDetail(docDetail);
                                        //docDetailLoader.LoadExemptionApplicationDocumentFile();
                                        //docDetail.ientDocumentFile.FileContent = "";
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


        public void LoadCharactorDeclarationComments()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail != null
                    && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationDeclarationComment != null &&
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id > 0)
                {
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationDeclarationComment.
                        idoBase.exemption_application_primary_applicant_detail_id = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id;

                    blExemptionApplicationDeclarationComment lblExemptionApplicationDeclarationComment = new blExemptionApplicationDeclarationComment(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationDeclarationComment);
                    // ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationCharactorDeclarationComments = lblExemptionApplicationCharactorDeclarationComments.LoadCharactorDeclarationComments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public List<busExemptionApplicationDocuments> LoadbusDocumentBasedonReferenceType(long EXEMPTION_application_id)
        {
            List<busExemptionApplicationDocuments> lstbusExemptionApplicationDocuments = new List<busExemptionApplicationDocuments>();
            try
            {
                long sourceid = 0;
                string sourcetype = string.Empty;
                if (EXEMPTION_application_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.exemption_application_primary_applicant_dependents_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_guardian)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationGuardianDetailsInFiji.idoBase.exemption_application_guardian_details_in_fiji_id;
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
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.idoBase.exemption_application_assisting_person_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_employer_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantEmploymentDetail.idoBase.exemption_application_primary_applicant_employment_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_exempted)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail.idoBase.exemption_application_primary_applicant_exempted_person_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_currrent_cancellation_letter)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    lstbusExemptionApplicationDocuments = LoadExemptionApplicationDocument(EXEMPTION_application_id, sourceid, sourcetype);

                }
                LoadDocumentfromMasterConfig(lstbusExemptionApplicationDocuments);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstbusExemptionApplicationDocuments;
        }
        private List<busExemptionApplicationDocuments> LoadExemptionApplicationDocument(long Exemption_application_id, long sourceid, string sourcetype)
        {
            List<busExemptionApplicationDocuments> lstbusExemptionApplicationDocuments = new List<busExemptionApplicationDocuments>();
            try
            {

                DataSet ldtset = dlBase.SelectSP("APP_SP_Exemption_LoadDocumentsAndChild_New", new string[] { "@EXEMPTION_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { Exemption_application_id, sourceid, sourcetype });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusExemptionApplicationDocuments = blBase.GetList<busExemptionApplicationDocuments>(ldtset.Tables[0]).ToList();


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busExemptionApplicationDocumentDetail> lstbusExemptionApplicationDocumentDetail = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusExemptionApplicationDocuments != null && lstbusExemptionApplicationDocuments.Count > 0)
                        {
                            if (lstbusExemptionApplicationDocumentDetail != null && lstbusExemptionApplicationDocumentDetail.Count > 0)
                            {
                                foreach (busExemptionApplicationDocuments lbusExemptionApplicationDocuments in lstbusExemptionApplicationDocuments)
                                {
                                    List<busExemptionApplicationDocumentDetail> llsbusExemptionApplicationDocumentDetail = lstbusExemptionApplicationDocumentDetail.Where(documnetid => documnetid.idoBase.exemption_application_document_id == lbusExemptionApplicationDocuments.idoBase.exemption_application_document_id).ToList();


                                    if (llsbusExemptionApplicationDocumentDetail != null && llsbusExemptionApplicationDocumentDetail.Count > 0)
                                    {
                                        lbusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail = llsbusExemptionApplicationDocumentDetail;


                                        foreach (busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentDetail in lbusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail)
                                        {
                                            lbusExemptionApplicationDocumentDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusExemptionApplicationDocumentDetail.idoBase.document_file_id);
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
            return lstbusExemptionApplicationDocuments;
        }

        public void LoadDocumentfromMasterConfig(List<busExemptionApplicationDocuments> lstbusExemptionApplicationDocuments)
        {
            try
            {
                string Is_qualified = "N";
                string Permit_type_value = string.Empty;

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDocumentsBasedOnReferenceTypefromMaster", new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@STR_DOB" },
                 new object[] { ibusPermitApplication.idoBase.Reference_Type, ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, "", ibusPermitApplication.idoBase.ReferenceDOB });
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
                            if (!CheckTheDocumentAlreadyExists(lstbusExemptionApplicationDocuments, DocumentTypeValue, Mandatory))
                            {
                                busExemptionApplicationDocuments lbusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
                                lbusExemptionApplicationDocuments.idoBase.exemption_application_id = ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id;
                                lbusExemptionApplicationDocuments.idoBase.document_for_value = ibusPermitApplication.idoBase.Reference_Type;

                                if (!string.IsNullOrEmpty(DocumentTypeValue))
                                {
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = DocumentTypeValue;
                                }
                                if (lDataRow["DOCUMENT_TYPE"] != DBNull.Value)
                                {
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = lDataRow["DOCUMENT_TYPE"].ToString();

                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }

                                lbusExemptionApplicationDocuments = ValidateExemptionDocument(lbusExemptionApplicationDocuments);
                                lstbusExemptionApplicationDocuments.Add(lbusExemptionApplicationDocuments);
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
        private bool CheckTheDocumentAlreadyExists(List<busExemptionApplicationDocuments> lstbusExemptionApplicationDocuments, string? documentTypeValue, string? mandatory)
        {
            bool Result = false;
            if (lstbusExemptionApplicationDocuments != null && lstbusExemptionApplicationDocuments.Count > 0)
            {
                busExemptionApplicationDocuments lbusExemptionApplicationDocuments = lstbusExemptionApplicationDocuments.Where(x => x.
                idoBase.document_type_value == documentTypeValue).FirstOrDefault();

                if (lbusExemptionApplicationDocuments != null)
                {
                    lbusExemptionApplicationDocuments = ValidateExemptionDocument(lbusExemptionApplicationDocuments);
                    //lbusExemptionApplicationDocuments.idoBase.is_mandatory = mandatory;
                    Result = true;
                }


            }
            return Result;
        }
        public busExemptionApplicationDocuments ValidateExemptionDocument(busExemptionApplicationDocuments lbusExemptionApplicationDocuments)
        {
            try
            {

                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.is_any_other_name == "N")
                {
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "DPFON")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase.is_any_other_name == "N")
                {
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "ONFSC")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
                bool isOutsideFiji = ibusPermitApplication.ibusExemptionApplication.idoBase.currently_outside_of_fiji == "Y";
                bool wantsExemption = ibusPermitApplication.ibusExemptionApplication.idoBase.is_want_exemption_application == "Y";
                bool isCACPL = lbusExemptionApplicationDocuments.idoBase.document_type_value == "CACPL";

                if (isCACPL)
                {
                    if (isOutsideFiji && wantsExemption)
                    {
                        // Do nothing — this is the exception case
                    }
                    else if (isOutsideFiji)
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                    else if (!wantsExemption)
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                    }
                }

                if (ibusPermitApplication.idoBase.application_type_value == "NEW")
                {
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "COPEX")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }

                }
                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase.is_any_other_name == "N")
                {
                    if ((lbusExemptionApplicationDocuments.idoBase.document_type_value == "PFMON") ||
                             (lbusExemptionApplicationDocuments.idoBase.document_type_value == "DPFON"))
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }

                }
                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase.relationship_to_applicant_value != "STPRT")
                {
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "PMCSC")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.idoBase.assistance_third_party_value == "INDIV")
                {
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "DALAS")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
                if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.idoBase.assistance_third_party_value == "AGENT" || ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.idoBase.assistance_third_party_value == "LAWYR")
                {
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "DFIAA")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
                if (ibusPermitApplication.ibusExemptionApplication.idoBase.marital_status_value == "WLMTF")
                {
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "RLFJS")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
                if (ibusPermitApplication.ibusExemptionApplication.idoBase.marital_status_value == "MTAFC")
                {
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "DCFJS")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }
                string maritalStatus = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.marital_status_value;

                if (!new[] { "ENGGE", "MARED", "PATNR" }.Contains(maritalStatus))
                {
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "CCMCT")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                        lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                    }
                }

                if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.VKB || ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.ExemptionbyDescent)
                {
                    if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.date_of_birth != null)
                    {

                        bool isabove18 = false;
                        isabove18 = ApplicationWrapper.IsAbove18(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.date_of_birth.Value);
                        if (isabove18)
                        {
                            if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.VKB)
                            {
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "RLFAP")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "BCAPD")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "CCPMC")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                            }
                            if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.ExemptionbyDescent)
                            {
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "RLFAP")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "BCAPD")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "CCPMC")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "PAPBP")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                            }

                        }
                        else if (!isabove18)
                        {
                            if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.VKB)
                            {
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "CBOBC")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "CCMCT")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "FCBDP")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "PRAFA")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "MEDCD")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "CACPL")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "LRFAP")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }

                            }
                            else if (ibusPermitApplication.idoBase.permit_type_value == PermitApplicationConstants.PermitApplicationType.ExemptionbyDescent)
                            {
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "LRFAP")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "CBOBC")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "FCBDP")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                                if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "PRAEA")
                                {
                                    lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                                    lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                                    lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;
                                }
                            }

                        }
                    }

                }
                if (ibusPermitApplication.idoBase.permit_type_value == "RIVKB")
                {
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "CCPMC")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";

                    }
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "PAPBP")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";

                    }
                }
                if (ibusPermitApplication.idoBase.permit_type_value == "ENGAZ")
                {
                    if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.types_of_gazette_value == "GOVAN")
                    {
                        if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "PRCZR")
                        {
                            lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                            lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                            lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;

                        }
                        if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "MEDCD")
                        {
                            lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                            lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                            lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;

                        }
                    }
                }
                if (ibusPermitApplication.idoBase.permit_type_value == "SAAFZ")
                {
                    if (ibusPermitApplication.ibusExemptionApplication.idoBase.marital_status_value == "MTAFC")
                    {
                        if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "LFAPP")
                        {
                            lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                            lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                            lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;

                        }
                        if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "CDDCD")
                        {
                            lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                            lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                            lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;

                        }
                    }
                    if (ibusPermitApplication.ibusExemptionApplication.idoBase.marital_status_value == "WLMTF")
                    {
                        if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "LFFSC")
                        {
                            lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                            lbusExemptionApplicationDocuments.idoBase.document_type_value = string.Empty;
                            lbusExemptionApplicationDocuments.idoBase.document_type_description = string.Empty;

                        }
                    }
                }
                if (ibusPermitApplication.idoBase.permit_type_value == "DMRCS" || ibusPermitApplication.idoBase.permit_type_value == "OSDOC"
                    || ibusPermitApplication.idoBase.permit_type_value == "FAEPR")
                {                    
                        if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "OTHDO")
                        {
                            lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                        }                                                     
                }
                if (ibusPermitApplication.idoBase.permit_type_value == "DMRCS" || ibusPermitApplication.idoBase.permit_type_value == "OSDOC")
                {
                    if (lbusExemptionApplicationDocuments.idoBase.document_type_value == "OVPBP")
                    {
                        lbusExemptionApplicationDocuments.idoBase.is_mandatory = "N";
                    }
                }



            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lbusExemptionApplicationDocuments;
        }
        public entExemptionApplicationDocumentsList LoadDocumentBasedonReferenceType(long study_permit_application_id)
        {
            entExemptionApplicationDocumentsList lentExemptionApplicationDocumentsList = new entExemptionApplicationDocumentsList();
            lentExemptionApplicationDocumentsList.PlstentExemptionApplicationDocuments.Clear();
            try
            {
                List<busExemptionApplicationDocuments> lstbusExemptionApplicationDocuments = new List<busExemptionApplicationDocuments>();

                if (study_permit_application_id > 0)
                {
                    lstbusExemptionApplicationDocuments = LoadbusDocumentBasedonReferenceType(study_permit_application_id);
                    if (lstbusExemptionApplicationDocuments != null && lstbusExemptionApplicationDocuments.Count > 0)
                    {
                        entDDL lentDDL = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);
                        foreach (var obj in lstbusExemptionApplicationDocuments)
                        {
                            obj.ientDDLClass = lentDDL.Value.Where(x => x.Constant == obj.idoBase.document_type_value).FirstOrDefault();
                            lentExemptionApplicationDocumentsList.PlstentExemptionApplicationDocuments.Add(obj.GetProto());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentExemptionApplicationDocumentsList;
        }
        public entDDLData LoadDiclaimerDocumentsList()
        {
            entDDLData lentDDLData = new entDDLData();

            try
            {
                string Is_qualified = "N";
                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDisclaimerDocumentsBasedOnReferenceTypefromMaster_for_Exemption",
               new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                    new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    entDDL lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("primaryApplicant", ldtset.Tables[0]);
                    lentDDLData.Data.Add(lentDDL);
                    if (lentDDL != null)
                    {
                        if (ibusPermitApplication.ibusExemptionApplication.idoBase.marital_status_value == "MTAFC")
                        {
                            entStringData aentStringData = new entStringData();
                            aentStringData.Data = "MTAFC";
                            lentDDL.RemoveDocumentBasedOnType("primaryApplicant", aentStringData);
                        }
                        else if (ibusPermitApplication.ibusExemptionApplication.idoBase.marital_status_value == "WLMTF")
                        {
                            entStringData aentStringData = new entStringData();
                            aentStringData.Data = "WLMTF";
                            lentDDL.RemoveDocumentBasedOnType("primaryApplicant", aentStringData);
                        }
                        else if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.types_of_gazette_value == "GOVAN")
                        {
                            entStringData aentStringData = new entStringData();
                            aentStringData.Data = "GOVAN";
                            lentDDL.RemoveDocumentBasedOnType("primaryApplicant", aentStringData);
                        }
                    }

                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("dependentDocument", ldtset.Tables[1]);
                    lentDDLData.Data.Add(lentDDL);
                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("employerDocument", ldtset.Tables[2]);
                    lentDDLData.Data.Add(lentDDL);
                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("guardianDocument", ldtset.Tables[3]);
                    lentDDLData.Data.Add(lentDDL);
                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("FijiCitizenFamilyMemberDocument", ldtset.Tables[4]);
                    lentDDLData.Data.Add(lentDDL);
                    if (lentDDL != null)
                    {
                        if (ibusPermitApplication.ibusExemptionApplication.idoBase.marital_status_value == "MTAFC")
                        {
                            entStringData aentStringData = new entStringData();
                            aentStringData.Data = "MTAFC";
                            lentDDL.RemoveDocumentBasedOnType("FijiCitizenFamilyMemberDocument", aentStringData);
                        }
                        else if (ibusPermitApplication.ibusExemptionApplication.idoBase.marital_status_value == "WLMTF")
                        {
                            entStringData aentStringData = new entStringData();
                            aentStringData.Data = "WLMTF";
                            lentDDL.RemoveDocumentBasedOnType("FijiCitizenFamilyMemberDocument", aentStringData);
                        }
                    }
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
        public busPermitApplication LoadPermitApplicationByExemptionApplicationId(long ExemptionApplicationId)
        {
            try
            {

                busPermitApplication lbusPermitApplication = new busPermitApplication();
                string query = "select per.* from APP_PERMIT_APPLICATION per with(nolock)\r\njoin APP_EXEMPTION_APPLICATION wrk with(nolock) on \r\nwrk.PERMIT_APPLICATION_ID=per.PERMIT_APPLICATION_ID\r\nwhere EXEMPTION_APPLICATION_ID=@EXEMPTION_APPLICATION_ID";

                lbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "@EXEMPTION_APPLICATION_ID" }, new object[] { ExemptionApplicationId }).FirstOrDefault();

                return lbusPermitApplication;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public entExemptionApplicationDocumentsList LoadDocumentBasedonReferenceTypeAfterDelete(long exemption_Application_Id, long sourceid = 0, string sourcetype = null)
        {
            entExemptionApplicationDocumentsList lentExemptionApplicationDocumentsList = new entExemptionApplicationDocumentsList();
            List<busExemptionApplicationDocuments> lstbusExemptionApplicationDocuments = new List<busExemptionApplicationDocuments>();


            try
            {
                if (exemption_Application_Id > 0)
                {
                    lstbusExemptionApplicationDocuments = LoadPermitApplicationDocument(exemption_Application_Id, sourceid, sourcetype);
                }
                //ibusPermitApplication.idoBase.permit_application_id= 
                ibusPermitApplication.idoBase.Reference_Type = sourcetype;
                LoadDocumentfromMasterConfig(lstbusExemptionApplicationDocuments);

                if (lstbusExemptionApplicationDocuments != null && lstbusExemptionApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lstbusExemptionApplicationDocuments)
                    {
                        lentExemptionApplicationDocumentsList.PlstentExemptionApplicationDocuments.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentExemptionApplicationDocumentsList;
        }
        private List<busExemptionApplicationDocuments> LoadPermitApplicationDocument(long alngExemptionApplicationID, long alngEmployeerSourceId, string astrSourceType)
        {
            List<busExemptionApplicationDocuments> lstbusExemptionApplicationDocuments = new List<busExemptionApplicationDocuments>();
            //if (alngExemptionApplicationID > 0)
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_Exemption_LoadDocumentsAndChild_News", new string[] { "@EXEMPTION_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { alngExemptionApplicationID, alngEmployeerSourceId, astrSourceType });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusExemptionApplicationDocuments = blBase.GetList<busExemptionApplicationDocuments>(ldtset.Tables[0]).ToList();
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busExemptionApplicationDocumentDetail> lstbusExemptionApplicationDocumentDetail = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusExemptionApplicationDocuments != null && lstbusExemptionApplicationDocuments.Count > 0)
                        {
                            if (lstbusExemptionApplicationDocumentDetail != null && lstbusExemptionApplicationDocumentDetail.Count > 0)
                            {
                                foreach (busExemptionApplicationDocuments LbusExemptionApplicationDocuments in lstbusExemptionApplicationDocuments)
                                {
                                    List<busExemptionApplicationDocumentDetail> alstbusExemptionApplicationDocumentDetail =
                                        lstbusExemptionApplicationDocumentDetail.Where(documnetid => documnetid.idoBase.exemption_application_document_id == LbusExemptionApplicationDocuments.idoBase.exemption_application_document_id).ToList();
                                    if (alstbusExemptionApplicationDocumentDetail != null && alstbusExemptionApplicationDocumentDetail.Count > 0)
                                    {
                                        LbusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail = alstbusExemptionApplicationDocumentDetail;
                                        foreach (busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentDetail in LbusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail)
                                        {
                                            lbusExemptionApplicationDocumentDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusExemptionApplicationDocumentDetail.idoBase.document_file_id);
                                        }
                                    }
                                }
                            }


                        }
                    }

                }
            }
            return lstbusExemptionApplicationDocuments;
        }

        private List<busExemptionApplicationDocuments> LoadExemptionApplicationDocumentForDependentFoeEmployerlogin(long alngExemptionApplicationID, long alngEmployeerSourceId, string astrSourceType)
        {
            List<busExemptionApplicationDocuments> lstbusExemptionApplicationDocuments = new List<busExemptionApplicationDocuments>();
            //if (alngExemptionApplicationID > 0)
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_Exemption_LoadDocumentsAndChild_News", new string[] { "@EXEMPTION_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { alngExemptionApplicationID, alngEmployeerSourceId, astrSourceType });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusExemptionApplicationDocuments = blBase.GetList<busExemptionApplicationDocuments>(ldtset.Tables[0]).ToList();
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busExemptionApplicationDocumentDetail> lstbusExemptionApplicationDocumentDetail = blBase.GetList<busExemptionApplicationDocumentDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusExemptionApplicationDocuments != null && lstbusExemptionApplicationDocuments.Count > 0)
                        {
                            if (lstbusExemptionApplicationDocumentDetail != null && lstbusExemptionApplicationDocumentDetail.Count > 0)
                            {
                                foreach (busExemptionApplicationDocuments LbusExemptionApplicationDocuments in lstbusExemptionApplicationDocuments)
                                {
                                    List<busExemptionApplicationDocumentDetail> alstbusExemptionApplicationDocumentDetail =
                                        lstbusExemptionApplicationDocumentDetail.Where(documnetid => documnetid.idoBase.exemption_application_document_id == LbusExemptionApplicationDocuments.idoBase.exemption_application_document_id).ToList();
                                    if (alstbusExemptionApplicationDocumentDetail != null && alstbusExemptionApplicationDocumentDetail.Count > 0)
                                    {
                                        LbusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail = alstbusExemptionApplicationDocumentDetail;
                                        foreach (busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentDetail in LbusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail)
                                        {
                                            lbusExemptionApplicationDocumentDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusExemptionApplicationDocumentDetail.idoBase.document_file_id);
                                        }
                                    }
                                }
                            }


                        }
                    }

                }
            }
            return lstbusExemptionApplicationDocuments;
        }

        public entExemptionApplicationCharactorDeclarationList LoadCharactorDeclarationBasedonReferenceType()
        {
            long sourceid = 0;
            string sourcetype = string.Empty;
            entExemptionApplicationCharactorDeclarationList lentExemptionApplicationCharactorDeclarationList = new entExemptionApplicationCharactorDeclarationList();
            try
            {
                List<busExemptionApplicationCharactorDeclaration> lstbusExemptionApplicationCharactorDeclaration = new List<busExemptionApplicationCharactorDeclaration>();

                if (ibusPermitApplication.ibusExemptionApplication != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_employer_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantEmploymentDetail.idoBase.exemption_application_primary_applicant_employment_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationPrimaryApplicantDependentsDetail.
                            idoBase.exemption_application_primary_applicant_dependents_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.idoBase.permit_application_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }



                    lstbusExemptionApplicationCharactorDeclaration = dlBase.Select<busExemptionApplicationCharactorDeclaration>(
                                new string[] { "DECLARATION_SOURCE_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                new object[] { sourceid, sourcetype }).ToList();
                }

                if (lstbusExemptionApplicationCharactorDeclaration == null || lstbusExemptionApplicationCharactorDeclaration.Count == 0)
                {

                    string Is_qualified = "N";
                    //CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllCharactorDeclarationBasedOnReferenceTypefromMaster", new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.idoBase.permit_type_value });

                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {

                            if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                                {
                                    busExemptionApplicationCharactorDeclaration lbusExemptionApplicationCharactorDeclaration = new busExemptionApplicationCharactorDeclaration();

                                    if (lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"] != DBNull.Value)
                                    {
                                        lbusExemptionApplicationCharactorDeclaration.idoBase.permit_master_character_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"].ToString());
                                    }
                                    if (lDataRow["DECLARATION"] != DBNull.Value)
                                    {
                                        lbusExemptionApplicationCharactorDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                    }
                                    if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                    {
                                        lbusExemptionApplicationCharactorDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                    }
                                    lstbusExemptionApplicationCharactorDeclaration.Add(lbusExemptionApplicationCharactorDeclaration);
                                }
                            }
                        }
                    }
                }


                if (lstbusExemptionApplicationCharactorDeclaration != null && lstbusExemptionApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusExemptionApplicationCharactorDeclaration)
                    {
                        lentExemptionApplicationCharactorDeclarationList.PlstentExemptionApplicationCharactorDeclaration.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentExemptionApplicationCharactorDeclarationList;
        }

        public entExemptionApplicationDeclarationList LoadApplicationDeclarationBasedonReferenceType()
        {
            entExemptionApplicationDeclarationList lentExemptionApplicationDeclarationList = new entExemptionApplicationDeclarationList();
            try
            {
                List<busExemptionApplicationDeclaration> lstbusExemptionApplicationDeclaration = new List<busExemptionApplicationDeclaration>();


                if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_assist_value
                    || ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_self_value)
                {
                    if (ibusPermitApplication.ibusExemptionApplication != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.idoBase.exemption_application_assisting_person_detail_id > 0)
                    {
                        lstbusExemptionApplicationDeclaration = dlBase.Select<busExemptionApplicationDeclaration>(
                                    new string[] { "DECLARATION_SOURCE_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                    new object[] { ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAssistingPersonDetail.idoBase.exemption_application_assisting_person_detail_id, ibusPermitApplication.idoBase.Reference_Type }).ToList();
                    }
                }

                if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                {
                    if (ibusPermitApplication.ibusExemptionApplication != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id > 0)
                    {
                        lstbusExemptionApplicationDeclaration = dlBase.Select<busExemptionApplicationDeclaration>(
                                    new string[] { "DECLARATION_SOURCE_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                    new object[] { ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.exemption_application_primary_applicant_detail_id, ibusPermitApplication.idoBase.Reference_Type }).ToList();
                    }
                }
                if (lstbusExemptionApplicationDeclaration == null || lstbusExemptionApplicationDeclaration.Count == 0)
                {
                    string Is_qualified = "N";
                    //CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);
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
                                busExemptionApplicationDeclaration lbusExemptionApplicationDeclaration = new busExemptionApplicationDeclaration();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"] != DBNull.Value)
                                {
                                    lbusExemptionApplicationDeclaration.idoBase.permit_master_application_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusExemptionApplicationDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                    if (lbusExemptionApplicationDeclaration.idoBase.declaration != null && lbusExemptionApplicationDeclaration.idoBase.declaration.Contains("{0}") && ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail != null &&
                                   ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase != null &&
                                   ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.given_names != null &&
                                   ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.surname != null)
                                    {
                                        string FUllName = "<b>" + ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.surname + "</b>";
                                        lbusExemptionApplicationDeclaration.idoBase.declaration = string.Format(lbusExemptionApplicationDeclaration.idoBase.declaration, FUllName);
                                    }
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusExemptionApplicationDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusExemptionApplicationDeclaration.Add(lbusExemptionApplicationDeclaration);
                            }

                        }
                    }
                }

                if (lstbusExemptionApplicationDeclaration != null && lstbusExemptionApplicationDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusExemptionApplicationDeclaration)
                    {
                        lentExemptionApplicationDeclarationList.PstentExemptionApplicationDeclaration.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentExemptionApplicationDeclarationList;
        }

        public void SubmitExemptionApplication()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null)
                    ibusPermitApplication.errorMsgList = new List<uMessage>();

                if (ibusPermitApplication.userInfo == null)
                    ibusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {

                    // ValidationAppealApplicationSubmit();
                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        //Open();
                        // ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.application_payment_progress_status_value;

                        //External Status
                        // ibusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_payment_progress_status_value;

                        ibusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                        ibusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                        ibusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                        ibusPermitApplication.idoBase.submitted_date = DateTime.Now;
                        JWTUserData lJWTUserData = ApplicationWrapper.GetDesrializedJWTUserData();
                        ibusPermitApplication.idoBase.submitted_by_source_value = lJWTUserData.Login_Type;
                        ibusPermitApplication.idoBase.submitted_by_source_primary_key = lJWTUserData.user_serial_id;
                        Save();
                        // LoadandSaveApplicationFees();
                        InitiateWorkflow();
                        SentEmailtoIndividualUserforExemptionSubmission();
                    }


                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SentEmailtoIndividualUserforExemptionSubmission()
        {
            try
            {
                string PrimaryContactMail = "";
                string PrimaryContactMailforEmployer = "";

                busIndividualUser lbusIndividualUser = new busIndividualUser();
                string ccmailids = string.Empty;

                //string ccmailids = ibusPermitApplication.ibusCitizenshipApplication.ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.email_id;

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
                busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
                if (ibusPermitApplication.idoBase.applied_by_value == "EMPLR")
                {
                    lbusEmployerContacts = new busEmployerContacts()
                    {
                        idoBase = new cdoEmployerContacts()
                        {
                            employer_contact_id = ibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blEmployerContacts(lbusEmployerContacts).Refresh();

                    PrimaryContactMailforEmployer = lbusEmployerContacts.idoBase.verified_email_id;
                }
                string CC_EMAIL = string.Empty;
                string CC_EMAIL2 = string.Empty;


                CC_EMAIL = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.email_id;

                CC_EMAIL2 = ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.idoBase.email_id;

                AddDelimiter(ref CC_EMAIL, CC_EMAIL2);

                if ((lbusIndividualUser != null && lbusIndividualUser.idoBase != null && !string.IsNullOrWhiteSpace(PrimaryContactMail)) || (lbusEmployerContacts != null && lbusEmployerContacts.idoBase != null && !string.IsNullOrWhiteSpace(PrimaryContactMailforEmployer)))
                {
                    List<string> paramerters = GetParametersForApplicationSumbissionEmail(ibusPermitApplication, lbusIndividualUser, lbusEmployerContacts);

                    if (!string.IsNullOrWhiteSpace(PrimaryContactMail))
                    {
                        cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(PrimaryContactMail, paramerters, EmailTemplatesConstants.ExemptionApplicationsumbited, ibusPermitApplication.userInfo, null, CC_EMAIL);
                        InsertPermitApplicationEmailHistory(lcdoCommunicationTracking, ibusPermitApplication);

                    }
                    else
                    {

                        cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(PrimaryContactMailforEmployer, paramerters, EmailTemplatesConstants.ExemptionApplicationsumbited, ibusPermitApplication.userInfo, null, CC_EMAIL);
                        InsertPermitApplicationEmailHistory(lcdoCommunicationTracking, ibusPermitApplication);
                    }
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


        private List<string> GetParametersForApplicationSumbissionEmail(busPermitApplication aibusPermitApplication, busIndividualUser abusIndividualUser, busEmployerContacts lbusEmployerContacts)
        {
            List<string> lststring = new List<string>();
            try
            {

                string individual_User_Name = "";
                if (abusIndividualUser != null)
                {

                    individual_User_Name = string.Concat(abusIndividualUser.idoBase.first_name, ' ', abusIndividualUser.idoBase.last_name);
                }
                string employer_User_Name = "";
                if (employer_User_Name != null)
                {

                    employer_User_Name = string.Concat(lbusEmployerContacts.idoBase.contact_first_name, ' ', lbusEmployerContacts.idoBase.contact_sur_name);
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
                string fullname = aibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.given_names + ' ' + aibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.surname;
                lststring.Add(fullname);
                lststring.Add(ibusPermitApplication.idoBase.permit_application_no);
                if (!string.IsNullOrWhiteSpace(individual_User_Name))
                {

                    lststring.Add(individual_User_Name);
                }
                else
                {
                    lststring.Add(employer_User_Name);

                }

                lststring.Add(ibusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                lststring.Add(fullname);
                lststring.Add(aibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.passport_number);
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
        public busExemptionApplicationPrimaryApplicantDetail ValidateGuardianInfomation()
        {
            entStringData lentStringData = new entStringData();

            if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();

            try
            {
                List<busExemptionApplicationGuardianDetailsInFiji> ilstbusExemptionApplicationGuardianDetailsInFiji = LoadDependentDetailBasedonPermitApplicationId();

                ValidateGuardianDetail(ilstbusExemptionApplicationGuardianDetailsInFiji);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail;
        }
        public busExemptionApplicationPrimaryApplicantDetail ValidateDependentEmployerloginInfomation()
        {
            entStringData lentStringData = new entStringData();

            if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();

            try
            {
                List<busExemptionApplicationPrimaryApplicantDependentsDetail> ilstbusExemptionApplicationPrimaryApplicantDependentsDetail = LoadDependentDetailBasedonExemptionPermitApplicationId();

                ValidateDependentDetailForEmployerLogin(ilstbusExemptionApplicationPrimaryApplicantDependentsDetail);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail;
        }
        private void ValidateGuardianDetail(List<busExemptionApplicationGuardianDetailsInFiji> lstbusExemptionApplicationGuardianDetailsInFiji)
        {
            if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
            try
            {
                if (lstbusExemptionApplicationGuardianDetailsInFiji != null && lstbusExemptionApplicationGuardianDetailsInFiji.Count > 0)
                {
                    foreach (busExemptionApplicationGuardianDetailsInFiji lbusExemptionApplicationGuardianDetailsInFiji in lstbusExemptionApplicationGuardianDetailsInFiji)
                    {

                        ValidateDependentGuardianDocument(lbusExemptionApplicationGuardianDetailsInFiji);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void ValidateDependentDetailForEmployerLogin(List<busExemptionApplicationPrimaryApplicantDependentsDetail> lstbusExemptionApplicationPrimaryApplicantDependentsDetail)
        {
            if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
            try
            {
                if (lstbusExemptionApplicationPrimaryApplicantDependentsDetail != null && lstbusExemptionApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    foreach (busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail in lstbusExemptionApplicationPrimaryApplicantDependentsDetail)
                    {

                        ValidateDependentForEmployerLoginDocument(lbusExemptionApplicationPrimaryApplicantDependentsDetail);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void ValidateDependentGuardianDocument(busExemptionApplicationGuardianDetailsInFiji lbusExemptionApplicationGuardianDetailsInFiji)
        {
            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
            try
            {
                if (lbusExemptionApplicationGuardianDetailsInFiji.ilstbusExemptionApplicationGuardianDocuments != null && lbusExemptionApplicationGuardianDetailsInFiji.ilstbusExemptionApplicationGuardianDocuments.Count > 0)
                {
                    foreach (var obj in lbusExemptionApplicationGuardianDetailsInFiji.ilstbusExemptionApplicationGuardianDocuments)
                    {


                        if (obj.idoBase.is_mandatory == MasterConstants.YesConst)
                        {
                            if (obj.ilstbusExemptionApplicationDocumentDetail == null || obj.ilstbusExemptionApplicationDocumentDetail.Count == 0)
                            {
                                string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5505, false);
                                //string errorMsg = "Please add the Document for Guadian - {0}";
                                if (errorMsg.Contains("{0}"))
                                    errorMsg = string.Format(errorMsg, (string.Concat(lbusExemptionApplicationGuardianDetailsInFiji.idoBase.given_name, " ", lbusExemptionApplicationGuardianDetailsInFiji.idoBase.sure_name)), obj.idoBase.document_type_description);
                                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                            }
                        }
                    }
                }
                else
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5506, false);
                    //string errorMsg = "Please add the Document for Guadian - {0}";
                    if (errorMsg.Contains("{0}"))
                        errorMsg = string.Format(errorMsg, (string.Concat(lbusExemptionApplicationGuardianDetailsInFiji.idoBase.given_name, " ", lbusExemptionApplicationGuardianDetailsInFiji.idoBase.sure_name)));
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void ValidateDependentForEmployerLoginDocument(busExemptionApplicationPrimaryApplicantDependentsDetail lbusExemptionApplicationPrimaryApplicantDependentsDetail)
        {
            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
            try
            {
                if (lbusExemptionApplicationPrimaryApplicantDependentsDetail.ilstbusExemptionApplicationDocuments != null && lbusExemptionApplicationPrimaryApplicantDependentsDetail.ilstbusExemptionApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lbusExemptionApplicationPrimaryApplicantDependentsDetail.ilstbusExemptionApplicationDocuments)
                    {


                        if (obj.idoBase.is_mandatory == MasterConstants.YesConst)
                        {
                            if (obj.ilstbusExemptionApplicationDocumentDetail == null || obj.ilstbusExemptionApplicationDocumentDetail.Count == 0)
                            {
                                string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3532, false);
                                //string errorMsg = "Please add the Document for dependent - {0}";
                                if (errorMsg.Contains("{0}"))
                                    errorMsg = string.Format(errorMsg, (string.Concat(lbusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.given_names, " ", lbusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.surname)), obj.idoBase.document_type_description);
                                ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                            }
                        }
                    }
                }
                else
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3530, false);
                    //string errorMsg = "Please add the Document for dependent - {0}";
                    if (errorMsg.Contains("{0}"))
                        errorMsg = string.Format(errorMsg, (string.Concat(lbusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.given_names, " ", lbusExemptionApplicationPrimaryApplicantDependentsDetail.idoBase.surname)));
                    ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<busExemptionApplicationGuardianDetailsInFiji> LoadDependentDetailBasedonPermitApplicationId()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    DataSet ldtset = dlBase.SelectSP("APP_SP_Load_Exemption_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
     new object[] { ibusPermitApplication.idoBase.permit_application_id });
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        // Document and DocumentDetail
                        List<busExemptionApplicationDocuments> lstApplicantionDOc = new List<busExemptionApplicationDocuments>();
                        List<busExemptionApplicationDocumentDetail> lstApplicationDocDetail = new List<busExemptionApplicationDocumentDetail>();

                        // Exemption Application Information
                        if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication = blBase.GetList<busExemptionApplication>(ldtset.Tables[7]).FirstOrDefault();
                        }

                        lstApplicantionDOc = LoadPermitApplicationDocument();

                        // Exemption Application Primary Applicant Dependents Detail

                        if (ldtset.Tables[12] != null && ldtset.Tables[12].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationGuardianDetailsInFiji = blBase.GetList<busExemptionApplicationGuardianDetailsInFiji>(ldtset.Tables[12]).ToList();
                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationGuardianDetailsInFiji != null &&
                                 ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationGuardianDetailsInFiji.Count > 0)
                            {
                                foreach (var Dependent in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationGuardianDetailsInFiji)
                                {
                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        foreach (busExemptionApplicationDocuments LbusExemptionApplicationDocuments in lstApplicantionDOc)
                                        {
                                            if (LbusExemptionApplicationDocuments.idoBase.document_for_source_id == 0)
                                            {
                                                LbusExemptionApplicationDocuments.idoBase.document_for_source_id = Dependent.idoBase.exemption_application_guardian_details_in_fiji_id;
                                                LbusExemptionApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_guardian;
                                            }

                                        }
                                    }

                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        Dependent.ilstbusExemptionApplicationGuardianDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_guardian &&
                                        x.idoBase.document_for_source_id == Dependent.idoBase.exemption_application_guardian_details_in_fiji_id
                                        &&
                                        x.idoBase.exemption_application_id == ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id
                                        ).ToList();
                                        ibusPermitApplication.idoBase.ReferenceDOB = Dependent.idoBase.date_of_birth;
                                        new blExemptionApplication(ibusPermitApplication).LoadDocumentfromMasterConfig(Dependent.ilstbusExemptionApplicationGuardianDocuments);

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
            return ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationGuardianDetailsInFiji;
        }
        private List<busExemptionApplicationPrimaryApplicantDependentsDetail> LoadDependentDetailBasedonExemptionPermitApplicationId()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    DataSet ldtset = dlBase.SelectSP("APP_SP_Load_Exemption_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
     new object[] { ibusPermitApplication.idoBase.permit_application_id });
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        // Document and DocumentDetail
                        List<busExemptionApplicationDocuments> lstApplicantionDOc = new List<busExemptionApplicationDocuments>();
                        List<busExemptionApplicationDocumentDetail> lstApplicationDocDetail = new List<busExemptionApplicationDocumentDetail>();

                        // Exemption Application Information
                        if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication = blBase.GetList<busExemptionApplication>(ldtset.Tables[7]).FirstOrDefault();
                        }

                        lstApplicantionDOc = LoadExemptionApplicationDocumentForDependentFoeEmployerlogin();

                        // Exemption Application Primary Applicant Dependents Detail

                        if (ldtset.Tables[27] != null && ldtset.Tables[27].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail = blBase.GetList<busExemptionApplicationPrimaryApplicantDependentsDetail>(ldtset.Tables[27]).ToList();
                            if (ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail != null &&
                                 ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail.Count > 0)
                            {
                                foreach (var Dependent in ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail)
                                {
                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        foreach (busExemptionApplicationDocuments LbusExemptionApplicationDocuments in lstApplicantionDOc)
                                        {
                                            if (LbusExemptionApplicationDocuments.idoBase.document_for_source_id == 0)
                                            {
                                                LbusExemptionApplicationDocuments.idoBase.document_for_source_id = Dependent.idoBase.exemption_application_primary_applicant_dependents_detail_id;
                                                LbusExemptionApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_dependent_value;
                                            }

                                        }
                                    }

                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        Dependent.ilstbusExemptionApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value &&
                                        x.idoBase.document_for_source_id == Dependent.idoBase.exemption_application_primary_applicant_dependents_detail_id
                                        &&
                                        x.idoBase.exemption_application_id == ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id
                                        ).ToList();
                                        ibusPermitApplication.idoBase.ReferenceDOB = Dependent.idoBase.date_of_birth;
                                        new blExemptionApplication(ibusPermitApplication).LoadDocumentfromMasterConfig(Dependent.ilstbusExemptionApplicationDocuments);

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
            return ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ilstbusExemptionApplicationPrimaryApplicantDependentsDetail;
        }

        public List<busExemptionApplicationDocuments> LoadPermitApplicationDocument()
        {
            List<busExemptionApplicationDocuments> lstApplicantionDOc = new List<busExemptionApplicationDocuments>();

            try
            {
                ibusPermitApplication.idoBase.Reference_Type = PermitApplicationConstants.PermitApplication.document_for_guardian;
                lstApplicantionDOc = new blExemptionApplication(ibusPermitApplication).LoadPermitApplicationDocument(ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id,
     0, PermitApplicationConstants.PermitApplication.document_for_guardian);



            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstApplicantionDOc;
        }
        public List<busExemptionApplicationDocuments> LoadExemptionApplicationDocumentForDependentFoeEmployerlogin()
        {
            List<busExemptionApplicationDocuments> lstApplicantionDOc = new List<busExemptionApplicationDocuments>();

            try
            {
                ibusPermitApplication.idoBase.Reference_Type = PermitApplicationConstants.PermitApplication.document_for_dependent_value;
                lstApplicantionDOc = new blExemptionApplication(ibusPermitApplication).LoadExemptionApplicationDocumentForDependentFoeEmployerlogin(ibusPermitApplication.ibusExemptionApplication.idoBase.exemption_application_id,
     0, PermitApplicationConstants.PermitApplication.document_for_dependent_value);



            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstApplicantionDOc;
        }

        //newly added.......s
        /// <summary>
        /// Newly Added.....s
        /// </summary>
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