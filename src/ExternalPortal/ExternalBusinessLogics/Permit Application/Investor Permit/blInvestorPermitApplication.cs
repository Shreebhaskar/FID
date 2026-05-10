using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using ExternalBusinessLogics;
using ExternalBusinessLogics.Permit_Application.Work_Permit_Application;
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    public class blInvestorPermitApplication : blPermitApplication
    {
        public busPermitApplication ibusPermitApplication { get; set; }
        public blInvestorPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {
            ibusPermitApplication = abusPermitApplication;
            iDLBase = new dlBase(ibusPermitApplication.idoBase);
        }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void CreateNewPermitApplication()
        {
            try
            {
                ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.pending_submission_status_value;

                //External Status
                ibusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.pending_submission_status_value;

                ibusPermitApplication.idoBase.applied_date = DateTime.Now;
                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new srvMasterServiceUtility().CreateNewAddress();
                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new srvMasterServiceUtility().CreateNewAddress();

                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ientcompanyAddress = new srvMasterServiceUtility().CreateNewAddress();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveInvestorPermitApplication()
        {
            try
            {
                blInvestorPermitApplication lblInvestorPermitApplication = new blInvestorPermitApplication(ibusPermitApplication);

                if (lblInvestorPermitApplication != null)
                {
                    lblInvestorPermitApplication.SavePermitApplication();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SavePermitApplication()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.step_no))
                {

                    switch (ibusPermitApplication.idoBase.step_no)
                    {
                        case PermitApplicationConstants.InvestorPermitSteps.PrimryApplicant:
                            {
                                SavePrimaryApplicantDetail();
                                break;
                            }
                        case PermitApplicationConstants.InvestorPermitSteps.PassportrDetail:
                            {
                                SavePrimaryApplicantpassportDetail();
                                break;
                            }
                        case PermitApplicationConstants.InvestorPermitSteps.PRrimaryApplicantAddressDetail:
                            {
                                SavePrimaryApplicantAddressDetails();
                                break;
                            }
                        case PermitApplicationConstants.InvestorPermitSteps.ApplcatoinEmployer:
                            {
                                SaveCompanyDetail();
                                break;
                            }

                        case PermitApplicationConstants.StudyPermitSteps.PIDocumentDetails:
                            {
                                SaveInvestorPermitPiUpliftDocumentInfo();
                                break;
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

        public void SaveInvestorPermitPiUpliftDocumentInfo()
        {
            try
            {
                Save();
                if (ibusPermitApplication.idoBase.is_pi_uplift_applied == "Y")
                {
                    if (ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.idoBase != null)
                    {

                        ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                        ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value;
                        ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                        ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_PI_uplift;

                        ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.idoBase.is_mandatory = MasterConstants.NoConst;
                        ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;
                        ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.idoBase.investor_permit_application_id = ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id;

                        blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments);
                        lblInvestorPermitApplicationDocuments.SaveInvestorPermitApplicationDocuments();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SavePrimaryApplicantAddressDetails()
        {
            try
            {
                base.SaveInestorPermitPrimaryApplicantAddressDetails();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SaveCompanyDetail()
        {
            try
            {
                base.SaveInvestorPemitCompanyDetails();
                base.SaveInvestorLocalEmployePersonEmployedPositionDetail();
                base.SaveInvestorPermitApplicationInvestmentThreshold();
                base.SaveInvestorShareHoldingStructureDetail();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SavePrimaryApplicantpassportDetail()
        {
            try
            {
                ibusPermitApplication.errorMsgList = new List<uMessage>();
                //ValidateDatawithIBMS();

                //ValidattionOfBalanceApplicationType();

                if (ibusPermitApplication.idoBase != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase != null)
                    ValidatePassportnumberhavependingApplication();

                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        base.SaveInvestorPermitPrimaryApplicantpassportDetail();
                        base.SaveInvestorPermitPreviousPassportDetail();
                    }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        internal virtual void ValidatePassportnumberhavependingApplication()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null)
                    ibusPermitApplication.errorMsgList = new List<uMessage>();


                DataSet ldt = dlBase.SelectSP("APP_SP_VALIDATE_PENDING_APPLICATION_for_PASSPORTNUMBER_ForInvestor",
                new string[] { "@PASSPORT_NUMBER", "@NATIONALITY_VALUE", "@INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                new object[] {ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value,
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id});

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


        private void ValidattionOfBalanceApplicationType()
        {
            try
            {
                ValidateExsistingApplicationinExsistingPermitNumber();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ValidateExsistingApplicationinExsistingPermitNumber()
        {
            try
            {
                List<busPermitApplication> lstbusPermitApplication = new List<busPermitApplication>();

                lstbusPermitApplication = GetAllInvestorApplication();

                if (lstbusPermitApplication != null && lstbusPermitApplication.Count > 0)
                {
                    busPermitApplication lbusPermitApplication = lstbusPermitApplication.Where(x => x.idoBase.permit_number == ibusPermitApplication.idoBase.exisiting_permit_number).FirstOrDefault();

                    if (lbusPermitApplication == null)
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

        private List<busPermitApplication> GetAllInvestorApplication()
        {
            List<busPermitApplication> lstbusPermitApplication = new List<busPermitApplication>();
            try
            {
                lstbusPermitApplication = dlBase.Select<busPermitApplication>(
                                new string[] { "APPLIED_BY_VALUE", "PERMIT_TYPE_VALUE" }, new string[] { "=", "=" },
                                new object[] { ibusPermitApplication.idoBase.applied_by_value, ibusPermitApplication.idoBase.permit_type_value }).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstbusPermitApplication;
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
                    ValidateGivenPermitPassportDetails(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                        ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value);
                }
                if (string.Equals(ibusPermitApplication.idoBase.application_type_value, PermitApplicationConstants.PermitApplication.Application_New)
                   && ApplicationWrapper.IsValidateToBeCheck(PermitApplicationConstants.PermitApplication.PermitApplicationConfigIDForDMS,
                   PermitApplicationConstants.PermitApplication.PermitApplicationConfigValueforDMS,
                   PermitApplicationConstants.PermitApplication.ISExistingPermitValidation))
                {
                    ValidateWorkPermitNationality(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.passport_number,
                        ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new Exception("Border Management service is down.Please Contact Adminstrator");
            }

        }

        public void ValidateWorkPermitNationality(string passportNo, string nationality)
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
                // AdminWrapper.GetMetadataValueBasedonMetadataName()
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
                //else
                //{
                //    uMessage umsg = new uMessage() { errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2521), errorMsgType = messageType.Error };
                //    ibusPermitApplication.errorMsgList.Add(umsg);
                //}

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public virtual void SavePrimaryApplicantDetail()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    base.SaveInvestorPermitPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateInvestorPermitApplicationSave()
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

        private void SaveInvestorpermitApplicationPrimaryApplicantDetail()
        {
            try
            {
                ValidateWorkpermitApplicationPrimaryApplicantDetailSave();
                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blInvestorPermitApplicationPrimaryApplicantDetail lblInvestorPermitApplicationPrimaryApplicantDetail = new blInvestorPermitApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail);
                    lblInvestorPermitApplicationPrimaryApplicantDetail.SaveInvestorPermitApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateWorkpermitApplicationPrimaryApplicantDetailSave()
        {
            try
            {
                ValidateMandatoryFieldsOfInvestorPermitApplicationPrimaryApplicantDetailSave();
                ValidateCommonInvestorPermitApplicationPrimaryApplicantDetailSave();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateCommonInvestorPermitApplicationPrimaryApplicantDetailSave()
        {
            try
            {
                DataSet ldataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_ValidateCommonInvestorPermitApplicationPrimaryApplicantDetailSave,
                    new string[] { "@STEP_NO", "@PASSPORT_NO", "@WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", "@DATE_OF_BIRTH" },
                    new object[] { ibusPermitApplication.idoBase.step_no, ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.passport_number, ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id, ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.date_of_birth });
                if (ldataSet != null && ldataSet.Tables != null && ldataSet.Tables.Count > 0 && ldataSet.Tables[0] != null && ldataSet.Tables[0].Rows != null && ldataSet.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow lDataRow in ldataSet.Tables[0].Rows)
                    {
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = lDataRow["ERROR_MSG"].ToString() });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateMandatoryFieldsOfInvestorPermitApplicationPrimaryApplicantDetailSave()
        {
            try
            {
                if (ibusPermitApplication.idoBase.step_no == PermitApplicationConstants.InvestorPermitSteps.step_no_1_1)
                {
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.preferred_title_value))
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.preferred_title_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                    else
                    {
                        if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.preferred_title_value == MasterConstants.preferred_title_other && string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.other_title))
                        {
                            string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                            if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                            {
                                string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.other_title_name);
                            }
                            ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                        }
                    }
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.given_names))
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.given_name_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.surname))
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.sur_name_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.gender_value))
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.gender_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                    if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.date_of_birth == null || ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.date_of_birth == DateTime.MinValue)
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.date_of_birth_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.nationality_value))
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.nationality_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                    else
                    {
                        if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.nationality_value == MasterConstants.other_nationality_value && string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.other_nationality))
                        {
                            string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                            if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                            {
                                string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.other_nationality_name);
                            }
                            ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                        }
                    }
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.marital_status_value))
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.martial_status_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                    if (ibusPermitApplication.ibusInvestorPermitApplication.idoBase.currently_outside_of_fiji == MasterConstants.YesConst)
                    {
                        if (ibusPermitApplication.ibusInvestorPermitApplication.idoBase.indented_arraival_date == null
                            || ibusPermitApplication.ibusInvestorPermitApplication.idoBase.indented_arraival_date == DateTime.MinValue)
                        {
                            string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                            if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                            {
                                string.Format(errorMsg, "INTENTED_ARRAIVAL_DATE");
                            }
                            ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                        }

                    }
                }
                else if (ibusPermitApplication.idoBase.step_no == PermitApplicationConstants.InvestorPermitSteps.step_no_1_2)
                {
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.passport_number))
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.passport_number_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.place_of_issue))
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.place_of_issue_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                    if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value))
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.nationality_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                    else
                    {
                        if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.country_of_passport_value == MasterConstants.other_nationality_value && string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.other_country))
                        {
                            string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                            if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                            {
                                string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.other_nationality_name);
                            }
                            ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                        }
                    }
                    if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.date_of_issue == null || ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.date_of_issue == DateTime.MinValue)
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.date_of_issue_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                    if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.date_of_expiry == null || ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.date_of_expiry == DateTime.MinValue)
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.date_of_expiry_name);
                        }
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveInvestorPermitApplicationPrimaryApplicantOtherPassports()
        {
            try
            {
                ValidateInvestorPermitApplicationPrimaryApplicantOtherPassportsSave();

                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports != null && (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0))
                {
                    blInvestorPermitApplicationPrimaryApplicantOtherPassports lblInvestorPermitApplicationPrimaryApplicantOtherPassports = new blInvestorPermitApplicationPrimaryApplicantOtherPassports(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports);
                    lblInvestorPermitApplicationPrimaryApplicantOtherPassports.SaveInvestorPermitApplicationPrimaryApplicantOtherPassports();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateInvestorPermitApplicationPrimaryApplicantOtherPassportsSave()
        {
            try
            {
                ValidateCommonInvestorPermitApplicationPrimaryApplicantOtherPassportsSave();
                ValidateMandatoryFieldsOfInvestorPermitApplicationPrimaryApplicantOtherPassportsSave();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateCommonInvestorPermitApplicationPrimaryApplicantOtherPassportsSave()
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

        private void ValidateMandatoryFieldsOfInvestorPermitApplicationPrimaryApplicantOtherPassportsSave()
        {
            try
            {
                string for_other_passport = " for Other Passport.";
                if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.idoBase.country_of_passport_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.country_of_passport_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg + for_other_passport });
                }
                else
                {
                    if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.idoBase.country_of_passport_value == MasterConstants.other_nationality_value && string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.idoBase.other_country))
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.other_country_of_passport_name);
                        }
                        errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                        ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg + for_other_passport });
                    }
                }
                if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.idoBase.place_of_issue))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.place_of_issue_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg + for_other_passport });
                }
                if (string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.idoBase.passport_number))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.passport_number_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg + for_other_passport });
                }
                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.idoBase.date_of_issue == null || ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.idoBase.date_of_issue == DateTime.MinValue)
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.date_of_issue_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg + for_other_passport });
                }
                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.idoBase.date_of_expiry == null || ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.idoBase.date_of_expiry == DateTime.MinValue)
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.date_of_expiry_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg + for_other_passport });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private entAddress SavePrimaryApplicantAddress(entAddress aentAddress)
        {
            try
            {
                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id > 0 && aentAddress != null)
                {
                    aentAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant;
                    aentAddress = SaveAddress(aentAddress);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
            return aentAddress;
        }

        private entAddress SaveAddress(entAddress aentAddress)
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
                throw ex;
            }

            return aentAddress;
        }

        private List<busInvestorPermitApplicationDocuments> LoadAllDocumentsBasedOnReferenceType(string reference_type, string relationship_value = "")
        {
            List<busInvestorPermitApplicationDocuments> llstbusInvestorPermitApplicationDocuments = new List<busInvestorPermitApplicationDocuments>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_LoadAllDocumentsBasedOnReferenceType, new string[] { "@REFERENCE_TYPE", "@PERMIT_TYPE", "@PERMIT_CATAGORY", "@APPLICATION_TYPE" }, new object[] { reference_type, ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.permit_category_value, ibusPermitApplication.idoBase.application_type_value });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow lDataRow in lDataSet.Tables[0].Rows)
                    {
                        busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments = new busInvestorPermitApplicationDocuments();
                        if (reference_type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value || reference_type == PermitApplicationConstants.PermitApplication.document_for_employer_value || (reference_type == PermitApplicationConstants.PermitApplication.document_for_dependent_value && relationship_value == MasterConstants.spouse_relationship_value))
                        {
                            if (lDataRow["CONFIG_CONSTANT"] != DBNull.Value)
                            {
                                lbusInvestorPermitApplicationDocuments.idoBase.document_type_value = lDataRow["CONFIG_CONSTANT"].ToString();
                            }
                            if (lDataRow["CONFIG_CONSTANT_DESCRIPTION"] != DBNull.Value)
                            {
                                lbusInvestorPermitApplicationDocuments.idoBase.document_type_description = lDataRow["CONFIG_CONSTANT_DESCRIPTION"].ToString();
                            }
                            if (lDataRow["MANDATORY"] != DBNull.Value)
                            {
                                lbusInvestorPermitApplicationDocuments.idoBase.is_mandatory = lDataRow["MANDATORY"].ToString();
                            }
                            if (lDataRow["DOC_FOR"] != DBNull.Value)
                            {
                                lbusInvestorPermitApplicationDocuments.idoBase.document_for_value = lDataRow["DOC_FOR"].ToString();
                            }

                            llstbusInvestorPermitApplicationDocuments.Add(lbusInvestorPermitApplicationDocuments);
                        }
                        else if (reference_type == PermitApplicationConstants.PermitApplication.document_for_dependent_value && relationship_value != MasterConstants.spouse_relationship_value)
                        {
                            if (lDataRow["IS_SPOUSE"] != DBNull.Value && lDataRow["IS_SPOUSE"].ToString() == MasterConstants.NoConst)
                            {
                                if (lDataRow["CONFIG_CONSTANT"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationDocuments.idoBase.document_type_value = lDataRow["CONFIG_CONSTANT"].ToString();
                                }
                                if (lDataRow["CONFIG_CONSTANT_DESCRIPTION"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationDocuments.idoBase.document_type_description = lDataRow["CONFIG_CONSTANT_DESCRIPTION"].ToString();
                                }
                                if (lDataRow["MANDATORY"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationDocuments.idoBase.is_mandatory = lDataRow["MANDATORY"].ToString();
                                }
                                if (lDataRow["DOC_FOR"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationDocuments.idoBase.document_for_value = lDataRow["DOC_FOR"].ToString();
                                }

                                llstbusInvestorPermitApplicationDocuments.Add(lbusInvestorPermitApplicationDocuments);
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
            return llstbusInvestorPermitApplicationDocuments;
        }

        private void SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail()
        {
            try
            {
                int dependentcount = 1;
                foreach (busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
                {
                    ValidateCommonInvestorPermitApplicationPrimaryApplicantDependentsDetailSave(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail, dependentcount);
                    ValidateMandatoryFieldsOfInvestorPermitApplicationPrimaryApplicantDependentsDetailSave(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail, dependentcount);
                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        blInvestorPermitApplicationPrimaryApplicantDependentsDetail lblInvestorPermitApplicationPrimaryApplicantDependentsDetail = new blInvestorPermitApplicationPrimaryApplicantDependentsDetail(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail);
                        lblInvestorPermitApplicationPrimaryApplicantDependentsDetail.SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail();
                        if (lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationDocuments == null || lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationDocuments.Count == 0)
                        {
                            lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationDocuments = LoadAllDocumentsBasedOnReferenceType(PermitApplicationConstants.PermitApplication.document_for_dependent_value, lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value);
                        }
                    }
                    dependentcount++;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateCommonInvestorPermitApplicationPrimaryApplicantDependentsDetailSave(busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail, int criminaloffencecount)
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

        private void ValidateMandatoryFieldsOfInvestorPermitApplicationPrimaryApplicantDependentsDetailSave(busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail, int dependentcount)
        {
            try
            {
                string for_residential_address = "In Dependent List - ";
                if (string.IsNullOrWhiteSpace(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.passport_number))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.passport_number_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = for_residential_address + dependentcount + ',' + errorMsg });
                }
                if (string.IsNullOrWhiteSpace(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.given_names))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.given_name_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = for_residential_address + dependentcount + ',' + errorMsg });
                }
                if (string.IsNullOrWhiteSpace(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.surname))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.sur_name_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = for_residential_address + dependentcount + ',' + errorMsg });
                }
                if (string.IsNullOrWhiteSpace(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.gender_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.gender_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = for_residential_address + dependentcount + ',' + errorMsg });
                }
                if (string.IsNullOrWhiteSpace(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.country_of_passport_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.country_of_passport_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = for_residential_address + dependentcount + ',' + errorMsg });
                }
                if (string.IsNullOrWhiteSpace(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.relationship_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = for_residential_address + dependentcount + ',' + errorMsg });
                }
                if (lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth != null || lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth != DateTime.MinValue)
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.date_of_birth_name);
                    }
                    errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                    ibusPermitApplication.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = for_residential_address + dependentcount + ',' + errorMsg });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void SaveInvestorPermitApplicationPrimaryApplicantDependentsDetailDocuments()
        {
            try
            {
                foreach (busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
                {

                    foreach (busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments in lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationDocuments)
                    {
                        lbusInvestorPermitApplicationDocuments.idoBase.document_for_source_id = lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id;
                        blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(lbusInvestorPermitApplicationDocuments);
                        lblInvestorPermitApplicationDocuments.SaveInvestorPermitApplicationDocuments();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public entDDLData LoadDiclaimerDocumentsList()
        {
            entDDLData lentDDLData = new entDDLData();

            try
            {
                string Is_qualified = "N";
                //CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);

                DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllDisclaimerDocumentsBasedOnReferenceTypefromMaster",
               new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY" },
                    new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value, ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    entDDL lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("primaryApplicant", ldtset.Tables[0]);
                    lentDDLData.Data.Add(lentDDL);

                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("dependentDocument", ldtset.Tables[1]);
                    lentDDLData.Data.Add(lentDDL);

                    lentDDL = new entDDL().SetDDLValuefromDataTableForDocument("employerDocument", ldtset.Tables[2]);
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

        public entInvestorPermitApplicationDocumentsList LoadDocumentBasedonReferenceType(long primary_Applicant_Id)
        {
            entInvestorPermitApplicationDocumentsList lentInvestorPermitApplicationDocumentsList = new entInvestorPermitApplicationDocumentsList();
            lentInvestorPermitApplicationDocumentsList.PlstentInvestorPermitApplicationDocuments.Clear();
            try
            {
                List<busInvestorPermitApplicationDocuments> lstbusInvestorPermitApplicationDocuments = new List<busInvestorPermitApplicationDocuments>();

                if (primary_Applicant_Id > 0)
                {
                    lstbusInvestorPermitApplicationDocuments = LoadbusDocumentBasedonReferenceType(primary_Applicant_Id);
                    if (lstbusInvestorPermitApplicationDocuments != null && lstbusInvestorPermitApplicationDocuments.Count > 0)
                    {

                        entDDL lentDDL = new srvMasterServiceUtility().GetDocumentTooltipFromMetaData(PermitApplicationConstants.PermitApplication.document_type_id);
                        foreach (var obj in lstbusInvestorPermitApplicationDocuments)
                        {
                            obj.ientDDLClass = lentDDL.Value.Where(x => x.Constant == obj.idoBase.document_type_value).FirstOrDefault();
                            lentInvestorPermitApplicationDocumentsList.PlstentInvestorPermitApplicationDocuments.Add(obj.GetProto());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentInvestorPermitApplicationDocumentsList;
        }


        public List<busInvestorPermitApplicationDocuments> LoadbusDocumentBasedonReferenceType(long primary_Applicant_Id)
        {
            List<busInvestorPermitApplicationDocuments> lstbusInvestorPermitApplicationDocuments = new List<busInvestorPermitApplicationDocuments>();

            try
            {
                long sourceid = 0;
                string sourcetype = string.Empty;
                if (primary_Applicant_Id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_employer_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.idoBase.investor_permit_application_company_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.
                            idoBase.investor_permit_application_primary_applicant_dependents_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.idoBase.permit_application_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    lstbusInvestorPermitApplicationDocuments = LoadPermitApplicationDocument(primary_Applicant_Id, sourceid, sourcetype);

                }
                LoadDocumentfromMasterConfig(lstbusInvestorPermitApplicationDocuments);


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstbusInvestorPermitApplicationDocuments;
        }
        private List<busInvestorPermitApplicationDocuments> LoadPermitApplicationDocument(long alngInvestorPermitApplicationID, long alngEmployeerSourceId, string astrSourceType)
        {
            List<busInvestorPermitApplicationDocuments> lstbusInvestorPermitApplicationDocuments = new List<busInvestorPermitApplicationDocuments>();
            //if (alngInvestorPermitApplicationID > 0)
            {
                DataSet ldtset = dlBase.SelectSP("APP_SP_Investor_LoadDocumentsAndChild_New", new string[] { "@Investor_PERMIT_APPLICATION_ID", "@SOURCE_ID", "@SOURCE_TYPE" },
               new object[] { alngInvestorPermitApplicationID, alngEmployeerSourceId, astrSourceType });
                if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                {
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[0].Rows.Count > 0)
                        lstbusInvestorPermitApplicationDocuments = blBase.GetList<busInvestorPermitApplicationDocuments>(ldtset.Tables[0]).ToList();
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        List<busInvestorPermitApplicationDocumentsDetail> lstbusInvestorPermitApplicationDocumentsDetail = blBase.GetList<busInvestorPermitApplicationDocumentsDetail>(ldtset.Tables[1]).ToList();
                        if (lstbusInvestorPermitApplicationDocuments != null && lstbusInvestorPermitApplicationDocuments.Count > 0)
                        {
                            if (lstbusInvestorPermitApplicationDocumentsDetail != null && lstbusInvestorPermitApplicationDocumentsDetail.Count > 0)
                            {
                                foreach (busInvestorPermitApplicationDocuments LbusInvestorPermitApplicationDocuments in lstbusInvestorPermitApplicationDocuments)
                                {
                                    List<busInvestorPermitApplicationDocumentsDetail> alstbusInvestorPermitApplicationDocumentsDetail =
                                        lstbusInvestorPermitApplicationDocumentsDetail.Where(documnetid => documnetid.idoBase.investor_permit_application_document_id == LbusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id).ToList();
                                    if (alstbusInvestorPermitApplicationDocumentsDetail != null && alstbusInvestorPermitApplicationDocumentsDetail.Count > 0)
                                    {
                                        LbusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail = alstbusInvestorPermitApplicationDocumentsDetail;
                                        foreach (busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail in LbusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail)
                                        {
                                            lbusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(lbusInvestorPermitApplicationDocumentsDetail.idoBase.document_file_id);
                                        }
                                    }
                                }
                            }


                        }
                    }

                }
            }
            return lstbusInvestorPermitApplicationDocuments;
        }


        private void LoadDocumentfromMasterConfig(List<busInvestorPermitApplicationDocuments> lstbusInvestorPermitApplicationDocuments)
        {
            try
            {

                string Is_qualified = "N";
                //CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id, ref Is_qualified);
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
                            if (!CheckTheDocumentAlreadyExists(lstbusInvestorPermitApplicationDocuments, DocumentTypeValue, Mandatory))
                            {
                                busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments = new busInvestorPermitApplicationDocuments();
                                lbusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_id = ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id;
                                lbusInvestorPermitApplicationDocuments.idoBase.document_for_value = ibusPermitApplication.idoBase.Reference_Type;

                                if (!string.IsNullOrEmpty(DocumentTypeValue))
                                {
                                    lbusInvestorPermitApplicationDocuments.idoBase.document_type_value = DocumentTypeValue;
                                }
                                if (lDataRow["DOCUMENT_TYPE"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationDocuments.idoBase.document_type_description = lDataRow["DOCUMENT_TYPE"].ToString();

                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationDocuments.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusInvestorPermitApplicationDocuments.Add(lbusInvestorPermitApplicationDocuments);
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

        private bool CheckTheDocumentAlreadyExists(List<busInvestorPermitApplicationDocuments> lstbusInvestorPermitApplicationDocuments, string strDocumentTypeValue, string mandatory)
        {
            bool Result = false;
            if (lstbusInvestorPermitApplicationDocuments != null && lstbusInvestorPermitApplicationDocuments.Count > 0)
            {
                busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments = lstbusInvestorPermitApplicationDocuments.Where(x => x.
                idoBase.document_type_value == strDocumentTypeValue).FirstOrDefault();
                if (lbusInvestorPermitApplicationDocuments != null)
                {
                    lbusInvestorPermitApplicationDocuments.idoBase.is_mandatory = mandatory;
                    Result = true;
                }

            }
            return Result;
        }

        public entInvestorPermitApplicationCharacterDeclarationList LoadCharactorDeclarationBasedonReferenceType()
        {
            long sourceid = 0;
            string sourcetype = string.Empty;
            entInvestorPermitApplicationCharacterDeclarationList lentInvestorPermitApplicationCharactorDeclarationList = new entInvestorPermitApplicationCharacterDeclarationList();
            try
            {
                List<busInvestorPermitApplicationCharacterDeclaration> lstbusInvestorPermitApplicationCharactorDeclaration = new List<busInvestorPermitApplicationCharacterDeclaration>();

                if (ibusPermitApplication.ibusInvestorPermitApplication != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id > 0)
                {
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_employer_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.idoBase.investor_permit_application_company_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                    {
                        //primary_Applicant_Id = 0;
                        sourceid = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.
                            idoBase.investor_permit_application_primary_applicant_dependents_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }
                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }

                    if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_required_value)
                    {
                        //primary_Applicant_Id = primary_Applicant_Id;
                        sourceid = ibusPermitApplication.idoBase.permit_application_id;
                        sourcetype = ibusPermitApplication.idoBase.Reference_Type;
                    }



                    lstbusInvestorPermitApplicationCharactorDeclaration = dlBase.Select<busInvestorPermitApplicationCharacterDeclaration>(
                                new string[] { "DECLARATION_SOURCE_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                new object[] { sourceid, sourcetype }).ToList();
                }

                if (lstbusInvestorPermitApplicationCharactorDeclaration == null || lstbusInvestorPermitApplicationCharactorDeclaration.Count == 0)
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
                                    busInvestorPermitApplicationCharacterDeclaration lbusInvestorPermitApplicationCharactorDeclaration = new busInvestorPermitApplicationCharacterDeclaration();

                                    if (lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"] != DBNull.Value)
                                    {
                                        lbusInvestorPermitApplicationCharactorDeclaration.idoBase.permit_master_character_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_CHARACTER_DECLARATION_ID"].ToString());
                                    }
                                    if (lDataRow["DECLARATION"] != DBNull.Value)
                                    {
                                        lbusInvestorPermitApplicationCharactorDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                    }
                                    if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                    {
                                        lbusInvestorPermitApplicationCharactorDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                    }
                                    lstbusInvestorPermitApplicationCharactorDeclaration.Add(lbusInvestorPermitApplicationCharactorDeclaration);
                                }
                            }
                        }
                    }
                }


                if (lstbusInvestorPermitApplicationCharactorDeclaration != null && lstbusInvestorPermitApplicationCharactorDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusInvestorPermitApplicationCharactorDeclaration)
                    {
                        lentInvestorPermitApplicationCharactorDeclarationList.PlstentInvestorPermitApplicationCharacterDeclaration.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentInvestorPermitApplicationCharactorDeclarationList;
        }

        public entInvestorPermitApplicationDeclarationList LoadApplicationDeclarationBasedonReferenceType()
        {
            entInvestorPermitApplicationDeclarationList lentInvestorPermitApplicationDeclarationList = new entInvestorPermitApplicationDeclarationList();
            try
            {
                List<busInvestorPermitApplicationDeclaration> lstbusInvestorPermitApplicationDeclaration = new List<busInvestorPermitApplicationDeclaration>();


                if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_assist_value
                    || ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_self_value)
                {
                    if (ibusPermitApplication.ibusInvestorPermitApplication != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.idoBase.investor_permit_application_assisting_person_detail_id > 0)
                    {
                        lstbusInvestorPermitApplicationDeclaration = dlBase.Select<busInvestorPermitApplicationDeclaration>(
                                    new string[] { "DECLARATION_SOURCE_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                    new object[] { ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.idoBase.investor_permit_application_assisting_person_detail_id, ibusPermitApplication.idoBase.Reference_Type }).ToList();
                    }
                }

                if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                {
                    if (ibusPermitApplication.ibusInvestorPermitApplication != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id > 0)
                    {
                        lstbusInvestorPermitApplicationDeclaration = dlBase.Select<busInvestorPermitApplicationDeclaration>(
                                    new string[] { "DECLARATION_SOURCE_ID", "DECLARATION_FOR_VALUE" }, new string[] { "=", "=" },
                                    new object[] { ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id, ibusPermitApplication.idoBase.Reference_Type }).ToList();
                    }
                }
                if (lstbusInvestorPermitApplicationDeclaration == null || lstbusInvestorPermitApplicationDeclaration.Count == 0)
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
                                busInvestorPermitApplicationDeclaration lbusInvestorPermitApplicationDeclaration = new busInvestorPermitApplicationDeclaration();

                                if (lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationDeclaration.idoBase.permit_master_application_declaration_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_APPLICATION_DECLARATION_ID"].ToString());
                                }
                                if (lDataRow["DECLARATION"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationDeclaration.idoBase.declaration = lDataRow["DECLARATION"].ToString();
                                    if (lbusInvestorPermitApplicationDeclaration.idoBase.declaration != null && lbusInvestorPermitApplicationDeclaration.idoBase.declaration.Contains("{0}") && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail != null &&
                                   ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase != null &&
                                   ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.given_names != null &&
                                   ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.surname != null)
                                    {
                                        string FUllName = "<b>" + ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.surname + "</b>";
                                        lbusInvestorPermitApplicationDeclaration.idoBase.declaration = string.Format(lbusInvestorPermitApplicationDeclaration.idoBase.declaration, FUllName);
                                    }
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationDeclaration.idoBase.is_mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                lstbusInvestorPermitApplicationDeclaration.Add(lbusInvestorPermitApplicationDeclaration);
                            }

                        }
                    }
                }

                if (lstbusInvestorPermitApplicationDeclaration != null && lstbusInvestorPermitApplicationDeclaration.Count > 0)
                {
                    foreach (var obj in lstbusInvestorPermitApplicationDeclaration)
                    {
                        lentInvestorPermitApplicationDeclarationList.PlstentInvestorPermitApplicationDeclaration.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentInvestorPermitApplicationDeclarationList;
        }

        public void SaveCharactorDeclarationWithComments()
        {
            try
            {
                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationCharacterDeclaration != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationCharacterDeclaration.Count > 0)
                {
                    foreach (busInvestorPermitApplicationCharacterDeclaration lbusInvestorPermitApplicationCharacterDeclaration in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationCharacterDeclaration)
                    {
                        lbusInvestorPermitApplicationCharacterDeclaration.idoBase.declaration_source_id = (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id);
                        lbusInvestorPermitApplicationCharacterDeclaration.idoBase.declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;

                        blInvestorPermitApplicationCharacterDeclaration lblInvestorPermitApplicationCharacterDeclaration = new blInvestorPermitApplicationCharacterDeclaration(lbusInvestorPermitApplicationCharacterDeclaration);

                        lblInvestorPermitApplicationCharacterDeclaration.SaveCharacterDeclaration();
                    }
                }


                //Character Declaration Comments
                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment != null)
                {
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment.idoBase.investor_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;
                    blInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment lblInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment = new blInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment);
                    lblInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment.SaveDeclarationComment();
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

                if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_assist_value

                    || ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_self_value)
                {
                    SaveInvestorAssistingPersonDetail();

                    if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.ilstbusInvestorPermitApplicationAssistingPersonDeclaration != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.ilstbusInvestorPermitApplicationAssistingPersonDeclaration.Count > 0)
                    {
                        foreach (busInvestorPermitApplicationDeclaration lbusInvestorPermitApplicationDeclaration in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.ilstbusInvestorPermitApplicationAssistingPersonDeclaration)
                        {
                            lbusInvestorPermitApplicationDeclaration.idoBase.declaration_source_id = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.idoBase.investor_permit_application_assisting_person_detail_id;
                            lbusInvestorPermitApplicationDeclaration.idoBase.declaration_for_value = ibusPermitApplication.idoBase.Reference_Type;
                            lbusInvestorPermitApplicationDeclaration.idoBase.investor_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;
                            blInvestorPermitApplicationDeclaration lblInvestorPermitApplicationDeclaration = new blInvestorPermitApplicationDeclaration(lbusInvestorPermitApplicationDeclaration);

                            lblInvestorPermitApplicationDeclaration.SaveApplicationDeclaration();
                        }
                    }

                    //SaveApplicationDeclarationComment();
                }

                if (ibusPermitApplication.idoBase.Reference_Type == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                {

                    if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDeclaration != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDeclaration.Count > 0)
                    {
                        foreach (busInvestorPermitApplicationDeclaration lbusInvestorPermitApplicationDeclaration in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDeclaration)
                        {
                            lbusInvestorPermitApplicationDeclaration.idoBase.declaration_source_id = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;
                            lbusInvestorPermitApplicationDeclaration.idoBase.declaration_for_value = ibusPermitApplication.idoBase.Reference_Type;
                            lbusInvestorPermitApplicationDeclaration.idoBase.investor_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;
                            blInvestorPermitApplicationDeclaration lblInvestorPermitApplicationDeclaration = new blInvestorPermitApplicationDeclaration(lbusInvestorPermitApplicationDeclaration);

                            lblInvestorPermitApplicationDeclaration.SaveApplicationDeclaration();
                        }
                    }
                    //SaveApplicationDeclarationComment();                
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SaveApplicationDeclarationComment()
        {
            try
            {
                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationDeclarationComment != null)
                {
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationDeclarationComment.idoBase.investor_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;
                    blInvestorPermitApplicationDeclarationComment lblInvestorPermitApplicationDeclarationComment = new blInvestorPermitApplicationDeclarationComment(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationDeclarationComment);
                    lblInvestorPermitApplicationDeclarationComment.SaveDeclarationComment();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SaveInvestorAssistingPersonDetail()
        {

            try
            {
                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id > 0)
                {
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.idoBase.investor_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;

                    blInvestorPermitApplicationAssistingPersonDetail lblInvestorPermitApplicationAssistingPersonDetail = new blInvestorPermitApplicationAssistingPersonDetail(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail);

                    lblInvestorPermitApplicationAssistingPersonDetail.SaveAssistingDetail();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        public busPermitApplication LoadPermitApplicationByInvestorPermitApplicationId(long investorPermitApplicationId)
        {
            try
            {

                busPermitApplication lbusPermitApplication = new busPermitApplication();
                string query = "select per.* from APP_PERMIT_APPLICATION per with(nolock)\r\njoin APP_INVESTOR_PERMIT_APPLICATION wrk with(nolock) on \r\nwrk.PERMIT_APPLICATION_ID=per.PERMIT_APPLICATION_ID\r\nwhere INVESTOR_PERMIT_APPLICATION_ID=@INVESTOR_PERMIT_APPLICATION_ID";

                lbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { "@INVESTOR_PERMIT_APPLICATION_ID" }, new object[] { investorPermitApplicationId }).FirstOrDefault();

                return lbusPermitApplication;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entInvestorPermitApplicationDocumentsList LoadDocumentBasedonReferenceTypeAfterDelete(long Investor_Permit_Application_Id, long sourceid = 0, string sourcetype = null)
        {
            entInvestorPermitApplicationDocumentsList lentInvestorPermitApplicationDocumentsList = new entInvestorPermitApplicationDocumentsList();
            List<busInvestorPermitApplicationDocuments> lstbusInvestorPermitApplicationDocuments = new List<busInvestorPermitApplicationDocuments>();


            try
            {
                if (Investor_Permit_Application_Id > 0)
                {
                    lstbusInvestorPermitApplicationDocuments = LoadPermitApplicationDocument(Investor_Permit_Application_Id, sourceid, sourcetype);
                }
                //ibusPermitApplication.idoBase.permit_application_id= 
                ibusPermitApplication.idoBase.Reference_Type = sourcetype;
                LoadDocumentfromMasterConfig(lstbusInvestorPermitApplicationDocuments);

                if (lstbusInvestorPermitApplicationDocuments != null && lstbusInvestorPermitApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lstbusInvestorPermitApplicationDocuments)
                    {
                        lentInvestorPermitApplicationDocumentsList.PlstentInvestorPermitApplicationDocuments.Add(obj.GetProto());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentInvestorPermitApplicationDocumentsList;
        }

        public void LoadInvestorPermitApplicationandChilds()
        {
            try
            {

                if (ibusPermitApplication.errorMsgList == null)
                    ibusPermitApplication.errorMsgList = new List<uMessage>();

                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null &&
                    ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    iDLBase.UpdateConfigValueDescription();
                    LoadInvestorPermitApplicationBasicInformation();

                    SetRejectedApplicationNUmber();
                }
                else
                {
                    uMessage luMessage = new uMessage();
                    //luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5701);
                    luMessage.errorMsgType = messageType.Error;
                    luMessage.errorMsg = "Permit Application Id can not be empty";
                    ibusPermitApplication.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SetRejectedApplicationNUmber()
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

        private void LoadInvestorPermitApplicationBasicInformation()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_Load_Investor_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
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


                        // Document and DocumentDetail
                        List<busInvestorPermitApplicationDocuments> lstApplicantionDOc = new List<busInvestorPermitApplicationDocuments>();
                        List<busInvestorPermitApplicationDocumentsDetail> lstApplicationDocDetail = new List<busInvestorPermitApplicationDocumentsDetail>();

                        if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                        {
                            lstApplicantionDOc = blBase.GetList<busInvestorPermitApplicationDocuments>(ldtset.Tables[3]).ToList();

                        }

                        if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                        {
                            lstApplicationDocDetail = blBase.GetList<busInvestorPermitApplicationDocumentsDetail>(ldtset.Tables[4]).ToList();
                        }

                        List<entDocumentFile> lstdocfile = new List<entDocumentFile>();

                        if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                        {
                            lstdocfile = GetDocumentfilefromDataTable(ldtset.Tables[5]);
                        }

                        // InvestorPermit Application Information
                        if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication = blBase.GetList<busInvestorPermitApplication>(ldtset.Tables[7]).FirstOrDefault();

                            if (ibusPermitApplication.ibusInvestorPermitApplication != null)
                            {
                                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.Investor_permit_category && x.idoBase.investor_permit_application_id == ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id).FirstOrDefault();
                            }

                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments != null)
                            {

                                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                    .Where(x => x.idoBase.investor_permit_application_document_id == ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id).ToList();

                                foreach (var docDetail in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail)
                                {
                                    if (docDetail.ientDocumentFile == null)
                                        docDetail.ientDocumentFile = new entDocumentFile();

                                    docDetail.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(docDetail.idoBase.document_file_id);

                                }
                            }
                        }

                        // InvestorPermit Application Primary Applicant Detail
                        if (ldtset.Tables[8] != null && ldtset.Tables[8].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantDetail>(ldtset.Tables[8]).FirstOrDefault();


                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail != null)
                            {
                                //Document
                                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id > 0)
                                {
                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value).ToList();

                                        if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                        {
                                            foreach (var document in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDocuments)
                                            {
                                                document.ilstbusInvestorPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                                    .Where(x => x.idoBase.investor_permit_application_document_id == document.idoBase.investor_permit_application_document_id
                                                    && document.idoBase.document_for_source_id == ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id).ToList();

                                                //var DocFile = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                                foreach (var docDetail in document.ilstbusInvestorPermitApplicationDocumentsDetail)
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



                                //Primary Applicant Declration 
                                if (ldtset.Tables[25] != null && ldtset.Tables[25].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDeclaration = blBase.GetList<busInvestorPermitApplicationDeclaration>(ldtset.Tables[25]).ToList();
                                }

                                //Primary Applicant Character Declration Comment
                                if (ldtset.Tables[18] != null && ldtset.Tables[18].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment>(ldtset.Tables[18]).FirstOrDefault();
                                }

                                //Primary Applicant Character Declration 
                                if (ldtset.Tables[19] != null && ldtset.Tables[19].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationCharacterDeclaration = blBase.GetList<busInvestorPermitApplicationCharacterDeclaration>(ldtset.Tables[19]).ToList();
                                }



                                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientResidentialAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.current_residential_address_id);
                                }

                                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientPostalAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.current_postal_address_id);
                                }

                                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientIntendedResidentialAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_residential_address_id);
                                }

                                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ientIntendedPostalAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.intended_fiji_postal_address_id);
                                }
                            }
                        }

                        // InvestorPermit Application Primary Applicant Previous Passport Detail
                        if (ldtset.Tables[9] != null && ldtset.Tables[9].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantPreviousPassports>(ldtset.Tables[9]).FirstOrDefault();
                        }

                        // InvestorPermit Application Primary Applicant Other Passport Detail
                        if (ldtset.Tables[10] != null && ldtset.Tables[10].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationPrimaryApplicantOtherPassports = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantOtherPassports>(ldtset.Tables[10]).FirstOrDefault();
                        }

                        // InvestorPermit Application Primary Applicant Share Holding Detail
                        if (ldtset.Tables[11] != null && ldtset.Tables[11].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationShareHoldingStructureDetail = blBase.GetList<busInvestorPermitApplicationShareHoldingStructureDetail>(ldtset.Tables[11]).ToList();
                        }

                        // InvestorPermit Application Primary Applicant Dependents Detail

                        List<busInvestorPermitApplicationCharacterDeclaration> lstdeclaration = new List<busInvestorPermitApplicationCharacterDeclaration>();
                        List<busInvestorPermitApplicationDependentCharactorDeclarationComment> lstdeclarationcmt = new List<busInvestorPermitApplicationDependentCharactorDeclarationComment>();

                        if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                        {

                            lstdeclaration = blBase.GetList<busInvestorPermitApplicationCharacterDeclaration>(ldtset.Tables[20]).ToList();
                        }

                        if (ldtset.Tables[16] != null && ldtset.Tables[16].Rows.Count > 0)
                        {

                            lstdeclarationcmt = blBase.GetList<busInvestorPermitApplicationDependentCharactorDeclarationComment>(ldtset.Tables[16]).ToList();
                        }
                        if (ldtset.Tables[12] != null && ldtset.Tables[12].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantDependentsDetail>(ldtset.Tables[12]).ToList();
                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null &&
                                 ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                            {
                                foreach (var Dependent in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
                                {
                                    if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                                    {
                                        if (Dependent.ilstbusInvestorPermitApplicationCharacterDeclaration == null)
                                            Dependent.ilstbusInvestorPermitApplicationCharacterDeclaration = new List<busInvestorPermitApplicationCharacterDeclaration>();

                                        if (lstdeclaration != null && lstdeclaration.Count > 0)
                                        {
                                            Dependent.ilstbusInvestorPermitApplicationCharacterDeclaration = lstdeclaration.Where(x => x.idoBase.declaration_source_id == Dependent.idoBase.investor_permit_application_primary_applicant_dependents_detail_id).ToList();
                                        }
                                    }

                                    if (lstdeclarationcmt != null && lstdeclarationcmt.Count > 0)
                                    {
                                        Dependent.ibusInvestorPermitApplicationDependentCharactorDeclarationComment = lstdeclarationcmt.Where(x => x.idoBase.investor_permit_application_primary_applicant_dependents_detail_id == Dependent.idoBase.investor_permit_application_primary_applicant_dependents_detail_id).FirstOrDefault();
                                    }

                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        Dependent.ilstbusInvestorPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value &&
                                        x.idoBase.document_for_source_id == Dependent.idoBase.investor_permit_application_primary_applicant_dependents_detail_id
                                        &&
                                        x.idoBase.investor_permit_application_id == ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id
                                        ).ToList();

                                        if (Dependent.ilstbusInvestorPermitApplicationDocuments != null && Dependent.ilstbusInvestorPermitApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                        {
                                            foreach (var document in Dependent.ilstbusInvestorPermitApplicationDocuments)
                                            {
                                                document.ilstbusInvestorPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                                    .Where(x => x.idoBase.investor_permit_application_document_id == document.idoBase.investor_permit_application_document_id).ToList();

                                                //var DocFile = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                                foreach (var docDetail in document.ilstbusInvestorPermitApplicationDocumentsDetail)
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

                        // InvestorPermit Application Primary Applicant Assisting Person Detail
                        if (ldtset.Tables[13] != null && ldtset.Tables[13].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail = blBase.GetList<busInvestorPermitApplicationAssistingPersonDetail>(ldtset.Tables[13]).FirstOrDefault();

                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.idoBase.is_filled_by == MasterConstants.Filled_By_Assist)
                            {
                                //Assisting Person Declration 
                                if (ldtset.Tables[26] != null && ldtset.Tables[26].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.ilstbusInvestorPermitApplicationAssistingPersonDeclaration = blBase.GetList<busInvestorPermitApplicationDeclaration>(ldtset.Tables[26]).ToList();
                                }
                            }
                            else if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.idoBase.is_filled_by == MasterConstants.Filled_By_Self)
                            {
                                //Self Person Declration 
                                if (ldtset.Tables[27] != null && ldtset.Tables[27].Rows.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationAssistingPersonDetail.ilstbusInvestorPermitApplicationAssistingPersonDeclaration = blBase.GetList<busInvestorPermitApplicationDeclaration>(ldtset.Tables[27]).ToList();
                                }
                            }
                        }

                        // InvestorPermit Application Company Detail
                        if (ldtset.Tables[14] != null && ldtset.Tables[14].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail = blBase.GetList<busInvestorPermitApplicationCompanyDetail>(ldtset.Tables[14]).FirstOrDefault();


                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.idoBase.organization_address_id > 0)
                            {
                                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ientcompanyAddress = new srvMasterServiceUtility().OpenPortalAddress(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.idoBase.organization_address_id);
                            }

                            //Local Employer Person Employed Position Detail
                            if (ldtset.Tables[22] != null && ldtset.Tables[22].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationEmployedPersonDetail = blBase.GetList<busInvestorPermitApplicationEmployedPersonDetail>(ldtset.Tables[22]).ToList();
                            }

                            //Local Employer ThreshHold Detail
                            if (ldtset.Tables[24] != null && ldtset.Tables[24].Rows.Count > 0)
                            {
                                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationInvestmentThreshold = blBase.GetList<busInvestorPermitApplicationInvestmentThreshold>(ldtset.Tables[24]).ToList();
                            }


                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.idoBase.investor_permit_application_company_detail_id > 0)
                            {
                                if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                {
                                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_employer_value).ToList();

                                    if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationDocuments != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                    {
                                        foreach (var document in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.ilstbusInvestorPermitApplicationDocuments)
                                        {
                                            document.ilstbusInvestorPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                                .Where(x => x.idoBase.investor_permit_application_document_id == document.idoBase.investor_permit_application_document_id
                                                && document.idoBase.document_for_source_id == ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationCompanyDetail.idoBase.investor_permit_application_company_detail_id).ToList();

                                            //var DocFile = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                            foreach (var docDetail in document.ilstbusInvestorPermitApplicationDocumentsDetail)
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

                        //Required Info
                        if (ldtset.Tables[21] != null && ldtset.Tables[21].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusAppealApplicationRequiredInformation = blBase.GetList<busAppealApplicationRequiredInformation>(ldtset.Tables[21]).FirstOrDefault();

                            if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                            {
                                ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusInvestorPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_required_value).ToList();

                                if (ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusInvestorPermitApplicationDocuments != null && ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusInvestorPermitApplicationDocuments.Count > 0 && lstApplicationDocDetail != null)
                                {
                                    foreach (var document in ibusPermitApplication.ibusAppealApplicationRequiredInformation.ilstbusInvestorPermitApplicationDocuments)
                                    {
                                        document.ilstbusInvestorPermitApplicationDocumentsDetail = lstApplicationDocDetail
                                            .Where(x => x.idoBase.investor_permit_application_document_id == document.idoBase.investor_permit_application_document_id
                                            && document.idoBase.document_for_source_id == ibusPermitApplication.idoBase.permit_application_id).ToList();

                                        //var DocFile = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(ldtset.Tables[23]).ToList();

                                        foreach (var docDetail in document.ilstbusInvestorPermitApplicationDocumentsDetail)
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

                        //Receipt
                        if (ldtset.Tables[23] != null && ldtset.Tables[23].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusReceipt = blBase.GetList<busReceipt>(ldtset.Tables[23]).FirstOrDefault();
                        }

                        // Offline Transaction
                        if (ldtset.Tables[28] != null && ldtset.Tables[28].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusOfflinePaymentTransaction = blBase.GetList<busOfflinePaymentTransaction>(ldtset.Tables[28]).FirstOrDefault();
                        }

                        if (ldtset.Tables[29] != null && ldtset.Tables[29].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments = blBase.GetList<busInvestorPermitApplicationDocuments>(ldtset.Tables[29]).FirstOrDefault();

                        }

                        if (ldtset.Tables[30] != null && ldtset.Tables[30].Rows.Count > 0)
                        {
                            List<busInvestorPermitApplicationDocumentsDetail> lstApplicationDocDetaillReq = new List<busInvestorPermitApplicationDocumentsDetail>();
                            lstApplicationDocDetaillReq = blBase.GetList<busInvestorPermitApplicationDocumentsDetail>(ldtset.Tables[30]).ToList();

                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments != null && lstApplicationDocDetaillReq != null)
                            {
                                ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.ilstbusInvestorPermitApplicationDocumentsDetail = lstApplicationDocDetaillReq
                                    .Where(x => x.idoBase.investor_permit_application_document_id == ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.idoBase.investor_permit_application_document_id).ToList();

                                foreach (var docDetail in ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.ilstbusInvestorPermitApplicationDocumentsDetail)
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
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SubmitInvestorPermitApplication()
        {
            try
            {
                if (ibusPermitApplication.errorMsgList == null)
                    ibusPermitApplication.errorMsgList = new List<uMessage>();

                if (ibusPermitApplication.userInfo == null)
                    ibusPermitApplication.userInfo = DBInfo.iDBInfo.iUserInfo;
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {

                    ValidationAppealApplicationSubmit();
                    if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                    {
                        DeletePIUpliftDocumentIfApplicantsDidnotoverstay();
                        ibusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.application_payment_progress_status_value;

                        //External Status
                        ibusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.ExternalApplication.application_payment_progress_status_value;

                        ibusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.verification_recommendation_value;
                        ibusPermitApplication.idoBase.stage_value = PermitApplicationConstants.PermitApplication.verification_stage_value;
                        ibusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.pending_verification_action_value;
                        ibusPermitApplication.idoBase.submitted_date = DateTime.Now;
                        JWTUserData lJWTUserData = ApplicationWrapper.GetDesrializedJWTUserData();
                        ibusPermitApplication.idoBase.submitted_by_source_value = lJWTUserData.Login_Type;
                        ibusPermitApplication.idoBase.submitted_by_source_primary_key = lJWTUserData.user_serial_id;
                        //ibusPermitApplication.idoBase.work_flow_id = PermitApplicationConstants.PermitApplication.InitialWorkFlowId;
                        Save();

                        LoadandSaveApplicationFees();

                        if (ibusPermitApplication.idoBase.application_type_value == PermitApplicationConstants.PermitApplication.Application_Balance)
                        {
                            InitiateWorkflow();
                            SentEmailtoIndividualUserforBalanceApplicationSubmission(ibusPermitApplication.userInfo, ibusPermitApplication);
                        }
                        else
                        {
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

        public void DeletePIUpliftDocumentIfApplicantsDidnotoverstay()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    if (ibusPermitApplication.idoBase.did_you_overstay_with_existing_permit == "N" || string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.did_you_overstay_with_existing_permit))
                    {
                        if (ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.idoBase != null)
                        {
                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.ilstbusInvestorPermitApplicationDocumentsDetail != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.ilstbusInvestorPermitApplicationDocumentsDetail.Count > 0)
                            {
                                foreach (var obj in ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments.ilstbusInvestorPermitApplicationDocumentsDetail)
                                {
                                    blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(obj);
                                    lblInvestorPermitApplicationDocumentsDetail.DeleteInvestorPermitAppDocumentFile();
                                    lblInvestorPermitApplicationDocumentsDetail.DeleteInvestorPermitAppDocumentDetail();
                                }
                                blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(ibusPermitApplication.ibusInvestorPermitApplication.ibusPIUpliftDocuments);
                                lblInvestorPermitApplicationDocuments.DeleteInvestorPermitApplicationDocuments();
                            }
                        }
                    }

                    if (ibusPermitApplication.ibusInvestorPermitApplication.idoBase.is_additional_info_include == "N" || string.IsNullOrWhiteSpace(ibusPermitApplication.ibusInvestorPermitApplication.idoBase.is_additional_info_include))
                    {
                        if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.idoBase != null)
                        {
                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail.Count > 0)
                            {
                                foreach (var obj in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail)
                                {
                                    blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(obj);
                                    lblInvestorPermitApplicationDocumentsDetail.DeleteInvestorPermitAppDocumentFile();
                                    lblInvestorPermitApplicationDocumentsDetail.DeleteInvestorPermitAppDocumentDetail();
                                }
                                blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments);
                                lblInvestorPermitApplicationDocuments.DeleteInvestorPermitApplicationDocuments();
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
                if (ibusPermitApplication.ibusInvestorPermitApplication != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail != null)
                {
                    // Thread SecondThread = null;
                    // SecondThread = new Thread(
                    //new ThreadStart(() => SentEmailtoIndividualUserforSubmission(ibusPermitApplication.userInfo, ibusPermitApplication)));
                    // //SecondThread.IsBackground = true;
                    // //SecondThread.Start();
                    SentEmailtoIndividualUserforSubmission(ibusPermitApplication.userInfo, ibusPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SavePermitApplication(busPermitApplication aibusPermitApplication)
        {
            try
            {
                busPermit lbusPermit = new busPermit();

                if (aibusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Investor_permit_category && aibusPermitApplication.idoBase.application_type_value == PermitApplicationConstants.PermitApplication.Application_Balance)
                {
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.exisiting_permit_number))
                    {
                        cdoPermit lcdoPermit = dlBase.Select<cdoPermit>(new string[] { "IBMS_PERMIT_REF_NO" }, new string[] { "=" }, new object[] { aibusPermitApplication.idoBase.exisiting_permit_number }).FirstOrDefault();
                        if (lcdoPermit != null)
                        {
                            lbusPermit.idoBase.ibms_permit_ref_no = lcdoPermit.ibms_permit_ref_no;
                        }
                    }
                    lbusPermit.idoBase.is_status_updated = MasterConstants.NoConst;
                }
                else
                {
                    lbusPermit.idoBase.is_status_updated = MasterConstants.YesConst;
                }
                lbusPermit.idoBase.permit_application_id = aibusPermitApplication.idoBase.permit_application_id;
                lbusPermit.idoBase.passport_no = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.passport_number;
                lbusPermit.idoBase.permit_category_value = aibusPermitApplication.idoBase.permit_category_value;
                lbusPermit.idoBase.nationality_value = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.nationality_value;
                lbusPermit.idoBase.permit_type_value = aibusPermitApplication.idoBase.permit_type_value;
                lbusPermit.idoBase.permit_status_value = PermitApplicationConstants.PermitApplication.permit_status_value;

                //For IBMS
                lbusPermit.idoBase.passport_expiry_date = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.date_of_expiry;
                lbusPermit.idoBase.first_name = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.given_names;
                lbusPermit.idoBase.last_name = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.surname;
                lbusPermit.idoBase.date_of_birth = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.date_of_birth;
                lbusPermit.idoBase.GENDER_VALUE = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.gender_value;
                lbusPermit.idoBase.application_type_value = aibusPermitApplication.idoBase.application_type_value;
                lbusPermit.idoBase.applicant_type_value = PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value;
                lbusPermit.idoBase.source_primary_id = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;



                lbusPermit.idoBase.issued_date = DateTime.Now;
                lbusPermit.idoBase.valid_from_date = DateTime.Now;
                lbusPermit.idoBase.valid_to_date = lbusPermit.idoBase.valid_from_date.Value.AddYears(1).AddMilliseconds(-1);


                new blPermit(lbusPermit).SavePermit();

                DependentDetailInserttoPermit(aibusPermitApplication);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void DependentDetailInserttoPermit(busPermitApplication aibusPermitApplication)
        {
            try
            {
                if (aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    foreach (var obj in aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
                    {
                        busPermit lbusPermit = new busPermit();
                        if (aibusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Investor_permit_category && aibusPermitApplication.idoBase.application_type_value == PermitApplicationConstants.PermitApplication.Application_Balance)
                        {
                            if (!string.IsNullOrWhiteSpace(ibusPermitApplication.idoBase.exisiting_permit_number))
                            {
                                cdoPermit lcdoPermit = dlBase.Select<cdoPermit>(new string[] { "IBMS_PERMIT_REF_NO" }, new string[] { "=" }, new object[] { obj.idoBase.exisiting_permit_number }).FirstOrDefault();
                                if (lcdoPermit != null)
                                {
                                    lbusPermit.idoBase.ibms_permit_ref_no = lcdoPermit.ibms_permit_ref_no;
                                }
                            }
                            lbusPermit.idoBase.is_status_updated = MasterConstants.NoConst;
                        }
                        else
                        {
                            lbusPermit.idoBase.is_status_updated = MasterConstants.YesConst;
                        }
                        lbusPermit.idoBase.permit_application_id = aibusPermitApplication.idoBase.permit_application_id;
                        lbusPermit.idoBase.passport_no = obj.idoBase.passport_number;
                        lbusPermit.idoBase.permit_category_value = aibusPermitApplication.idoBase.permit_category_value;
                        lbusPermit.idoBase.nationality_value = obj.idoBase.country_of_passport_value;
                        lbusPermit.idoBase.permit_type_value = aibusPermitApplication.idoBase.permit_type_value;
                        lbusPermit.idoBase.permit_status_value = PermitApplicationConstants.PermitApplication.permit_status_value;


                        //For IBMS
                        lbusPermit.idoBase.passport_expiry_date = obj.idoBase.date_of_expiry;
                        lbusPermit.idoBase.first_name = obj.idoBase.given_names;
                        lbusPermit.idoBase.last_name = obj.idoBase.surname;
                        lbusPermit.idoBase.date_of_birth = obj.idoBase.date_of_birth;
                        lbusPermit.idoBase.GENDER_VALUE = obj.idoBase.gender_value;

                        lbusPermit.idoBase.application_type_value = aibusPermitApplication.idoBase.application_type_value;
                        lbusPermit.idoBase.applicant_type_value = PermitApplicationConstants.PermitApplication.document_for_dependent_value;
                        lbusPermit.idoBase.source_primary_id = obj.idoBase.investor_permit_application_primary_applicant_dependents_detail_id;

                        lbusPermit.idoBase.issued_date = DateTime.Now;
                        lbusPermit.idoBase.valid_from_date = DateTime.Now;
                        lbusPermit.idoBase.valid_to_date = lbusPermit.idoBase.valid_from_date.Value.AddYears(1).AddMilliseconds(-1);

                        new blPermit(lbusPermit).SavePermit();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SentEmailtoIndividualUserforSubmission(UserInfo userInfo, busPermitApplication aibusPermitApplication)
        {
            try
            {
                //SavePermitApplication(aibusPermitApplication);
                string PrimaryContactMail = "";
                string ContactName = "";

                busIndividualUser lbusIndividualUser = new busIndividualUser();


                string ccmailids = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.email_id;

                if (aibusPermitApplication.idoBase.applied_by_value == "INDIL")
                {
                    lbusIndividualUser = new busIndividualUser()
                    {
                        idoBase = new cdoIndividualUser()
                        {
                            individual_user_id = aibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blIndividualUser(lbusIndividualUser).Refresh();

                    PrimaryContactMail = lbusIndividualUser.idoBase.verified_email_id;
                    ContactName = lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.last_name;
                }

                if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null && !string.IsNullOrWhiteSpace(PrimaryContactMail))
                {
                    List<string> paramerters = GetParametersForApplicationSumbissionEmail
                        (aibusPermitApplication, lbusIndividualUser, ContactName);
                    cdoCommunicationTracking lcdoCommunicationTracking =
                        EmailWrapper.SendEmail(PrimaryContactMail, paramerters,
                        EmailTemplatesConstants.Individual_PermitApplicationsumbited,
                        userInfo, null, ccmailids);
                    InsertPermitApplicationEmailHistory(lcdoCommunicationTracking, aibusPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }


        private void SentEmailtoIndividualUserforBalanceApplicationSubmission(UserInfo userInfo, busPermitApplication aibusPermitApplication)
        {
            try
            {
                string PrimaryContactMail = "";
                string ContactName = "";

                busIndividualUser lbusIndividualUser = new busIndividualUser();


                string ccmailids = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.email_id;

                if (aibusPermitApplication.idoBase.applied_by_value == "INDIL")
                {
                    lbusIndividualUser = new busIndividualUser()
                    {
                        idoBase = new cdoIndividualUser()
                        {
                            individual_user_id = aibusPermitApplication.idoBase.applied_by_source_id
                        }
                    };

                    new blIndividualUser(lbusIndividualUser).Refresh();

                    PrimaryContactMail = lbusIndividualUser.idoBase.verified_email_id;
                    ContactName = lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.last_name;
                }

                if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null && !string.IsNullOrWhiteSpace(PrimaryContactMail))
                {
                    List<string> paramerters = GetParametersForApplicationSumbissionEmail
                        (aibusPermitApplication, lbusIndividualUser, ContactName);
                    cdoCommunicationTracking lcdoCommunicationTracking =
                        EmailWrapper.SendEmail(PrimaryContactMail, paramerters,
                        EmailTemplatesConstants.Individual_PermitBalanceApplicationsumbited,
                        userInfo, null, ccmailids);
                    InsertPermitApplicationEmailHistory(lcdoCommunicationTracking, aibusPermitApplication);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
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

        private List<string> GetParametersForApplicationSumbissionEmail(busPermitApplication aibusPermitApplication, busIndividualUser abusIndividualUser, string contactName)
        {
            List<string> lststring = new List<string>();
            try
            {
                string individual_User_Name = "";
                if (abusIndividualUser != null)
                {
                    individual_User_Name = abusIndividualUser.idoBase.first_name + " " + abusIndividualUser.idoBase.last_name;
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
                string dependentCount = "0";

                if (aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null &&
                    aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    dependentCount = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count().ToString();
                }

                string dependentnames = string.Empty;

                if (aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null &&
                   aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    foreach (var obj in aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
                    {
                        // Concatenate each dependent's name, with a space between the first and last name
                        string fullName = string.Concat(obj.idoBase.given_names, " ", obj.idoBase.surname);

                        // Append the full name to the dependentnames string with a separator (e.g., comma and space)
                        if (!string.IsNullOrEmpty(dependentnames))
                        {
                            dependentnames += ", "; // Add a comma and space if there are already names in the string
                        }

                        dependentnames += fullName;
                    }

                }

                //0
                lststring.Add(permitType);
                string fullname = aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " +
                    aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.surname;
                //1
                lststring.Add(individual_User_Name);
                //2
                lststring.Add(ibusPermitApplication.idoBase.permit_application_no);
                //3
                lststring.Add(ibusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                //4
                lststring.Add(fullname);
                //5
                lststring.Add(aibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.passport_number);
                //6
                lststring.Add(dependentCount);
                //7
                lststring.Add(dependentnames);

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

                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllFeesBasedOnReferenceTypefromMaster",
                        new string[] { "@PERMIT_TYPE", "@APPLICATION_TYPE", "@APPLICATION_CATEGORY", "@ISQUALIFIED", "@TYPE_OF_INDUSTRY", "@PERMIT_APPLICATION_ID" },
                      new object[] { ibusPermitApplication.idoBase.permit_type_value, ibusPermitApplication.idoBase.application_type_value,
                          ibusPermitApplication.idoBase.application_category_value, Is_qualified, ibusPermitApplication.ibusWorkPermitApplication.idoBase.industry_type_questioner_value,
                      ibusPermitApplication.idoBase.permit_application_id});


                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        ibusPermitApplication.ibusInvestorPermitApplication.ilstbusInvestorPermitApplicationFees = new List<busInvestorPermitApplicationFees>();

                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busInvestorPermitApplicationFees lbusInvestorPermitApplicationFees = new busInvestorPermitApplicationFees();

                                lbusInvestorPermitApplicationFees.idoBase.investor_permit_application_id = ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationFees.idoBase.fees_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }

                                CalculateFeeAmount(ldtset, lbusInvestorPermitApplicationFees, feeType);


                                lbusInvestorPermitApplicationFees.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                blInvestorPermitApplicationFees lblInvestorPermitApplicationFees = new blInvestorPermitApplicationFees(lbusInvestorPermitApplicationFees);
                                lblInvestorPermitApplicationFees.Save();

                                ibusPermitApplication.ibusInvestorPermitApplication.ilstbusInvestorPermitApplicationFees.Add(lbusInvestorPermitApplicationFees);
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

        private static void CalculateFeeAmount(DataSet ldtset, busInvestorPermitApplicationFees abusInvestorPermitApplicationFees, string feeType)
        {
            try
            {
                decimal Fee_Amount = abusInvestorPermitApplicationFees.idoBase.fees_amount;

                if (!string.IsNullOrWhiteSpace(feeType) && string.Equals(feeType, "ISSFE"))
                {
                    int Total_Dependents = 0;

                    if (ldtset.Tables[0] != null && ldtset.Tables[1].Rows.Count > 0)
                    {
                        Total_Dependents = Convert.ToInt32(ldtset.Tables[1].Rows[0][0]);
                    }
                    int Issuance_fee_for_count = Total_Dependents;

                    Fee_Amount = Fee_Amount * Issuance_fee_for_count;
                }

                if (abusInvestorPermitApplicationFees.idoBase.tax_percentage > 0)
                {
                    abusInvestorPermitApplicationFees.idoBase.tax_amount = (Fee_Amount) * (abusInvestorPermitApplicationFees.idoBase.tax_percentage / 100);
                }
                else
                {
                    abusInvestorPermitApplicationFees.idoBase.tax_amount = 0;
                }

                abusInvestorPermitApplicationFees.idoBase.fees_amount = Math.Round(Fee_Amount, 2);
                abusInvestorPermitApplicationFees.idoBase.tax_amount = Math.Round(abusInvestorPermitApplicationFees.idoBase.tax_amount, 2);
                abusInvestorPermitApplicationFees.idoBase.total_fee = abusInvestorPermitApplicationFees.idoBase.fees_amount + abusInvestorPermitApplicationFees.idoBase.tax_amount;

                abusInvestorPermitApplicationFees.idoBase.total_fee = Math.Round(abusInvestorPermitApplicationFees.idoBase.total_fee, 2);


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void OpenInvestorPermitApplicationWithAllChild(bool is_Recom = false)
        {
            try
            {
                if (ibusPermitApplication.ibusInvestorPermitApplication != null && ibusPermitApplication.ibusInvestorPermitApplication.idoBase != null && ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id > 0)
                {
                    Open();
                    ibusPermitApplication.idoBase.is_qualified_employer = CheckEmployerIsqualifiedOrNot(ibusPermitApplication.idoBase.applied_for_employer_id);
                    LoadAllPermitApplicationChilds();
                    if (is_Recom)
                    {
                        LoadWorkflowandStep();
                    }
                    CalculateApplicationElapsedDays();
                    IsAssigedToCurrentOfficer();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadAllPermitApplicationChilds()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_GetInvestorPermitApplication", new string[] { "@INVESTOR_PERMIT_APPLICATION_ID" },
                        new object[] { ibusPermitApplication.idoBase.permit_application_id });
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        // Assigned Officer History
                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory = blBase.GetList<busPermitApplicationAssignedOfficerHistory>(ldtset.Tables[0]).ToList();
                            foreach (var officerHistory in ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory)
                            {
                                officerHistory.idoBase.assigned_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(officerHistory.idoBase.assigned_by);
                                officerHistory.idoBase.assigned_to_full_name = AdminWrapper.GetUserFullNameByUserLoginId(officerHistory.idoBase.assigned_to);
                            }
                            if (ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory != null && ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory.Count > 0)
                            {
                                ibusPermitApplication.idoBase.assigned_by_full_name = ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.permit_application_assigned_officer_history_id).FirstOrDefault().idoBase.assigned_by_full_name;
                                ibusPermitApplication.idoBase.assigned_Date = ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.permit_application_assigned_officer_history_id).FirstOrDefault().idoBase.assigned_date;
                            }
                        }

                        // Status History
                        if (ldtset.Tables[1] != null && ldtset.Tables[1].Rows.Count > 0)
                        {
                            ibusPermitApplication.ilstbusPermitApplicationStatusHistory = blBase.GetList<busPermitApplicationStatusHistory>(ldtset.Tables[1]).ToList();
                            if (ibusPermitApplication.ilstbusPermitApplicationStatusHistory != null && ibusPermitApplication.ilstbusPermitApplicationStatusHistory.Count > 0)
                            {
                                foreach (var statusHistory in ibusPermitApplication.ilstbusPermitApplicationStatusHistory)
                                {
                                    statusHistory.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(statusHistory.idoBase.changed_by);
                                }
                            }
                        }

                        // Email History
                        if (ldtset.Tables[2] != null && ldtset.Tables[2].Rows.Count > 0)
                        {
                            ibusPermitApplication.ilstbusPermitApplicationEmailHistory = blBase.GetList<busPermitApplicationEmailHistory>(ldtset.Tables[2]).ToList();
                            if (ibusPermitApplication.ilstbusPermitApplicationEmailHistory != null && ibusPermitApplication.ilstbusPermitApplicationEmailHistory.Count > 0)
                            {
                                foreach (var emailHistory in ibusPermitApplication.ilstbusPermitApplicationEmailHistory)
                                {
                                    emailHistory.ientCommunicationTracking = AdminWrapper.GetCommunicationTrackingInformationbyCommunicationTrackingId(emailHistory.idoBase.email_tracking_id);
                                }
                            }
                        }


                        // InvestorPermit Application Primary Applicant Detail
                        if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantDetail>(ldtset.Tables[3]).FirstOrDefault();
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
        private void IsAssigedToCurrentOfficer()
        {
            try
            {
                if (ibusPermitApplication.ibusInvestorPermitApplication.idoBase.permit_application_id > 0)
                {
                    busPermitApplicationAssignedOfficerHistory lbusPermitApplicationAssignedOfficerHistory = new busPermitApplicationAssignedOfficerHistory();
                    if (ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory == null || ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory.Count == 0)
                    {
                        lbusPermitApplicationAssignedOfficerHistory =
                         dlBase.Select<busPermitApplicationAssignedOfficerHistory>(new string[] { "PERMIT_APPLICATION_ID" },
                         new string[] { "=" },
                         new object[] { ibusPermitApplication.ibusInvestorPermitApplication.idoBase.permit_application_id }).OrderByDescending(x => x.idoBase.permit_application_assigned_officer_history_id).FirstOrDefault();
                    }
                    else if (ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory.Count > 0)
                    {
                        lbusPermitApplicationAssignedOfficerHistory = ibusPermitApplication.ilstbusPermitApplicationAssignedOfficerHistory.OrderByDescending(x => x.idoBase.permit_application_assigned_officer_history_id).FirstOrDefault();
                    }

                    ShowSelfAssingedAndReAssinged(lbusPermitApplicationAssignedOfficerHistory);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveAssitingPersonDeclarationWithComments()
        {
            try
            {
                //Application Declaration Comments
                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationDeclarationComment != null)
                {
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationDeclarationComment.idoBase.investor_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;
                    blInvestorPermitApplicationDeclarationComment lblInvestorPermitApplicationDeclarationComment = new blInvestorPermitApplicationDeclarationComment(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ibusInvestorPermitApplicationDeclarationComment);
                    lblInvestorPermitApplicationDeclarationComment.SaveDeclarationComment();
                }

                //Application Declaration
                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDeclaration != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDeclaration.Count > 0)
                {
                    foreach (busInvestorPermitApplicationDeclaration lbusInvestorPermitApplicationDeclaration in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationDeclaration)
                    {
                        lbusInvestorPermitApplicationDeclaration.idoBase.investor_permit_application_primary_applicant_detail_id = ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id;
                        blInvestorPermitApplicationDeclaration lblInvestorPermitApplicationDeclaration = new blInvestorPermitApplicationDeclaration(lbusInvestorPermitApplicationDeclaration);

                        lblInvestorPermitApplicationDeclaration.SaveApplicationDeclaration();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public entListString LoadRejectionReason(long Permit_Application_ID)
        {
            entListString lentListString = new entListString();
            List<busPermitApplicationRecommendation> lstbusPermitApplicationRecommendation = new List<busPermitApplicationRecommendation>();
            try
            {
                if (Permit_Application_ID > 0)
                {
                    lstbusPermitApplicationRecommendation = LoadRecomandationBYPermitApplicationID(Permit_Application_ID);

                    if (lstbusPermitApplicationRecommendation != null && lstbusPermitApplicationRecommendation.Count > 0)
                    {
                        //busPermitApplicationRecommendation lbusPermitApplicationRecommendation = lstbusPermitApplicationRecommendation[0];

                        busPermitApplicationRecommendation lbusPermitApplicationRecommendation = dlBase.Select<busPermitApplicationRecommendation>(
                                  new string[] { "PERMIT_APPLICATION_ID", "RECOMMENDATION_VALUE", "RECOMMENDED_FOR_VALUE" }, new string[] { "=", "=", "=" },
                                  new object[] { Permit_Application_ID, PermitApplicationConstants.PermitApplication.rejected_recommendation_value, PermitApplicationConstants.PermitApplication.rejected_recommended_for_value }).FirstOrDefault();


                        if (lbusPermitApplicationRecommendation != null && lbusPermitApplicationRecommendation.idoBase != null)
                        {
                            List<busPermitApplicationRecommendationRejectReason> lstbusPermitApplicationRecommendationRejectReason = new List<busPermitApplicationRecommendationRejectReason>();

                            List<cdoPermitApplicationRecommendationRejectReason> lstcdoPermitApplicationRecommendationRejectReason = new List<cdoPermitApplicationRecommendationRejectReason>();

                            lstcdoPermitApplicationRecommendationRejectReason = dlBase.Select<cdoPermitApplicationRecommendationRejectReason>(new string[] { "PERMIT_APPLICATION_RECOMMENDATION_ID" }, new string[] { "=" }, new object[] { lbusPermitApplicationRecommendation.idoBase.permit_application_recommendation_id }).ToList();

                            if (lstcdoPermitApplicationRecommendationRejectReason != null && lstcdoPermitApplicationRecommendationRejectReason.Count > 0)
                            {
                                //entListString lstentListString=new entListString();
                                foreach (cdoPermitApplicationRecommendationRejectReason lcdoPermitApplicationRecommendationRejectReason in lstcdoPermitApplicationRecommendationRejectReason)
                                {
                                    string reject_reason_single = string.Empty;
                                    if (lcdoPermitApplicationRecommendationRejectReason.is_checked == MasterConstants.YesConst)
                                    {
                                        if (lcdoPermitApplicationRecommendationRejectReason.reason_value != PermitApplicationConstants.PermitApplication.other_reject_reason_value && lcdoPermitApplicationRecommendationRejectReason.reason_value != PermitApplicationConstants.PermitApplication.section_reject_reason_value)
                                        {
                                            reject_reason_single = lcdoPermitApplicationRecommendationRejectReason.reason_description;
                                        }
                                        else if (lcdoPermitApplicationRecommendationRejectReason.reason_value == PermitApplicationConstants.PermitApplication.other_reject_reason_value)
                                        {
                                            reject_reason_single = lcdoPermitApplicationRecommendationRejectReason.other_reason;
                                        }
                                        else if (lcdoPermitApplicationRecommendationRejectReason.reason_value == PermitApplicationConstants.PermitApplication.section_reject_reason_value)
                                        {
                                            if (!string.IsNullOrWhiteSpace(lcdoPermitApplicationRecommendationRejectReason.reason_description))
                                            {
                                                // Replace first <span></span> with section_suffix_1
                                                string firstReplacement = ReplaceFirstOccurrence(lcdoPermitApplicationRecommendationRejectReason.reason_description, "<span></span>", lcdoPermitApplicationRecommendationRejectReason.section_suffix_1);

                                                // Replace second <span></span> with section_suffix_2
                                                reject_reason_single = ReplaceFirstOccurrence(firstReplacement, "<span></span>", lcdoPermitApplicationRecommendationRejectReason.section_suffix_2);


                                                //reject_reason_single = lcdoPermitApplicationRecommendationRejectReason.reason_description.Replace("<span></span>", lcdoPermitApplicationRecommendationRejectReason.section_suffix_1);
                                                //reject_reason_single = reject_reason_single.Replace("<span></span>", lcdoPermitApplicationRecommendationRejectReason.section_suffix_2);
                                            }
                                        }
                                        lentListString.Data.Add(reject_reason_single);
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
            return lentListString;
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
        private List<busPermitApplicationRecommendation> LoadRecomandationBYPermitApplicationID(long Permit_Application_ID)
        {
            List<busPermitApplicationRecommendation> lstbusPermitApplicationRecommendation = new List<busPermitApplicationRecommendation>();
            List<cdoPermitApplicationRecommendation> lstcdoPermitApplicationRecommendation = new List<cdoPermitApplicationRecommendation>();
            try
            {
                if (Permit_Application_ID > 0)
                {
                    lstcdoPermitApplicationRecommendation = dlBase.Select<cdoPermitApplicationRecommendation>(
                             new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" },
                             new object[] { Permit_Application_ID }).ToList();

                    if (lstcdoPermitApplicationRecommendation != null && lstcdoPermitApplicationRecommendation.Count > 0)
                    {
                        foreach (var obj in lstcdoPermitApplicationRecommendation)
                        {
                            busPermitApplicationRecommendation lbusPermitApplicationRecommendation = new busPermitApplicationRecommendation();
                            lbusPermitApplicationRecommendation.idoBase = obj;

                            lstbusPermitApplicationRecommendation.Add(lbusPermitApplicationRecommendation);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstbusPermitApplicationRecommendation;
        }

        #region Validate Dependent Info

        public busInvestorPermitApplicationPrimaryApplicantDetail ValidateDependantInfomation()
        {
            entStringData lentStringData = new entStringData();

            if (ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();

            try
            {
                List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = LoadDependentDetailBasedonPermitApplicationId();

                ValidateDependentDetail(ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail;
        }

        public List<busInvestorPermitApplicationDocuments> LoadPermitApplicationDocument()
        {
            List<busInvestorPermitApplicationDocuments> lstApplicantionDOc = new List<busInvestorPermitApplicationDocuments>();

            try
            {
                ibusPermitApplication.idoBase.Reference_Type = PermitApplicationConstants.PermitApplication.document_for_dependent_value;
                lstApplicantionDOc = new blInvestorPermitApplication(ibusPermitApplication).LoadPermitApplicationDocument(ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id,
     0, PermitApplicationConstants.PermitApplication.document_for_dependent_value);



            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstApplicantionDOc;
        }


        private List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> LoadDependentDetailBasedonPermitApplicationId()
        {
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    Open();
                    DataSet ldtset = dlBase.SelectSP("APP_SP_Load_Investor_Application_Childs", new string[] { "@PERMIT_APPLICATION_ID" },
     new object[] { ibusPermitApplication.idoBase.permit_application_id });
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {

                        // Document and DocumentDetail
                        List<busInvestorPermitApplicationDocuments> lstApplicantionDOc = new List<busInvestorPermitApplicationDocuments>();
                        List<busInvestorPermitApplicationDocumentsDetail> lstApplicationDocDetail = new List<busInvestorPermitApplicationDocumentsDetail>();

                        //if (ldtset.Tables[3] != null && ldtset.Tables[3].Rows.Count > 0)
                        //{
                        //    lstApplicantionDOc = blBase.GetList<busInvestorPermitApplicationDocuments>(ldtset.Tables[3]).ToList();

                        //}

                        //if (ldtset.Tables[4] != null && ldtset.Tables[4].Rows.Count > 0)
                        //{
                        //    lstApplicationDocDetail = blBase.GetList<busInvestorPermitApplicationDocumentsDetail>(ldtset.Tables[4]).ToList();
                        //}

                        //List<entDocumentFile> lstdocfile = new List<entDocumentFile>();

                        //if (ldtset.Tables[5] != null && ldtset.Tables[5].Rows.Count > 0)
                        //{
                        //    lstdocfile = GetDocumentfilefromDataTable(ldtset.Tables[5]);
                        //}

                        // InvestorPermit Application Information
                        if (ldtset.Tables[7] != null && ldtset.Tables[7].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication = blBase.GetList<busInvestorPermitApplication>(ldtset.Tables[7]).FirstOrDefault();
                        }

                        lstApplicantionDOc = LoadPermitApplicationDocument();

                        // InvestorPermit Application Primary Applicant Dependents Detail

                        List<busInvestorPermitApplicationCharacterDeclaration> lstdeclaration = new List<busInvestorPermitApplicationCharacterDeclaration>();
                        List<busInvestorPermitApplicationDependentCharactorDeclarationComment> lstdeclarationcmt = new List<busInvestorPermitApplicationDependentCharactorDeclarationComment>();

                        if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                        {

                            lstdeclaration = blBase.GetList<busInvestorPermitApplicationCharacterDeclaration>(ldtset.Tables[20]).ToList();
                        }

                        if (ldtset.Tables[16] != null && ldtset.Tables[16].Rows.Count > 0)
                        {

                            lstdeclarationcmt = blBase.GetList<busInvestorPermitApplicationDependentCharactorDeclarationComment>(ldtset.Tables[16]).ToList();
                        }
                        if (ldtset.Tables[12] != null && ldtset.Tables[12].Rows.Count > 0)
                        {
                            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail = blBase.GetList<busInvestorPermitApplicationPrimaryApplicantDependentsDetail>(ldtset.Tables[12]).ToList();
                            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null &&
                                 ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                            {
                                foreach (var Dependent in ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
                                {
                                    if (ldtset.Tables[20] != null && ldtset.Tables[20].Rows.Count > 0)
                                    {
                                        if (Dependent.ilstbusInvestorPermitApplicationCharacterDeclaration == null)
                                            Dependent.ilstbusInvestorPermitApplicationCharacterDeclaration = new List<busInvestorPermitApplicationCharacterDeclaration>();

                                        if (lstdeclaration != null && lstdeclaration.Count > 0)
                                        {
                                            Dependent.ilstbusInvestorPermitApplicationCharacterDeclaration = lstdeclaration.Where(x => x.idoBase.declaration_source_id == Dependent.idoBase.investor_permit_application_primary_applicant_dependents_detail_id).ToList();
                                        }
                                    }

                                    if (lstdeclarationcmt != null && lstdeclarationcmt.Count > 0)
                                    {
                                        Dependent.ibusInvestorPermitApplicationDependentCharactorDeclarationComment = lstdeclarationcmt.Where(x => x.idoBase.investor_permit_application_primary_applicant_dependents_detail_id == Dependent.idoBase.investor_permit_application_primary_applicant_dependents_detail_id).FirstOrDefault();
                                    }

                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        foreach (busInvestorPermitApplicationDocuments LbusInvestorPermitApplicationDocuments in lstApplicantionDOc)
                                        {
                                            if (LbusInvestorPermitApplicationDocuments.idoBase.document_for_source_id == 0)
                                            {
                                                LbusInvestorPermitApplicationDocuments.idoBase.document_for_source_id = Dependent.idoBase.investor_permit_application_primary_applicant_dependents_detail_id;
                                                LbusInvestorPermitApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_dependent_value;
                                            }

                                        }
                                    }

                                    if (lstApplicantionDOc != null && lstApplicantionDOc.Count > 0)
                                    {
                                        Dependent.ilstbusInvestorPermitApplicationDocuments = lstApplicantionDOc.Where(x => x.idoBase.document_for_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value &&
                                        x.idoBase.document_for_source_id == Dependent.idoBase.investor_permit_application_primary_applicant_dependents_detail_id
                                        &&
                                        x.idoBase.investor_permit_application_id == ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id
                                        ).ToList();
                                        ibusPermitApplication.idoBase.ReferenceDOB = Dependent.idoBase.date_of_birth;
                                        new blInvestorPermitApplication(ibusPermitApplication).LoadDocumentfromMasterConfig(Dependent.ilstbusInvestorPermitApplicationDocuments);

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
            return ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail;
        }

        private void ValidateDependentDetail(List<busInvestorPermitApplicationPrimaryApplicantDependentsDetail> listbusWorkPermitApplicationPrimaryApplicantDependentsDetail)
        {
            try
            {
                if (listbusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && listbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                {
                    foreach (busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail in listbusWorkPermitApplicationPrimaryApplicantDependentsDetail)
                    {
                        ValidateDependentCharacterDeclaration(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail);
                        ValidateDependentDocument(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        private void ValidateDependentDocument(busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
        {
            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
            try
            {
                if (lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationDocuments != null && lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationDocuments.Count > 0)
                {
                    foreach (var obj in lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationDocuments)
                    {
                        if (lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.relationship_value != "SPOSE")
                        {
                            if (obj.idoBase.document_type_value == "CCMCS")
                            {
                                obj.idoBase.is_mandatory = MasterConstants.NoConst;
                            }
                        }

                        if (obj.idoBase.is_mandatory == MasterConstants.YesConst)
                        {
                            if (obj.ilstbusInvestorPermitApplicationDocumentsDetail == null || obj.ilstbusInvestorPermitApplicationDocumentsDetail.Count == 0)
                            {
                                string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3532, false);
                                //string errorMsg = "Please add the Document for dependent - {0}";
                                if (errorMsg.Contains("{0}"))
                                    errorMsg = string.Format(errorMsg, (string.Concat(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.given_names, " ", lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.surname)), obj.idoBase.document_type_description);
                                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                            }
                        }
                    }
                }
                else
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3530, false);
                    //string errorMsg = "Please add the Document for dependent - {0}";
                    if (errorMsg.Contains("{0}"))
                        errorMsg = string.Format(errorMsg, (string.Concat(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.given_names, " ", lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.surname)));
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ValidateDependentCharacterDeclaration(busInvestorPermitApplicationPrimaryApplicantDependentsDetail lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
        {
            if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList == null)
                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
            try
            {
                if (lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration == null || lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration.Count == 0)
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3531, false);
                    //"Please add the Character Declaration for dependent - {0}";
                    if (errorMsg.Contains("{0}"))
                        errorMsg = string.Format(errorMsg, (string.Concat(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.given_names, " ", lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.surname)));
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            //        if (lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration != null && lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration.Count > 0)
            //        {
            //            foreach (busInvestorPermitApplicationCharacterDeclaration lbusInvestorPermitApplicationCharacterDeclaration in lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration)
            //            {
            //                bool Validate =
            //lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.ilstbusInvestorPermitApplicationCharacterDeclaration.Select(dec => dec.idoBase.is_mandatory == "Y" && (dec.idoBase.is_checked == "N"
            //|| dec.idoBase.is_checked == "Y")).FirstOrDefault();
            //                if (Validate == true)
            //                {
            //                    // error message
            //                }
            //            }
            //        }
            //        else
            //        {
            //            string errorMsg = "Please Complete the Character Declaration";
            //            ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = string.Concat(lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.given_names, lbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.surname) + "-" + "" + errorMsg });
            //        }
        }

        public void SaveAdditionalInfoandDocument()
        {
            try
            {
                Save();
                blInvestorPermitApplicationInformation lblInvestorPermitApplicationInformation = new blInvestorPermitApplicationInformation(ibusPermitApplication.ibusInvestorPermitApplication);
                lblInvestorPermitApplicationInformation.SaveInvestorPermitApplication();

                if (ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments != null && ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.idoBase != null)
                {
                    SetDocumentTypeValue();
                    SetDocumentForValue();
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.idoBase.is_mandatory = MasterConstants.NoConst;                    
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.idoBase.document_for_source_id = ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id;
                    ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_id = ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id;
                    blInvestorPermitApplicationDocuments lblInvestorPermitApplicationDocuments = new blInvestorPermitApplicationDocuments(ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments);
                    lblInvestorPermitApplicationDocuments.SaveInvestorPermitApplicationDocuments();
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
                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.idoBase.document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.idoBase.document_type_value = PermitApplicationConstants.PermitApplication.document_for_additional_info;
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
                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.idoBase.document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
                ibusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationDocuments.idoBase.document_for_value = PermitApplicationConstants.PermitApplication.document_for_investor_value;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void LoadandRecalculateApplicationFees()
        {
            List<busInvestorPermitApplicationFees> lstbusInvestorPermitApplicationFees = new List<busInvestorPermitApplicationFees>();
            List<busInvestorPermitApplicationFees> llstbusInvestorPermitApplicationFees = new List<busInvestorPermitApplicationFees>();
            try
            {
                if (ibusPermitApplication != null && ibusPermitApplication.idoBase != null && ibusPermitApplication.idoBase.permit_application_id > 0)
                {
                    ibusPermitApplication.ibusInvestorPermitApplication = dlBase.Select<busInvestorPermitApplication>(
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
                        llstbusInvestorPermitApplicationFees = dlBase.Select<busInvestorPermitApplicationFees>(
                        new string[] { "INVESTOR_PERMIT_APPLICATION_ID" }, new string[] { "=" },
                        new object[] { ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id }).ToList();

                        if (llstbusInvestorPermitApplicationFees != null && llstbusInvestorPermitApplicationFees.Count > 0)
                        {
                            foreach (busInvestorPermitApplicationFees lbusWorkPermitApplicationFee in llstbusInvestorPermitApplicationFees)
                            {
                                blInvestorPermitApplicationFees lblInvestorPermitApplicationFees = new blInvestorPermitApplicationFees(lbusWorkPermitApplicationFee);
                                lbusWorkPermitApplicationFee.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                lblInvestorPermitApplicationFees.Open();
                                lblInvestorPermitApplicationFees.HardDelete();
                            }
                        }


                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow lDataRow in ldtset.Tables[0].Rows)
                            {
                                busInvestorPermitApplicationFees lbusInvestorPermitApplicationFees = new busInvestorPermitApplicationFees();

                                lbusInvestorPermitApplicationFees.idoBase.investor_permit_application_id = ibusPermitApplication.ibusInvestorPermitApplication.idoBase.investor_permit_application_id;
                                if (lDataRow["FEE_TYPE"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationFees.idoBase.Fee_Type = lDataRow["FEE_TYPE"].ToString();
                                }
                                if (lDataRow["IS_MANDATORY"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationFees.idoBase.Mandatory = lDataRow["IS_MANDATORY"].ToString();
                                }
                                if (lDataRow["FEES_AMOUNT"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationFees.idoBase.fees_amount = Convert.ToDecimal(lDataRow["FEES_AMOUNT"]);
                                }
                                if (lDataRow["TAX_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationFees.idoBase.tax_percentage = Convert.ToDecimal(lDataRow["TAX_PERCENTAGE"]);
                                }
                                if (lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"] != DBNull.Value)
                                {
                                    lbusInvestorPermitApplicationFees.idoBase.permit_master_fees_detail_id = Convert.ToInt64(lDataRow["PERMIT_MASTER_FEES_DETAIL_ID"].ToString());
                                }
                                string feeType = string.Empty;

                                if (lDataRow["FEES_TYPE_VALUE"] != DBNull.Value)
                                {
                                    feeType = lDataRow["FEES_TYPE_VALUE"].ToString();
                                }

                                CalculateFeeAmount(ldtset, lbusInvestorPermitApplicationFees, feeType);
                                lbusInvestorPermitApplicationFees.userInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                blInvestorPermitApplicationFees lblInvestorPermitApplicationFees = new blInvestorPermitApplicationFees(lbusInvestorPermitApplicationFees);
                                lblInvestorPermitApplicationFees.Save();
                                lstbusInvestorPermitApplicationFees.Add(lbusInvestorPermitApplicationFees);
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


        #endregion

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



