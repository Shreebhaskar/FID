using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;
using DocumentFormat.OpenXml.Spreadsheet;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Galaxy.Workflow.Template;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using System.Data;
using static ApplicationConstants.PermitApplicationConstants;
using UserInfo = Galaxy.Common.UserInfo;

namespace InternalBusinessLogics
{
    public class blExemptionChangeRequest : blBase
    {
        public blExemptionChangeRequest(busExemptionChangeRequest abusExemptionChangeRequest) : base(abusExemptionChangeRequest)
        {
            ibusExemptionChangeRequest = abusExemptionChangeRequest;
        }
        public busExemptionChangeRequest ibusExemptionChangeRequest { get; private set; }
        public string iPreviousStatusValue = string.Empty;

        public override busBase BeforeSave()
        {
            base.BeforeSave();
            if (ibusExemptionChangeRequest.idoBase.iOldColumnValues != null && ibusExemptionChangeRequest.idoBase.iOldColumnValues.Count > 0)
            {
                iPreviousStatusValue = ibusExemptionChangeRequest.idoBase.iOldColumnValues["EXEMPTION_STATUS_VALUE"].ToString();
            }
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return ibusExemptionChangeRequest;
        }
        public void CreateNewExemptionChangeRequest()
        {
            UserInfo userInfo = DBInfo.iDBInfo.iUserInfo;
            if (userInfo == null)
            {
                userInfo = new UserInfo();
                userInfo.userLoginID = JsonToken.Instance.GetUserLoginID();
            }

            ibusExemptionChangeRequest.idoBase.request_date = DateTime.Now;
            ibusExemptionChangeRequest.idoBase.request_by = userInfo.userLoginID;
            ibusExemptionChangeRequest.idoBase.request_status_value = PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_PENDING;
            SetExemptionDetailIntoChangeRequest();
            SetExemptionApplicationNo();
            SetRequestByFullName();
        }

        public void OpenExemptionChangeRequest()
        {
            if (CheckPrimaryKeyIsZero())
                return;
            try
            {
                Open();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public override busBase AfterOpen()
        {
            SetRequestByFullName();
            SetExemptionApplicationNo();
            return base.AfterOpen();
        }

        internal void SetRequestByFullName()
        {
            if (CheckNativeBusIsNull())
                return;

            if (!string.IsNullOrWhiteSpace(ibusExemptionChangeRequest.idoBase.request_by))
            {
                ibusExemptionChangeRequest.idoBase.request_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusExemptionChangeRequest.idoBase.request_by);
            }
        }

        private void SaveInternal()
        {
            if (CheckNativeBusIsNull())
                return;

            try
            {
                if (ibusExemptionChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_APPLIED)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication = LoadPermitApplicationDetail();

                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.Open();
                    lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();

                    if (ibusExemptionChangeRequest.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                    {

                        if (ibusExemptionChangeRequest.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                        {
                            if (string.IsNullOrEmpty(ibusExemptionChangeRequest.idoBase.exemption_number))
                            {

                                if (lbusPermitApplication.idoBase.permit_category_value == "EXPTY")
                                {
                                    ibusExemptionChangeRequest.idoBase.exemption_number = lblPermitApplication.GenerateExemptionRefNO();
                                }
                            }
                        }
                        else if (ibusExemptionChangeRequest.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                        {
                            if (lbusPermitApplication.idoBase.permit_category_value == "EXPTY")
                            {
                                ibusExemptionChangeRequest.idoBase.exemption_number = lblPermitApplication.GenerateExemptionRefNO();
                            }
                        }
                    }
                }
                Save();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private busPermitApplication LoadPermitApplicationDetail()
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();

            try
            {
                lbusPermitApplication.idoBase.permit_application_id = ibusExemptionChangeRequest.idoBase.permit_application_id;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusPermitApplication;


        }


        public override busBase AfterSave()
        {
            SetExemptionApplicationNo();
            return base.AfterSave();
        }
        public void SaveExemptionChangeRequest()
        {
            try
            {
                if (ValidateExemptionChangeRequest())
                {
                    SetChangeRequestNo();
                    SaveInternal();
                    UpdateExemption();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void UpdateApplicationStatus(busExemption abusExemption)
        {
            try
            {
                if (ibusExemptionChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_APPLIED)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = abusExemption.idoBase.permit_application_id;

                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.Open();
                    lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();

                    if (lbusPermitApplication.idoBase.status_value == PermitApplicationConstants.PermitApplication.rejected_status_value
                        && abusExemption.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit
                        )
                    {
                        lbusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.approved_status_value;
                        lbusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.approved_status_value;
                        lbusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.issuance_of_permit_action_value;
                        lbusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.approved_recommendation_value;
                        lbusPermitApplication.idoBase.start_date = abusExemption.idoBase.valid_from_date;
                        lbusPermitApplication.idoBase.end_date = abusExemption.idoBase.valid_to_date;

                        lbusPermitApplication.idoBase.permit_number = abusExemption.idoBase.exemption_number;
                    }
                    lblPermitApplication.SavePermitApplication();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        private void SetChangeRequestNo()
        {
            if (ibusExemptionChangeRequest != null && ibusExemptionChangeRequest.idoBase != null &&
                string.IsNullOrWhiteSpace(ibusExemptionChangeRequest.idoBase.exemption_change_request_no))
            {
                List<cdoExemptionChangeRequest> lstcdoExemptionChangeRequest = GetExemptionChangeRequestByExemptionId(ibusExemptionChangeRequest.idoBase.exemption_id);
                if (lstcdoExemptionChangeRequest != null && lstcdoExemptionChangeRequest.Count > 0)
                {
                    int count = lstcdoExemptionChangeRequest.Count + 1;
                    if (count.ToString().Length == 1)
                    {
                        ibusExemptionChangeRequest.idoBase.exemption_change_request_no = "0" + count.ToString();
                        return;
                    }
                    ibusExemptionChangeRequest.idoBase.exemption_change_request_no = count.ToString();
                }
                else
                {
                    ibusExemptionChangeRequest.idoBase.exemption_change_request_no = "01";
                }
            }
        }

        private bool ValidateExemptionChangeRequest()
        {
            if (ibusExemptionChangeRequest.errorMsgList == null)
                ibusExemptionChangeRequest.errorMsgList = new List<uMessage>();

            if (ValidateExemptionChangeRequestMandatoryFields() && !CheckChangeRequestAlreadyExists())
            {
                if (CheckDataModificationIsDoneOrNot())
                {
                    ValidateLoggedUserIsValid();
                }
                ValidateAppealForExemptionModification();
                ValidateApplicantExemptionISRejected();
            }

            if (ibusExemptionChangeRequest.errorMsgList != null && ibusExemptionChangeRequest.errorMsgList.Count == 0)
                return true;

            return false;
        }


        private List<busExemption> GetExemptionListBasedonExemptionApplicationID(long ExemptionApplicationID)
        {
            List<busExemption> lstexemption = new List<busExemption>();
            try
            {

                lstexemption = dlBase.Select<busExemption>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { ExemptionApplicationID }).ToList();

                if (lstexemption != null)
                    return lstexemption;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstexemption;
        }


        private void ValidateApplicantExemptionISRejected()
        {
            try
            {
                if (ibusExemptionChangeRequest.idoBase.permit_application_id > 0)
                {
                    cdoExemption lcdoExemption = blExemption.GetCdoExemptionById(ibusExemptionChangeRequest.idoBase.exemption_id);
                    if (lcdoExemption != null)
                    {
                        if (lcdoExemption.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                        {
                            List<busExemption> lstexemption = GetExemptionListBasedonExemptionApplicationID(ibusExemptionChangeRequest.idoBase.permit_application_id);

                            if (lstexemption != null && lstexemption.Count > 0)
                            {
                                busExemption lbusexemption = lstexemption.Where(x => x.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value && (x.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit || x.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit)).FirstOrDefault();

                                if (lbusexemption != null)
                                {
                                    entStringData lentStringData = new srvAdminServiceUtility().Getmessagebasedonmessagenumber(3551, false);
                                    string message = lentStringData.Data;
                                    ibusExemptionChangeRequest.AddErrorMsg(message, lbusexemption.idoBase.ibms_exemption_ref_no);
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
        }

        private void ValidateLoggedUserIsValid()
        {
            if (!CheckLoggedUserIsValid())
            {
                ibusExemptionChangeRequest.AddErrorMsg("The logged-in user is not authorized to create or update a exemption change request.");
            }
        }

        private bool CheckLoggedUserIsValid()
        {
            try
            {
                string userLoginId = DBInfo.iDBInfo.iUserInfo.userLoginID;
                string currentStatus = ibusExemptionChangeRequest.idoBase.exemption_status_value;
                string previousStatus = GetExemptionStatusForValidation();
                string metaDataName = string.Empty;

                if (currentStatus == previousStatus)
                {
                    metaDataName = PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_OFFICER_META 
                        + "," + PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_MANAGER_META 
                        + "," + PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_MINISTER_META
                        + "," + PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_PS_META
                        + "," + PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_DIRECTOR_META; 
                }
                else if (previousStatus == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit &&
                    (currentStatus == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit ||
                    currentStatus == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit))
                {
                    metaDataName = PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_OFFICER_META 
                        + "," + PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_MANAGER_META
                          + "," + PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_MINISTER_META
                        + "," + PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_PS_META
                        + "," + PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_DIRECTOR_META;
                }
                else if (currentStatus == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit &&
                   (previousStatus == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit ||
                   previousStatus == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit))
                {
                    metaDataName = PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_MANAGER_META
                          + "," + PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_MINISTER_META
                        + "," + PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_PS_META
                        + "," + PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_DIRECTOR_META;
                }

                entUserList lentUserList = AdminWrapper.GetUsersBasedOnConfiguredMetaData(
                    PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_OFFICER_CONST, metaDataName, "");

                if (lentUserList is not null && lentUserList.IlstUser.Count > 0)
                {
                    entUser lentUser = lentUserList.IlstUser.Where(X => X.UserLoginId == userLoginId).FirstOrDefault();
                    if (lentUser != null && lentUser.UserSerialId > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                throw;
            }
            return false;
        }

        private string GetExemptionStatusForValidation()
        {
            if (CheckNativeBusIsNull())
                return string.Empty;

            try
            {
                cdoExemption lcdoExemption = JsonUtility.DeserializeObject<cdoExemption>(ibusExemptionChangeRequest.idoBase.previous_exemption);
                if (lcdoExemption != null)
                    return lcdoExemption.exemption_status_value;
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }

            cdoExemption llcdoExemption = blExemption.GetCdoExemptionById(ibusExemptionChangeRequest.idoBase.exemption_id);
            if (llcdoExemption != null)
                return llcdoExemption.exemption_status_value;

            return string.Empty;
        }

        private bool CheckDataModificationIsDoneOrNot()
        {
            cdoExemption lcdoExemption = blExemption.GetCdoExemptionById(ibusExemptionChangeRequest.idoBase.exemption_id);
            if (lcdoExemption != null && lcdoExemption.exemption_id > 0)
            {
                if (!CheckExemptionIsChanged(lcdoExemption))
                {
                    ibusExemptionChangeRequest.AddErrorMsg("Please update any exemption details to initiate a change request.");
                    return false;
                }
                //newly added....s
                if (ibusExemptionChangeRequest.idoBase.valid_to_date > ibusExemptionChangeRequest.idoBase.passport_expiry_date)
                {
                    ibusExemptionChangeRequest.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = string.Format(AdminWrapper.GetMessageBasedOnMessageNo(6002), ibusExemptionChangeRequest.idoBase.passport_expiry_date.Value.ToString("dd/MMM/yyyy")) });
                    return false;
                }
            }
            return true;
        }

        private bool CheckExemptionIsChanged(cdoExemption lcdoExemption)
        {
            if (lcdoExemption == null)
                return false;

            if (string.Equals(ibusExemptionChangeRequest.idoBase.first_name, lcdoExemption.first_name) &&
                string.Equals(ibusExemptionChangeRequest.idoBase.last_name, lcdoExemption.last_name) &&
                string.Equals(ibusExemptionChangeRequest.idoBase.date_of_birth, lcdoExemption.date_of_birth) &&
                string.Equals(ibusExemptionChangeRequest.idoBase.passport_no, lcdoExemption.passport_no) &&
                string.Equals(ibusExemptionChangeRequest.idoBase.nationality_value, lcdoExemption.nationality_value) &&
                string.Equals(ibusExemptionChangeRequest.idoBase.valid_from_date, lcdoExemption.valid_from_date) &&
                string.Equals(ibusExemptionChangeRequest.idoBase.valid_to_date, lcdoExemption.valid_to_date) &&
                string.Equals(ibusExemptionChangeRequest.idoBase.exemption_status_value, lcdoExemption.exemption_status_value) &&
                string.Equals(ibusExemptionChangeRequest.idoBase.employed_as, lcdoExemption.employed_as) &&
                string.Equals(ibusExemptionChangeRequest.idoBase.organization, lcdoExemption.organization)&&
                string.Equals(ibusExemptionChangeRequest.idoBase.is_remark_to_be_in_letter, lcdoExemption.is_remark_to_be_in_letter)&&
                string.Equals(ibusExemptionChangeRequest.idoBase.letter_remarks, lcdoExemption.letter_remarks) &&
                //Added...s
                string.Equals(ibusExemptionChangeRequest.idoBase.gender_value, lcdoExemption.gender_value) &&
                string.Equals(ibusExemptionChangeRequest.idoBase.passport_expiry_date, lcdoExemption.passport_expiry_date))
            {
                return false;
            }
            return true;
        }

        private bool CheckChangeRequestAlreadyExists()
        {
            cdoExemptionChangeRequest lcdoExemptionChangeRequest = dlBase.Select<cdoExemptionChangeRequest>(new string[] { "EXEMPTION_CHANGE_REQUEST_ID", "EXEMPTION_ID", "REQUEST_STATUS_VALUE" },
                new string[] { "!=", "=", "=" }, new object[] {ibusExemptionChangeRequest.idoBase.exemption_change_request_id,
                ibusExemptionChangeRequest.idoBase.exemption_id,PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_PENDING}).OrderByDescending(x => x.exemption_change_request_id).FirstOrDefault();

            if (lcdoExemptionChangeRequest != null)
            {
                ibusExemptionChangeRequest.AddErrorMsg("Change Request already exists for current Exemption.");
                return true;
            }
            return false;
        }

        private bool ValidateExemptionChangeRequestMandatoryFields()
        {
            if (ibusExemptionChangeRequest.errorMsgList == null)
                ibusExemptionChangeRequest.errorMsgList = new List<uMessage>();
            string mandatory = "{0} is mandatory.";

            if (string.IsNullOrWhiteSpace(ibusExemptionChangeRequest.idoBase.comments))
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Comments");
            if (string.IsNullOrWhiteSpace(ibusExemptionChangeRequest.idoBase.request_status_value))
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Request status");
            if (ibusExemptionChangeRequest.idoBase.exemption_id <= 0)
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Exemption Id");
            if (string.IsNullOrWhiteSpace(ibusExemptionChangeRequest.idoBase.first_name))
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "First Name");
            if (string.IsNullOrWhiteSpace(ibusExemptionChangeRequest.idoBase.last_name))
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Last Name");
            if (ibusExemptionChangeRequest.idoBase.date_of_birth == null)
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Date of birth");
            if (string.IsNullOrWhiteSpace(ibusExemptionChangeRequest.idoBase.passport_no))
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Passport No");
            if (string.IsNullOrWhiteSpace(ibusExemptionChangeRequest.idoBase.nationality_value))
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Nationality");
            if (ibusExemptionChangeRequest.idoBase.valid_from_date == null)
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Valid From Date");
            if (ibusExemptionChangeRequest.idoBase.valid_to_date == null)
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Valid To Date");
            if (string.IsNullOrWhiteSpace(ibusExemptionChangeRequest.idoBase.exemption_status_value))
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Exemption Status Value");
            //Added....S
            if (string.IsNullOrWhiteSpace(ibusExemptionChangeRequest.idoBase.gender_value))
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Gender Value");
            if(string.IsNullOrEmpty(ibusExemptionChangeRequest.idoBase.passport_expiry_date.ToString()))
                ibusExemptionChangeRequest.AddErrorMsg(mandatory, "Passport Expiry Date");

            if (ibusExemptionChangeRequest.errorMsgList != null && ibusExemptionChangeRequest.errorMsgList.Count == 0)
                return true;

            return false;
        }

        private bool CheckNativeBusIsNull()
        {
            if (ibusExemptionChangeRequest == null || ibusExemptionChangeRequest.idoBase == null)
                return true;

            return false;
        }
        private bool CheckPrimaryKeyIsZero()
        {
            if (CheckNativeBusIsNull() || ibusExemptionChangeRequest.idoBase.exemption_change_request_id <= 0)
                return true;

            return false;
        }

        internal List<cdoExemptionChangeRequest> GetExemptionChangeRequestByExemptionId(long exemption_id)
        {
            return dlBase.Select<cdoExemptionChangeRequest>(new string[] { "exemption_id" }, new string[] { "=" },
                new object[] { exemption_id }).ToList();
        }
        private void SetExemptionDetailIntoChangeRequest()
        {
            cdoExemption lcdoExemption = blExemption.GetCdoExemptionById(ibusExemptionChangeRequest.idoBase.exemption_id);
            if (lcdoExemption != null)
            {
                ibusExemptionChangeRequest.idoBase.exemption_id = lcdoExemption.exemption_id;
                ibusExemptionChangeRequest.idoBase.permit_application_id = lcdoExemption.permit_application_id;
                ibusExemptionChangeRequest.idoBase.passport_no = lcdoExemption.passport_no;
                ibusExemptionChangeRequest.idoBase.nationality_value = lcdoExemption.nationality_value;
                ibusExemptionChangeRequest.idoBase.issued_date = lcdoExemption.issued_date;
                ibusExemptionChangeRequest.idoBase.valid_from_date = lcdoExemption.valid_from_date;
                ibusExemptionChangeRequest.idoBase.valid_to_date = lcdoExemption.valid_to_date;
                ibusExemptionChangeRequest.idoBase.exemption_category_value = lcdoExemption.exemption_category_value;
                ibusExemptionChangeRequest.idoBase.exemption_type_value = lcdoExemption.exemption_type_value;
                ibusExemptionChangeRequest.idoBase.exemption_status_value = lcdoExemption.exemption_status_value;
                ibusExemptionChangeRequest.idoBase.ibms_exemption_ref_no = lcdoExemption.ibms_exemption_ref_no;
                ibusExemptionChangeRequest.idoBase.passport_expiry_date = lcdoExemption.passport_expiry_date;
                ibusExemptionChangeRequest.idoBase.first_name = lcdoExemption.first_name;
                ibusExemptionChangeRequest.idoBase.last_name = lcdoExemption.last_name;
                ibusExemptionChangeRequest.idoBase.date_of_birth = lcdoExemption.date_of_birth;
                ibusExemptionChangeRequest.idoBase.gender_value = lcdoExemption.gender_value;
                ibusExemptionChangeRequest.idoBase.application_type_value = lcdoExemption.application_type_value;
                ibusExemptionChangeRequest.idoBase.exemption_category = lcdoExemption.exemption_category;
                ibusExemptionChangeRequest.idoBase.applicant_type_value = lcdoExemption.applicant_type_value;
                ibusExemptionChangeRequest.idoBase.exemption_number = lcdoExemption.exemption_number;
                ibusExemptionChangeRequest.idoBase.source_primary_id = lcdoExemption.source_primary_id;
                ibusExemptionChangeRequest.idoBase.exemption_id = lcdoExemption.exemption_id;
                ibusExemptionChangeRequest.idoBase.organization = lcdoExemption.organization;
                ibusExemptionChangeRequest.idoBase.employed_as = lcdoExemption.employed_as;
                ibusExemptionChangeRequest.idoBase.natioanlity_description = lcdoExemption.natioanlity_description;
                ibusExemptionChangeRequest.idoBase.exemption_status_description = lcdoExemption.exemption_status_description;
                ibusExemptionChangeRequest.idoBase.exemption_category_description = lcdoExemption.exemption_category_description;
                ibusExemptionChangeRequest.idoBase.exemption_type_description = lcdoExemption.exemption_type_description;
                ibusExemptionChangeRequest.idoBase.is_status_updated = lcdoExemption.is_status_updated;
                ibusExemptionChangeRequest.idoBase.no_of_days_valid = lcdoExemption.no_of_days_valid;
                ibusExemptionChangeRequest.idoBase.is_remark_to_be_in_letter = lcdoExemption.is_remark_to_be_in_letter;
                ibusExemptionChangeRequest.idoBase.letter_remarks = lcdoExemption.letter_remarks;

                ibusExemptionChangeRequest.idoBase.previous_exemption = JsonUtility.SerializeObject(lcdoExemption);
            }
        }

        private void UpdateExemption()
        {
            if (CheckPrimaryKeyIsZero())
                return;

            if (ibusExemptionChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_APPLIED)
            {
                cdoExemption lcdoExemption = blExemption.GetCdoExemptionById(ibusExemptionChangeRequest.idoBase.exemption_id);
                if (lcdoExemption != null)
                {
                    string previous_status_value=string.Empty;
                    previous_status_value = lcdoExemption.exemption_status_value;
                    busExemption lbusExemption = new busExemption();
                    lbusExemption.idoBase = lcdoExemption;
                    lbusExemption.idoBase.first_name = ibusExemptionChangeRequest.idoBase.first_name;
                    lbusExemption.idoBase.last_name = ibusExemptionChangeRequest.idoBase.last_name;
                    lbusExemption.idoBase.date_of_birth = ibusExemptionChangeRequest.idoBase.date_of_birth;
                    lbusExemption.idoBase.passport_no = ibusExemptionChangeRequest.idoBase.passport_no;
                    lbusExemption.idoBase.nationality_value = ibusExemptionChangeRequest.idoBase.nationality_value;
                    lbusExemption.idoBase.valid_from_date = ibusExemptionChangeRequest.idoBase.valid_from_date;
                    lbusExemption.idoBase.valid_to_date = ibusExemptionChangeRequest.idoBase.valid_to_date;
                    lbusExemption.idoBase.exemption_status_value = ibusExemptionChangeRequest.idoBase.exemption_status_value;
                    lbusExemption.idoBase.no_of_days_valid = ibusExemptionChangeRequest.idoBase.no_of_days_valid;
                    lbusExemption.idoBase.is_status_updated = PermitApplicationConstants.Exemption.Exemption_Change_Request.Y;
                    lbusExemption.idoBase.employed_as = ibusExemptionChangeRequest.idoBase.employed_as;
                    lbusExemption.idoBase.organization = ibusExemptionChangeRequest.idoBase.organization;
                    lbusExemption.idoBase.exemption_number = ibusExemptionChangeRequest.idoBase.exemption_number;
                    lbusExemption.idoBase.is_remark_to_be_in_letter = ibusExemptionChangeRequest.idoBase.is_remark_to_be_in_letter;
                    lbusExemption.idoBase.letter_remarks = ibusExemptionChangeRequest.idoBase.letter_remarks;
                    lbusExemption.idoBase.issued_date =DateTime.Now;
                    //Added....s
                    lbusExemption.idoBase.gender_value = ibusExemptionChangeRequest.idoBase.gender_value;
                    lbusExemption.idoBase.passport_expiry_date = ibusExemptionChangeRequest.idoBase.passport_expiry_date;

                    new blExemption(lbusExemption).SaveExemption();

                    

                    UpdateDependentExemptionStatus(lbusExemption);

                    UpdateApplicationStatus(lbusExemption);

                    SendMailNotification(lbusExemption, previous_status_value);
                }
            }
        }
        
        private void UpdateDependentExemptionStatus(busExemption abusExemption)
        {
            try
            {
                if (abusExemption != null)
                {
                    List<busExemption> lstdependentpermit = GetDependentExemptionList(abusExemption.idoBase.permit_application_id);

                    if (abusExemption.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value && (abusExemption.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit || abusExemption.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit))
                    {
                        busPermitApplication lbusPermitApplication = new busPermitApplication();
                        lbusPermitApplication = LoadPermitApplicationDetail();
                        blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);

                        if (lstdependentpermit != null && lstdependentpermit.Count > 0)
                        {
                            foreach (var dependentpermit in lstdependentpermit)
                            {
                                dependentpermit.idoBase.is_status_updated = PermitApplicationConstants.Permit.Permit_Change_Request.Y;

                                dependentpermit.idoBase.exemption_status_value = ibusExemptionChangeRequest.idoBase.exemption_status_value;

                                new blExemption(dependentpermit).SaveExemption();
                            }
                        }
                    }

                    else if (abusExemption.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value && lstdependentpermit.Count > 0)
                    {
                        DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllPermitApplicantDependentDetails", new string[] { "@PERMIT_APPLICATION_ID" }, new object[] { abusExemption.idoBase.permit_application_id });
                        foreach (var dependentpermit in lstdependentpermit)
                        {
                            var table = ldtset.Tables[0];
                            string passportColumn = table.Columns.Contains("PASSPORT_NO") ? "PASSPORT_NO" : "PASSPORT_NUMBER";
                            var matchingRow = table.AsEnumerable().FirstOrDefault(r =>
                                r[passportColumn] != DBNull.Value &&
                                r[passportColumn].ToString() == dependentpermit.idoBase.passport_no);

                            if (matchingRow == null)
                                continue;
                            string dependentRelationshipValue = matchingRow["RELATIONSHIP_VALUE"]?.ToString();

                            DateTime dob = dependentpermit.idoBase.date_of_birth.Value;
                            DateTime passportExpiryDate = dependentpermit.idoBase.passport_expiry_date.Value;
                            DateTime permitValidityTo = ibusExemptionChangeRequest.idoBase.valid_to_date.Value;
                            DateTime permitValidityFrom = ibusExemptionChangeRequest.idoBase.valid_from_date.Value;
                            DateTime updatedValidityTo;

                            if (dependentRelationshipValue == "SPOSE")
                            {
                                updatedValidityTo = permitValidityTo < passportExpiryDate ? permitValidityTo : passportExpiryDate;
                            }
                            else
                            {
                                DateTime eighteenthBirthday = dob.AddYears(18);

                                updatedValidityTo = permitValidityTo;

                                if (passportExpiryDate < updatedValidityTo)
                                {
                                    updatedValidityTo = passportExpiryDate;
                                }

                                if (eighteenthBirthday < updatedValidityTo)
                                {
                                    updatedValidityTo = eighteenthBirthday;
                                }
                            }
                            dependentpermit.idoBase.is_status_updated = PermitApplicationConstants.Permit.Permit_Change_Request.Y;
                            dependentpermit.idoBase.valid_from_date = permitValidityFrom;
                            dependentpermit.idoBase.valid_to_date = updatedValidityTo;
                            new blExemption(dependentpermit).SaveExemption();
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SetExemptionApplicationNo()
        {
            if (ibusExemptionChangeRequest.idoBase.permit_application_id <= 0)
                return;

            cdoPermitApplication lcdoPermitApplication = blPermitApplication.GetPermitApplicationById(ibusExemptionChangeRequest.idoBase.permit_application_id);
            if (lcdoPermitApplication != null)
            {
                ibusExemptionChangeRequest.idoBase.permit_application_no = lcdoPermitApplication.permit_application_no;
                ibusExemptionChangeRequest.idoBase.permit_application_status = lcdoPermitApplication.status_description;
            }
        }
        private void ValidateAppealForExemptionModification()
        {
            if (CheckAppealExistsForExemptionApplication())
            {
                ibusExemptionChangeRequest.AddErrorMsg("While the appeal is in progress, we can't modify the rejected exemption.");
            }
        }
        private bool CheckAppealExistsForExemptionApplication()
        {
            cdoPermitApplication lcdoPermitApplication = blPermitApplication.GetPermitApplicationByColumnNameAndValue("original_application_id",
                ibusExemptionChangeRequest.idoBase.permit_application_id);
            if (lcdoPermitApplication != null && lcdoPermitApplication.status_value != PermitApplicationConstants.PermitApplication.application_Cancelled_status_value)
            {
                return true;
            }
            return false;
        }

        private void SendMailNotification(busExemption lbusExemption ,string status_value)
        {
            try
            {
                ibusExemptionChangeRequest.userInfo=DBInfo.iDBInfo.iUserInfo;
                if (ibusExemptionChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Exemption.Exemption_Change_Request.EXEMPTION_CHANGE_REQUEST_APPLIED)
                {
                    SendMailNotificationToIndividual(ibusExemptionChangeRequest.userInfo, lbusExemption,  status_value);
                }
            }
            catch (Exception)
            {

                throw;
            }
            
        }


        private void SendMailNotificationToIndividual(UserInfo iUserInfo,busExemption abusExemption, string status_value)
        {
            string IBMS_Permit_no = string.Empty;
            byte[] lbytes = [];
            try
            {
                if (abusExemption != null && abusExemption.idoBase != null)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = abusExemption.idoBase.permit_application_id;

                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.Open();


                    if (abusExemption.idoBase.exemption_category_value == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
                    {
                        blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                        lblVisitorsVisaApplication.OpenVisitorVisaApplication();

                    }
                    else if (abusExemption.idoBase.exemption_category_value == PermitApplicationConstants.PermitApplication.Study_permit_category)
                    {
                        blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                        lblStudyPermitApplication.OpenStudyPermitApplication();
                    }
                    else if (abusExemption.idoBase.exemption_category_value == PermitApplicationConstants.PermitApplication.resident_permit_category)
                    {
                        blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
                        lblResidentPermitApplication.OpenResidentPermitApplication();
                    }
                    else if (abusExemption.idoBase.exemption_category_value == PermitApplicationConstants.PermitApplication.Investor_permit_category)
                    {
                        lblPermitApplication.LoadInvesterPermitApplicationPrimaryApplicantDetails();
                    }
                    else if (abusExemption.idoBase.exemption_category_value == PermitApplicationConstants.PermitApplication.work_permit_category)
                    {
                        lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();
                    }
                    else if (abusExemption.idoBase.exemption_category_value == PermitApplicationConstants.PermitApplication.exemption_category)
                    {
                        blExemptionApplication lblExemptionApplication = new blExemptionApplication(lbusPermitApplication);
                        lblExemptionApplication.OpenExemptionApplication();
                    }
                    if (status_value != abusExemption.idoBase.exemption_status_value)
                    {

                        if (abusExemption.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                        {
                            if (abusExemption.idoBase.exemption_category_value == PermitApplicationConstants.PermitApplication.exemption_category)
                            {
                                lbytes = lblPermitApplication.PrintPermitLetterForExemption(true, lbusPermitApplication.idoBase.permit_application_id);
                            }
                            string file_path = string.Empty;
                            if (lbytes != null)
                            {
                                file_path = lblPermitApplication.SavePDFandReturnSavedFilePath(lbytes, "ExemptionLetter", lbusPermitApplication.idoBase.permit_application_no);
                            }
                            SendApprovedMail(iUserInfo, lbusPermitApplication, file_path, abusExemption.idoBase.ibms_exemption_ref_no);

                        }
                        else if (abusExemption.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit)
                        {
                            if (abusExemption.idoBase.exemption_category_value == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
                            {
                                lbytes = lblPermitApplication.PrintRejectionExemption(true, lbusPermitApplication.idoBase.permit_application_id);
                            }

                            string file_path = string.Empty;
                            if (lbytes != null)
                            {
                                file_path = lblPermitApplication.SavePDFandReturnSavedFilePath(lbytes, "RejectionLetter", lbusPermitApplication.idoBase.permit_application_no);
                            }
                            SendRejectedMail(iUserInfo, lbusPermitApplication, file_path, abusExemption.idoBase.ibms_exemption_ref_no);

                        }
                        else if (abusExemption.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit)
                        {
                            SendCancelledMail(iUserInfo, lbusPermitApplication, abusExemption.idoBase.ibms_exemption_ref_no);

                        }
                    }
                    else
                    {
                        if (abusExemption.idoBase.exemption_category_value == PermitApplicationConstants.PermitApplication.exemption_category)
                        {
                            lbytes = lblPermitApplication.PrintPermitLetterForExemption(true, lbusPermitApplication.idoBase.permit_application_id);
                        }                                       
                        string file_path = string.Empty;
                        if (lbytes != null)
                        {
                            file_path = lblPermitApplication.SavePDFandReturnSavedFilePath(lbytes, "ExemptionLetter", lbusPermitApplication.idoBase.permit_application_no);
                        }

                        SendExemptionChangeddMail(iUserInfo, lbusPermitApplication, file_path, abusExemption.idoBase.ibms_exemption_ref_no);

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        private void SendExemptionChangeddMail(UserInfo iUserInfo, busPermitApplication abusPermitApplication, string file_path, string IBMS_Permit_no)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                List<string> paramerters = GetParametersForApprovedMail(abusPermitApplication, IBMS_Permit_no);
                List<string> atteachment_paths = null;
                if (!string.IsNullOrWhiteSpace(file_path))
                {
                    atteachment_paths = new List<string>();
                    atteachment_paths.Add(file_path);
                }
                string to_email_id = string.Empty;
                string cc_email_id = string.Empty;

                if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        cdoEmployerContacts lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(new string[] { "EMPLOYER_CONTACT_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lcdoEmployerContacts != null)
                        {
                            cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID" }, new string[] { "=" }, new object[] { lcdoEmployerContacts.employer_id }).FirstOrDefault();
                            if (lcdoEmployer != null && lcdoEmployerContacts != null)
                            {
                                to_email_id = lcdoEmployerContacts.contact_mail_id;
                                //cc_email_id = lcdoEmployer.email_id;
                                paramerters.Add(lcdoEmployerContacts.contact_first_name + " " + lcdoEmployerContacts.contact_sur_name);
                            }
                        }
                    }
                }
                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        cdoAgentContact lcdoAgentContact = dlBase.Select<cdoAgentContact>(new string[] { "AGENT_CONTACT_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lcdoAgentContact != null)
                        {
                            cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_ID" }, new string[] { "=" }, new object[] { lcdoAgentContact.agent_id }).FirstOrDefault();
                            if (lcdoAgent != null && lcdoAgentContact != null)
                            {
                                to_email_id = lcdoAgentContact.contact_mail_id;
                                // cc_email_id = lcdoAgent.email_id;
                                paramerters.Add(lcdoAgentContact.contact_first_name + " " + lcdoAgentContact.contact_sur_name);
                            }
                        }
                    }
                }
                if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusIndividualUser = new busIndividualUser()
                        {
                            idoBase = new cdoIndividualUser()
                            {
                                individual_user_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blIndividualUser(lbusIndividualUser).Refresh();

                        to_email_id = lbusIndividualUser.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusIndividualUser.idoBase.middle_name))
                            paramerters.Add(lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.middle_name + " " + lbusIndividualUser.idoBase.last_name);
                        else
                            paramerters.Add(lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.last_name);
                    }
                }

                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusEmbassyContacts = new busEmbassyContacts()
                        {
                            idoBase = new cdoEmbassyContacts()
                            {
                                embassy_contact_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blEmbassyContacts(lbusEmbassyContacts).Refresh();

                        to_email_id = lbusEmbassyContacts.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusEmbassyContacts.idoBase.contact_first_name))
                            paramerters.Add(lbusEmbassyContacts.idoBase.contact_first_name + " " + lbusEmbassyContacts.idoBase.contact_sur_name);
                    }
                }
                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusInstitutionContacts = new busInstitutionContacts()
                        {
                            idoBase = new cdoInstitutionContacts()
                            {
                                institution_contact_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blInstitutionContacts(lbusInstitutionContacts).Refresh();

                        to_email_id = lbusInstitutionContacts.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusInstitutionContacts.idoBase.contact_first_name))
                            paramerters.Add(lbusInstitutionContacts.idoBase.contact_first_name + " " + lbusInstitutionContacts.idoBase.contact_sur_name);
                    }
                }

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.RevisedExemptionMail, iUserInfo, atteachment_paths, cc_email_id);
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

        private void SendCancelledMail(UserInfo iUserInfo, busPermitApplication abusPermitApplication, string IBMS_REF_NO)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                List<string> paramerters = GetParametersForApprovedMail(abusPermitApplication, IBMS_REF_NO);
                List<string> atteachment_paths = null;

                string to_email_id = string.Empty;
                string cc_email_id = string.Empty;

                if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        cdoEmployerContacts lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(new string[] { "EMPLOYER_CONTACT_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lcdoEmployerContacts != null)
                        {
                            cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID" }, new string[] { "=" }, new object[] { lcdoEmployerContacts.employer_id }).FirstOrDefault();
                            if (lcdoEmployer != null && lcdoEmployerContacts != null)
                            {
                                to_email_id = lcdoEmployerContacts.contact_mail_id;
                                cc_email_id = lcdoEmployer.email_id;
                                paramerters.Add(lcdoEmployerContacts.contact_first_name + " " + lcdoEmployerContacts.contact_sur_name);
                            }
                        }
                    }
                }
                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        cdoAgentContact lcdoAgentContact = dlBase.Select<cdoAgentContact>(new string[] { "AGENT_CONTACT_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lcdoAgentContact != null)
                        {
                            cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_ID" }, new string[] { "=" }, new object[] { lcdoAgentContact.agent_id }).FirstOrDefault();
                            if (lcdoAgent != null && lcdoAgentContact != null)
                            {
                                to_email_id = lcdoAgentContact.contact_mail_id;
                                cc_email_id = lcdoAgent.email_id;
                                paramerters.Add(lcdoAgentContact.contact_first_name + " " + lcdoAgentContact.contact_sur_name);
                            }
                        }
                    }
                }
                if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusIndividualUser = new busIndividualUser()
                        {
                            idoBase = new cdoIndividualUser()
                            {
                                individual_user_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blIndividualUser(lbusIndividualUser).Refresh();

                        to_email_id = lbusIndividualUser.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusIndividualUser.idoBase.middle_name))
                            paramerters.Add(lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.middle_name + " " + lbusIndividualUser.idoBase.last_name);
                        else
                            paramerters.Add(lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.last_name);
                    }
                }

                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusEmbassyContacts = new busEmbassyContacts()
                        {
                            idoBase = new cdoEmbassyContacts()
                            {
                                embassy_contact_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blEmbassyContacts(lbusEmbassyContacts).Refresh();

                        to_email_id = lbusEmbassyContacts.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusEmbassyContacts.idoBase.contact_first_name))
                            paramerters.Add(lbusEmbassyContacts.idoBase.contact_first_name + " " + lbusEmbassyContacts.idoBase.contact_sur_name);
                    }
                }
                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusInstitutionContacts = new busInstitutionContacts()
                        {
                            idoBase = new cdoInstitutionContacts()
                            {
                                institution_contact_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blInstitutionContacts(lbusInstitutionContacts).Refresh();

                        to_email_id = lbusInstitutionContacts.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusInstitutionContacts.idoBase.contact_first_name))
                            paramerters.Add(lbusInstitutionContacts.idoBase.contact_first_name + " " + lbusInstitutionContacts.idoBase.contact_sur_name);
                    }
                }
                string cc_mail_id1 = string.Empty;
                cc_mail_id1 = abusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.idoBase.email_id;
                 
                AddDelimiter(ref cc_email_id, cc_mail_id1);

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.ChangeofDecisionCancelledForExemption, iUserInfo, atteachment_paths, cc_email_id);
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

        private void SendRejectedMail(UserInfo iUserInfo, busPermitApplication abusPermitApplication, string file_path, string IBMS_REF_NO)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                List<string> paramerters = GetParametersForApprovedMail(abusPermitApplication, IBMS_REF_NO);
                List<string> atteachment_paths = null;
                if (!string.IsNullOrWhiteSpace(file_path))
                {
                    atteachment_paths = new List<string>();
                    atteachment_paths.Add(file_path);
                }
                string to_email_id = string.Empty;
                string cc_email_id = string.Empty;

                if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        cdoEmployerContacts lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(new string[] { "EMPLOYER_CONTACT_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lcdoEmployerContacts != null)
                        {
                            cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID" }, new string[] { "=" }, new object[] { lcdoEmployerContacts.employer_id }).FirstOrDefault();
                            if (lcdoEmployer != null && lcdoEmployerContacts != null)
                            {
                                to_email_id = lcdoEmployerContacts.contact_mail_id;
                                cc_email_id = lcdoEmployer.email_id;
                                paramerters.Add(lcdoEmployerContacts.contact_first_name + " " + lcdoEmployerContacts.contact_sur_name);
                            }
                        }
                    }
                }
                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        cdoAgentContact lcdoAgentContact = dlBase.Select<cdoAgentContact>(new string[] { "AGENT_CONTACT_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lcdoAgentContact != null)
                        {
                            cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_ID" }, new string[] { "=" }, new object[] { lcdoAgentContact.agent_id }).FirstOrDefault();
                            if (lcdoAgent != null && lcdoAgentContact != null)
                            {
                                to_email_id = lcdoAgentContact.contact_mail_id;
                                cc_email_id = lcdoAgent.email_id;
                                paramerters.Add(lcdoAgentContact.contact_first_name + " " + lcdoAgentContact.contact_sur_name);
                            }
                        }
                    }
                }
                if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusIndividualUser = new busIndividualUser()
                        {
                            idoBase = new cdoIndividualUser()
                            {
                                individual_user_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blIndividualUser(lbusIndividualUser).Refresh();

                        to_email_id = lbusIndividualUser.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusIndividualUser.idoBase.middle_name))
                            paramerters.Add(lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.middle_name + " " + lbusIndividualUser.idoBase.last_name);
                        else
                            paramerters.Add(lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.last_name);
                    }
                }

                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusEmbassyContacts = new busEmbassyContacts()
                        {
                            idoBase = new cdoEmbassyContacts()
                            {
                                embassy_contact_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blEmbassyContacts(lbusEmbassyContacts).Refresh();

                        to_email_id = lbusEmbassyContacts.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusEmbassyContacts.idoBase.contact_first_name))
                            paramerters.Add(lbusEmbassyContacts.idoBase.contact_first_name + " " + lbusEmbassyContacts.idoBase.contact_sur_name);
                    }
                }
                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusInstitutionContacts = new busInstitutionContacts()
                        {
                            idoBase = new cdoInstitutionContacts()
                            {
                                institution_contact_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blInstitutionContacts(lbusInstitutionContacts).Refresh();

                        to_email_id = lbusInstitutionContacts.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusInstitutionContacts.idoBase.contact_first_name))
                            paramerters.Add(lbusInstitutionContacts.idoBase.contact_first_name + " " + lbusInstitutionContacts.idoBase.contact_sur_name);
                    }
                }

                if (abusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.exemption_category)
                {
                    string cc_email_id1 = string.Empty;

                    cc_email_id1 = abusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.ibusExemptionApplicationAuthorizedPersonDetail.idoBase.email_id;
                  

                    AddDelimiter(ref cc_email_id, cc_email_id1);
                    
                }


                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.ChangeofDecisionRejectionForExemption, iUserInfo, atteachment_paths, cc_email_id);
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

        private void SendApprovedMail(UserInfo iUserInfo, busPermitApplication abusPermitApplication, string file_path, string IBMS_Permit_no)
        {
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                List<string> paramerters = GetParametersForApprovedMail(abusPermitApplication, IBMS_Permit_no);
                List<string> atteachment_paths = null;
                if (!string.IsNullOrWhiteSpace(file_path))
                {
                    atteachment_paths = new List<string>();
                    atteachment_paths.Add(file_path);
                }
                string to_email_id = string.Empty;
                string cc_email_id = string.Empty;

                if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_employer_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        cdoEmployerContacts lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(new string[] { "EMPLOYER_CONTACT_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lcdoEmployerContacts != null)
                        {
                            cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID" }, new string[] { "=" }, new object[] { lcdoEmployerContacts.employer_id }).FirstOrDefault();
                            if (lcdoEmployer != null && lcdoEmployerContacts != null)
                            {
                                to_email_id = lcdoEmployerContacts.contact_mail_id;
                                cc_email_id = lcdoEmployer.email_id;
                                paramerters.Add(lcdoEmployerContacts.contact_first_name + " " + lcdoEmployerContacts.contact_sur_name);
                            }
                        }
                    }
                }
                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_agent_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        cdoAgentContact lcdoAgentContact = dlBase.Select<cdoAgentContact>(new string[] { "AGENT_CONTACT_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lcdoAgentContact != null)
                        {
                            cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_ID" }, new string[] { "=" }, new object[] { lcdoAgentContact.agent_id }).FirstOrDefault();
                            if (lcdoAgent != null && lcdoAgentContact != null)
                            {
                                to_email_id = lcdoAgentContact.contact_mail_id;
                                cc_email_id = lcdoAgent.email_id;
                                paramerters.Add(lcdoAgentContact.contact_first_name + " " + lcdoAgentContact.contact_sur_name);
                            }
                        }
                    }
                }
                if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusIndividualUser = new busIndividualUser()
                        {
                            idoBase = new cdoIndividualUser()
                            {
                                individual_user_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blIndividualUser(lbusIndividualUser).Refresh();

                        to_email_id = lbusIndividualUser.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusIndividualUser.idoBase.middle_name))
                            paramerters.Add(lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.middle_name + " " + lbusIndividualUser.idoBase.last_name);
                        else
                            paramerters.Add(lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.last_name);
                    }
                }

                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_embassy_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusEmbassyContacts = new busEmbassyContacts()
                        {
                            idoBase = new cdoEmbassyContacts()
                            {
                                embassy_contact_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blEmbassyContacts(lbusEmbassyContacts).Refresh();

                        to_email_id = lbusEmbassyContacts.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusEmbassyContacts.idoBase.contact_first_name))
                            paramerters.Add(lbusEmbassyContacts.idoBase.contact_first_name + " " + lbusEmbassyContacts.idoBase.contact_sur_name);
                    }
                }
                else if (abusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_institution_value)
                {
                    if (abusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        lbusInstitutionContacts = new busInstitutionContacts()
                        {
                            idoBase = new cdoInstitutionContacts()
                            {
                                institution_contact_id = abusPermitApplication.idoBase.applied_by_source_id
                            }
                        };

                        new blInstitutionContacts(lbusInstitutionContacts).Refresh();

                        to_email_id = lbusInstitutionContacts.idoBase.verified_email_id;

                        if (!string.IsNullOrEmpty(lbusInstitutionContacts.idoBase.contact_first_name))
                            paramerters.Add(lbusInstitutionContacts.idoBase.contact_first_name + " " + lbusInstitutionContacts.idoBase.contact_sur_name);
                    }
                }

                if (abusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.exemption_category)
                {
                    string cc_email_id1 = string.Empty;

                    cc_email_id1 = abusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.email_id;                   
                    AddDelimiter(ref cc_email_id, cc_email_id1);                   
                }

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.ChangeofDecisionApprovalMailForExemption, iUserInfo, atteachment_paths, cc_email_id);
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
        private List<string> GetParametersForApprovedMail(busPermitApplication abusPermitApplication, string IBMS_Permit_no)
        {
            List<string> parammeters = new List<string>();
            try
            {
                if (abusPermitApplication.idoBase.permit_category_value == ApplicationConstants.PermitApplicationConstants.PermitApplication.work_permit_category)
                {
                    parammeters.Add(abusPermitApplication.idoBase.permit_category_description);
                    parammeters.Add(abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.surname);
                    parammeters.Add(abusPermitApplication.idoBase.permit_number);
                    parammeters.Add(IBMS_Permit_no);// ApplicantDesignation
                    parammeters.Add(abusPermitApplication.idoBase.permit_application_no);
                }
                else if (abusPermitApplication.idoBase.permit_category_value == ApplicationConstants.PermitApplicationConstants.PermitApplication.Investor_permit_category)
                {
                    parammeters.Add(abusPermitApplication.idoBase.permit_category_description);
                    parammeters.Add(abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.surname);
                    parammeters.Add(abusPermitApplication.idoBase.permit_number);
                    parammeters.Add(IBMS_Permit_no);// ApplicantDesignation
                    parammeters.Add(abusPermitApplication.idoBase.permit_application_no);
                }
                else if (abusPermitApplication.idoBase.permit_category_value == ApplicationConstants.PermitApplicationConstants.PermitApplication.Study_permit_category)
                {
                    parammeters.Add(abusPermitApplication.idoBase.permit_category_description);
                    parammeters.Add(abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.surname);
                    parammeters.Add(abusPermitApplication.idoBase.permit_number);
                    parammeters.Add(IBMS_Permit_no);// ApplicantDesignation
                    parammeters.Add(abusPermitApplication.idoBase.permit_application_no);
                }
                else if (abusPermitApplication.idoBase.permit_category_value == ApplicationConstants.PermitApplicationConstants.PermitApplication.resident_permit_category)
                {
                    parammeters.Add(abusPermitApplication.idoBase.permit_category_description);
                    parammeters.Add(abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.surname);
                    parammeters.Add(abusPermitApplication.idoBase.permit_number);
                    parammeters.Add(IBMS_Permit_no);// ApplicantDesignation
                    parammeters.Add(abusPermitApplication.idoBase.permit_application_no);
                }
                else if (abusPermitApplication.idoBase.permit_category_value == ApplicationConstants.PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
                {
                    parammeters.Add(abusPermitApplication.idoBase.permit_category_description);
                    parammeters.Add(abusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.surname);
                    parammeters.Add(abusPermitApplication.idoBase.permit_number);
                    parammeters.Add(IBMS_Permit_no);// ApplicantDesignation
                    parammeters.Add(abusPermitApplication.idoBase.permit_application_no);
                }
                else if (abusPermitApplication.idoBase.permit_category_value == ApplicationConstants.PermitApplicationConstants.PermitApplication.exemption_category)
                {
                    parammeters.Add(abusPermitApplication.idoBase.permit_type_description);
                    parammeters.Add(abusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail.idoBase.surname);
                    parammeters.Add(abusPermitApplication.idoBase.permit_number);
                    parammeters.Add(IBMS_Permit_no);// ApplicantDesignation
                    parammeters.Add(abusPermitApplication.idoBase.permit_application_no);
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return parammeters;
        }





        public static string ReplaceFirstOccurrence(string text, string oldValue, string newValue)
        {
            int index = text.IndexOf(oldValue);
            if (index < 0)
            {
                return text;
            }
            return text.Substring(0, index) + newValue + text.Substring(index + oldValue.Length);
        }

        public List<busExemption> GetDependentExemptionList(long ExemptionApplicationId)
        {
            List<busExemption> lstdependentexemption = new List<busExemption>();
            try
            {

                if (ExemptionApplicationId > 0)
                {
                    lstdependentexemption = GetExemptionListBasedonExemptionApplicationID(ExemptionApplicationId);

                    lstdependentexemption = lstdependentexemption.Where(x => x.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value).ToList();

                    if (lstdependentexemption != null && lstdependentexemption.Count > 0)
                    {
                        return lstdependentexemption;
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstdependentexemption;
        }

        public entStringData AlertPopupForExemptionStatusChanged()
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (ibusExemptionChangeRequest.idoBase.exemption_id > 0)
                {

                    cdoExemption lcdoExemption = blExemption.GetCdoExemptionById(ibusExemptionChangeRequest.idoBase.exemption_id);
                    if (lcdoExemption != null)
                    {
                        if (lcdoExemption.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                        {
                            if (ibusExemptionChangeRequest.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                            {
                                List<busExemption> lstdependentexemption = GetDependentExemptionList(lcdoExemption.permit_application_id);

                                if (lstdependentexemption != null && lstdependentexemption.Count > 0)
                                {
                                    //Dependents are added to this Exemption, hence those dependent's Exemption Nos: {0} also are to be approved.
                                    entStringData lentstringdata = new srvAdminServiceUtility().Getmessagebasedonmessagenumber(3549, false);
                                    string message = lentstringdata.Data;

                                    List<string> dependentExemptionNumbers = new List<string>();

                                    // Iterate over each dependent in lstdependentexemption
                                    foreach (var obj in lstdependentexemption)
                                    {
                                        string dependentExemptionNumber = obj.idoBase.ibms_exemption_ref_no;

                                        // Add the exemption number to the list
                                        dependentExemptionNumbers.Add(dependentExemptionNumber);
                                    }

                                    // Join all the exemption numbers into a single string
                                    string exemptionNumbersString = string.Join(", ", dependentExemptionNumbers);

                                    lentstringdata.Data = string.Format(message, exemptionNumbersString);

                                    return lentstringdata;
                                }



                            }
                            else if (ibusExemptionChangeRequest.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit ||
                                ibusExemptionChangeRequest.idoBase.exemption_status_value == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit)
                            {
                                List<busExemption> lstdependentexemption = GetDependentExemptionList(lcdoExemption.permit_application_id);

                                if (lstdependentexemption != null && lstdependentexemption.Count > 0)
                                {
                                    entStringData lentstringdata = new srvAdminServiceUtility().Getmessagebasedonmessagenumber(3550, false);
                                    string message = lentstringdata.Data;

                                    List<string> dependentNames = new List<string>();

                                    // Iterate over each dependent in lstdependentexemption
                                    foreach (var obj in lstdependentexemption)
                                    {
                                        string dependentName = string.Concat(obj.idoBase.first_name, " ", obj.idoBase.last_name);

                                        // Add the exemption number to the list
                                        dependentNames.Add(dependentName);
                                    }

                                    // Join all the exemption numbers into a single string
                                    string dependentNamesString = string.Join(", ", dependentNames);

                                    lentstringdata.Data = string.Format(message, dependentNamesString);

                                    return lentstringdata;
                                    //Dependents are added to this Exemption, hence Exemptions of those Dependent's namely {0}, {1} also will be rejected.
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
            return lentStringData;
        }
    }
}
