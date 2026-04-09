using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    public class blVisaChangeRequest : blBase
    {
        public blVisaChangeRequest(busVisaChangeRequest abusVisaChangeRequest) : base(abusVisaChangeRequest)
        {
            ibusVisaChangeRequest = abusVisaChangeRequest;
        }
        public busVisaChangeRequest ibusVisaChangeRequest { get; private set; }

        public string iPreviousStatusValue = string.Empty;
        public override busBase BeforeSave()
        {
            base.BeforeSave();
            if (ibusVisaChangeRequest.idoBase.iOldColumnValues != null && ibusVisaChangeRequest.idoBase.iOldColumnValues.Count > 0)
            {
                iPreviousStatusValue = ibusVisaChangeRequest.idoBase.iOldColumnValues["PERMIT_STATUS_VALUE"].ToString();
            }
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return ibusVisaChangeRequest;
        }
        public void CreateNewVisaChangeRequest()
        {

            UserInfo userInfo = DBInfo.iDBInfo.iUserInfo;
            if (userInfo == null)
            {
                userInfo = new UserInfo();
                userInfo.userLoginID = JsonToken.Instance.GetUserLoginID();
            }

            ibusVisaChangeRequest.idoBase.request_date = DateTime.Now;
            ibusVisaChangeRequest.idoBase.request_by = userInfo.userLoginID;
            ibusVisaChangeRequest.idoBase.request_status_value = PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_PENDING;
            SetVisaDetailIntoChangeRequest();
        }
        private void SetVisaDetailIntoChangeRequest()
        {
            cdoVisa lcdoVisa = blVisa.GetCdoVisaById(ibusVisaChangeRequest.idoBase.visa_id);
            if (lcdoVisa != null)
            {
                ibusVisaChangeRequest.idoBase.visa_id = lcdoVisa.visa_id;
                ibusVisaChangeRequest.idoBase.permit_application_id = lcdoVisa.permit_application_id;
                ibusVisaChangeRequest.idoBase.passport_no = lcdoVisa.passport_no;
                ibusVisaChangeRequest.idoBase.nationality_value = lcdoVisa.nationality_value;
                ibusVisaChangeRequest.idoBase.issued_date = lcdoVisa.issued_date;
                ibusVisaChangeRequest.idoBase.valid_from_date = lcdoVisa.valid_from_date;
                ibusVisaChangeRequest.idoBase.valid_to_date = lcdoVisa.valid_to_date;
                ibusVisaChangeRequest.idoBase.permit_category_value = lcdoVisa.permit_category_value;
                ibusVisaChangeRequest.idoBase.permit_type_value = lcdoVisa.permit_type_value;
                ibusVisaChangeRequest.idoBase.permit_status_value = lcdoVisa.permit_status_value;
                ibusVisaChangeRequest.idoBase.ibms_permit_ref_no = lcdoVisa.ibms_permit_ref_no;
                ibusVisaChangeRequest.idoBase.passport_expiry_date = lcdoVisa.passport_expiry_date;
                ibusVisaChangeRequest.idoBase.first_name = lcdoVisa.first_name;
                ibusVisaChangeRequest.idoBase.last_name = lcdoVisa.last_name;
                ibusVisaChangeRequest.idoBase.date_of_birth = lcdoVisa.date_of_birth;
                ibusVisaChangeRequest.idoBase.gender_value = lcdoVisa.gender_value;
                ibusVisaChangeRequest.idoBase.application_type_value = lcdoVisa.application_type_value;
                ibusVisaChangeRequest.idoBase.permit_category = lcdoVisa.permit_category;
                ibusVisaChangeRequest.idoBase.applicant_type_value = lcdoVisa.applicant_type_value;
                ibusVisaChangeRequest.idoBase.permit_number = lcdoVisa.permit_number;
                ibusVisaChangeRequest.idoBase.source_primary_id = lcdoVisa.source_primary_id;
                //ibusVisaChangeRequest.idoBase.organization = lcdoVisa.organization;
                ibusVisaChangeRequest.idoBase.no_of_days_valid = lcdoVisa.no_of_days_valid;
                ibusVisaChangeRequest.idoBase.natioanlity_description = lcdoVisa.natioanlity_description;
                ibusVisaChangeRequest.idoBase.permit_status_description = lcdoVisa.permit_status_description;
                ibusVisaChangeRequest.idoBase.permit_category_description = lcdoVisa.permit_category_description;
                ibusVisaChangeRequest.idoBase.permit_type_description = lcdoVisa.permit_type_description;
                ibusVisaChangeRequest.idoBase.gender_description = lcdoVisa.gender_description;
                ibusVisaChangeRequest.idoBase.is_status_updated = lcdoVisa.is_status_updated;
                ibusVisaChangeRequest.idoBase.application_type_description = lcdoVisa.application_type_description;
                ibusVisaChangeRequest.idoBase.is_remark_to_be_in_letter = lcdoVisa.is_remark_to_be_in_letter;
                ibusVisaChangeRequest.idoBase.letter_remarks = lcdoVisa.letter_remarks;

                cdoPermitApplication lcdoPermitApplication = blVisa.GetPermitapplicationDetails(lcdoVisa.permit_application_id);
                if (lcdoPermitApplication != null)
                {
                    ibusVisaChangeRequest.idoBase.permit_application_no = lcdoPermitApplication.permit_application_no;
                }
                ibusVisaChangeRequest.idoBase.previous_permit = JsonUtility.SerializeObject(lcdoVisa);
            }
        }


        internal void SetRequestByFullName()
        {
            if (!string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.request_by))
            {
                ibusVisaChangeRequest.idoBase.request_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusVisaChangeRequest.idoBase.request_by);
            }
        }

        public void OpenVisaChangeRequest()
        {
            if (ibusVisaChangeRequest.idoBase != null && ibusVisaChangeRequest.idoBase.visa_change_request_id > 0)
            {
                Open();

                cdoVisa lcdoVisa = blVisa.GetCdoVisaById(ibusVisaChangeRequest.idoBase.visa_id);
                if (lcdoVisa != null)
                {
                    cdoPermitApplication lcdoPermitApplication = blVisa.GetPermitapplicationDetails(lcdoVisa.permit_application_id);
                    {
                        if (lcdoPermitApplication != null)
                        {
                            ibusVisaChangeRequest.idoBase.permit_application_no = lcdoPermitApplication.permit_application_no;
                        }
                    }
                }

            }
        }

        public void SaveVisaChangeRequest()
        {
            if (ValidateVisaChangeRequest() && ibusVisaChangeRequest.errorMsgList != null && ibusVisaChangeRequest.errorMsgList.Count == 0)
            {
                SetChangeRequestNo();
                SaveInternal();
                UpdateVisa();
            }
        }

        private bool ValidateVisaChangeRequest()
        {

            if (ibusVisaChangeRequest.errorMsgList == null)
                ibusVisaChangeRequest.errorMsgList = new List<uMessage>();

            if (ValidatePermitChangeRequestMandatoryFields() && !CheckChangeRequestAlreadyExists())
            {
                if (CheckDataModificationIsDoneOrNot())
                {
                    ValidateLoggedUserIsValid();
                }
            }

            if (ibusVisaChangeRequest.errorMsgList != null && ibusVisaChangeRequest.errorMsgList.Count == 0)
                return true;

            return false;

        }

        private bool ValidatePermitChangeRequestMandatoryFields()
        {
            if (ibusVisaChangeRequest.errorMsgList == null)
                ibusVisaChangeRequest.errorMsgList = new List<uMessage>();
            string mandatory = "{0} is mandatory.";

            if (string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.comments))
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Comments");
            if (string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.request_status_value))
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Request status");
            if (ibusVisaChangeRequest.idoBase.visa_id <= 0)
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Permit Id");
            if (string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.first_name))
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "First Name");
            if (string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.last_name))
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Last Name");
            if (ibusVisaChangeRequest.idoBase.date_of_birth == null)
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Date of birth");
            if (string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.passport_no))
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Passport No");
            if (string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.nationality_value))
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Nationality");
            if (ibusVisaChangeRequest.idoBase.valid_from_date == null)
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Valid From Date");
            if (ibusVisaChangeRequest.idoBase.valid_to_date == null)
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Valid To Date");
            if (string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.permit_status_value))
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Permit Status Value");
            if (string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.gender_value))
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Gender Value");
            if (string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.passport_expiry_date.ToString()))
                ibusVisaChangeRequest.AddErrorMsg(mandatory, "Passport Expiry Date");

            if (ibusVisaChangeRequest.errorMsgList != null && ibusVisaChangeRequest.errorMsgList.Count == 0)
                return true;

            return false;
        }

        private void ValidateLoggedUserIsValid()
        {
            if (!CheckLoggedUserIsValid())
            {
                AddVisaChangeRequestSetErrorMsg("The logged-in user is not authorized to create or update a permit change request.");
            }
        }
        private bool CheckLoggedUserIsValid()
        {
            try
            {
                string userLoginId = DBInfo.iDBInfo.iUserInfo.userLoginID;
                string currentStatus = ibusVisaChangeRequest.idoBase.permit_status_value;
                string previousStatus = GetVisaStatusForValidation();
                string metaDataName = string.Empty;

                if (currentStatus == previousStatus)
                {
                    metaDataName = PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_OFFICER_META
                        + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_MANAGER_META
                        + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_DIRECTOR_META
                        + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_PS_META
                        + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_MINISTER_META;
                }
                else if (previousStatus == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit &&
                    (currentStatus == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit ||
                    currentStatus == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit))
                {
                    metaDataName = PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_OFFICER_META
                        + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_MANAGER_META
                            + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_DIRECTOR_META
                        + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_PS_META
                        + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_MINISTER_META;
                }
                else if (currentStatus == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit &&
                   (previousStatus == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit ||
                   previousStatus == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit))
                {

                    metaDataName = PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_MANAGER_META
                            + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_DIRECTOR_META
                        + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_PS_META
                        + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_MINISTER_META;

                }

                entUserList lentUserList = AdminWrapper.GetUsersBasedOnConfiguredMetaData(
                    PermitApplicationConstants.PermitApplication.permit_application_group_config_id,
                    PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_OFFICER_CONST, metaDataName, "");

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

        private string GetVisaStatusForValidation()
        {
            try
            {
                cdoVisa lcdoVisa = JsonUtility.DeserializeObject<cdoVisa>(ibusVisaChangeRequest.idoBase.previous_permit);
                if (lcdoVisa != null)
                    return lcdoVisa.permit_status_value;
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }

            cdoVisa llcdoVisa = blVisa.GetCdoVisaById(ibusVisaChangeRequest.idoBase.visa_id);
            if (llcdoVisa != null)
                return llcdoVisa.permit_status_value;

            return string.Empty;
        }

        private bool CheckDataModificationIsDoneOrNot()
        {
            cdoVisa lcdoVisa = blVisa.GetCdoVisaById(ibusVisaChangeRequest.idoBase.visa_id);
            if (lcdoVisa != null && lcdoVisa.visa_id > 0)
            {
                if (!CheckVisaIsChanged(lcdoVisa))
                {
                    AddVisaChangeRequestSetErrorMsg("Please update any permit details to initiate a change request..");
                    return false;
                }
                //newly added....s
                if (ibusVisaChangeRequest.idoBase.valid_to_date > ibusVisaChangeRequest.idoBase.passport_expiry_date)
                {
                    ibusVisaChangeRequest.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = string.Format(AdminWrapper.GetMessageBasedOnMessageNo(6002), ibusVisaChangeRequest.idoBase.passport_expiry_date.Value.ToString("dd/MMM/yyyy")) });
                    return false;
                }
            }
            return true;
        }

        private void AddVisaChangeRequestSetErrorMsg(string aMessageNo, string ParameterValue = null)
        {
            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = aMessageNo;
                luMessage.errorMsgType = messageType.Error;
                if (ibusVisaChangeRequest.errorMsgList == null)
                    ibusVisaChangeRequest.errorMsgList = new List<uMessage>();
                if (!string.IsNullOrEmpty(ParameterValue))
                {
                    if (luMessage.errorMsg.Contains("{0}"))
                    {
                        luMessage.errorMsg = string.Format(luMessage.errorMsg, ParameterValue);
                    }
                }
                ibusVisaChangeRequest.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
        }
        private bool CheckVisaIsChanged(cdoVisa lcdoVisa)
        {
            if (lcdoVisa == null)
                return false;

            if (string.Equals(ibusVisaChangeRequest.idoBase.first_name, lcdoVisa.first_name) &&
                string.Equals(ibusVisaChangeRequest.idoBase.last_name, lcdoVisa.last_name) &&
                string.Equals(ibusVisaChangeRequest.idoBase.date_of_birth, lcdoVisa.date_of_birth) &&
                string.Equals(ibusVisaChangeRequest.idoBase.passport_no, lcdoVisa.passport_no) &&
                string.Equals(ibusVisaChangeRequest.idoBase.nationality_value, lcdoVisa.nationality_value) &&
                string.Equals(ibusVisaChangeRequest.idoBase.valid_from_date, lcdoVisa.valid_from_date) &&
                string.Equals(ibusVisaChangeRequest.idoBase.valid_to_date, lcdoVisa.valid_to_date) &&
                string.Equals(ibusVisaChangeRequest.idoBase.permit_status_value, lcdoVisa.permit_status_value) &&
                //Added ....
                string.Equals(ibusVisaChangeRequest.idoBase.gender_value, lcdoVisa.gender_value) &&
                string.Equals(ibusVisaChangeRequest.idoBase.passport_expiry_date, lcdoVisa.passport_expiry_date))
            {
                return false;
            }
            return true;
        }


        private bool CheckChangeRequestAlreadyExists()
        {
            cdoVisaChangeRequest lcdoVisaChangeRequest = dlBase.Select<cdoVisaChangeRequest>(new string[] { "VISA_CHANGE_REQUEST_ID", "VISA_ID", "REQUEST_STATUS_VALUE" },
                new string[] { "!=", "=", "=" }, new object[] {ibusVisaChangeRequest.idoBase.visa_change_request_id,
                ibusVisaChangeRequest.idoBase.visa_id,PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_PENDING}).OrderByDescending(x => x.visa_change_request_id).FirstOrDefault();

            if (lcdoVisaChangeRequest != null)
            {
                AddVisaChangeRequestSetErrorMsg("Change Request already exists for current Permit.");
                return true;
            }
            return false;
        }

        private void SetChangeRequestNo()
        {
            if (ibusVisaChangeRequest != null && ibusVisaChangeRequest.idoBase != null &&
                string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.visa_change_request_no))
            {
                List<cdoVisaChangeRequest> lstcdoVisaChangeRequest = GetVisaChangeRequestByVisaId(ibusVisaChangeRequest.idoBase.visa_id);
                if (lstcdoVisaChangeRequest != null && lstcdoVisaChangeRequest.Count > 0)
                {
                    int count = lstcdoVisaChangeRequest.Count + 1;
                    if (count.ToString().Length == 1)
                    {
                        ibusVisaChangeRequest.idoBase.visa_change_request_no = "0" + count.ToString();
                        return;
                    }
                    ibusVisaChangeRequest.idoBase.visa_change_request_no = count.ToString();
                }
                else
                {
                    ibusVisaChangeRequest.idoBase.visa_change_request_no = "01";
                }
            }
        }

        internal List<cdoVisaChangeRequest> GetVisaChangeRequestByVisaId(long visa_id)
        {
            return dlBase.Select<cdoVisaChangeRequest>(new string[] { "VISA_ID" }, new string[] { "=" },
                new object[] { visa_id }).ToList();
        }

        private void SaveInternal()
        {
            try
            {
                if (ibusVisaChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_APPLIED)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = ibusVisaChangeRequest.idoBase.permit_application_id;

                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.Open();

                    if (ibusVisaChangeRequest.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                    {

                        if (ibusVisaChangeRequest.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                        {
                            if (string.IsNullOrEmpty(ibusVisaChangeRequest.idoBase.permit_number))
                            {
                                lbusPermitApplication.ibusVisitorsVisaApplication = lblPermitApplication.LoadVisaPermitExtensionDetails(lbusPermitApplication.idoBase.permit_application_id);
                                ibusVisaChangeRequest.idoBase.permit_number = lblPermitApplication.GenerateVisitorsVisaPermitReferenceNO();
                            }
                        }
                    }
                }
                Save();
                //SaveRemarktoChangeIndetails();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveRemarktoChangeIndetails()
        {
            try
            {
                if (ibusVisaChangeRequest.idoBase.is_remark_to_be_in_letter == MasterConstants.YesConst && ibusVisaChangeRequest.ilstbusPermitApplicationRecommendationRemark.Any(x => x.idoBase.is_checked == MasterConstants.YesConst))
                {
                    List<busPermitApplicationRecommendationRemark> lstbusPermitApplicationRecommendationRemark = ibusVisaChangeRequest.ilstbusPermitApplicationRecommendationRemark.Where(x => x.idoBase.is_checked == MasterConstants.YesConst).ToList();
                    if (lstbusPermitApplicationRecommendationRemark != null && lstbusPermitApplicationRecommendationRemark.Count > 0)
                    {
                        if (ibusVisaChangeRequest.idoBase.letter_remarks != null)
                        {
                            ibusVisaChangeRequest.idoBase.letter_remarks = null;
                        }
                        foreach (var obj in lstbusPermitApplicationRecommendationRemark)
                        {
                            if (obj.idoBase.remark_value != PermitApplicationConstants.PermitApplication.other_remark_type)
                            {
                                ibusVisaChangeRequest.idoBase.letter_remarks += (!string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.letter_remarks) ? "," : "") + obj.idoBase.remark_description;
                                //ibusPermitApplication.idoBase.letter_remarks = obj.idoBase.remark_description;
                            }
                            else
                            {
                                ibusVisaChangeRequest.idoBase.letter_remarks += (!string.IsNullOrWhiteSpace(ibusVisaChangeRequest.idoBase.letter_remarks) ? "," : "") + obj.idoBase.other_remarks;
                                //ibusPermitApplication.idoBase.letter_remarks = obj.idoBase.other_remarks;
                            }

                            blPermitApplicationRecommendationRemark lblPermitApplicationRecommendationRemark = new blPermitApplicationRecommendationRemark(obj);
                            obj.idoBase.is_remarks_on_change_in_details = "Y";
                            obj.idoBase.permit_change_request_id = ibusVisaChangeRequest.idoBase.visa_change_request_id;
                            lblPermitApplicationRecommendationRemark.SaveRecommendationRemark();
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

        private void UpdateVisa()
        {
            if (ibusVisaChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_APPLIED)
            {
                cdoVisa LcdoVisa = blVisa.GetCdoVisaById(ibusVisaChangeRequest.idoBase.visa_id);
                if (LcdoVisa != null)
                {
                    string previous_status_value = string.Empty;
                    previous_status_value = LcdoVisa.permit_status_value;
                    busVisa lbusVisa = new busVisa();
                    lbusVisa.idoBase = LcdoVisa;
                    lbusVisa.idoBase.first_name = ibusVisaChangeRequest.idoBase.first_name;
                    lbusVisa.idoBase.last_name = ibusVisaChangeRequest.idoBase.last_name;
                    lbusVisa.idoBase.date_of_birth = ibusVisaChangeRequest.idoBase.date_of_birth;
                    lbusVisa.idoBase.passport_no = ibusVisaChangeRequest.idoBase.passport_no;
                    lbusVisa.idoBase.nationality_value = ibusVisaChangeRequest.idoBase.nationality_value;
                    lbusVisa.idoBase.valid_from_date = ibusVisaChangeRequest.idoBase.valid_from_date;
                    lbusVisa.idoBase.valid_to_date = ibusVisaChangeRequest.idoBase.valid_to_date;
                    lbusVisa.idoBase.permit_status_value = ibusVisaChangeRequest.idoBase.permit_status_value;
                    lbusVisa.idoBase.no_of_days_valid = ibusVisaChangeRequest.idoBase.no_of_days_valid;
                    lbusVisa.idoBase.is_status_updated = PermitApplicationConstants.Permit.Permit_Change_Request.Y;
                    lbusVisa.idoBase.permit_number = ibusVisaChangeRequest.idoBase.permit_number;
                    lbusVisa.idoBase.letter_remarks = ibusVisaChangeRequest.idoBase.letter_remarks;
                    ///added new
                    lbusVisa.idoBase.gender_value = ibusVisaChangeRequest.idoBase.gender_value;
                    lbusVisa.idoBase.passport_expiry_date = ibusVisaChangeRequest.idoBase.passport_expiry_date;



                    new blVisa(lbusVisa).SaveVisa();

                    UpdateApplicationStatus(lbusVisa);

                    SendMailNotification(lbusVisa, previous_status_value);
                }
            }
        }

        private void UpdateApplicationStatus(busVisa abusVisa)
        {
            try
            {
                if (ibusVisaChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_APPLIED)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = abusVisa.idoBase.permit_application_id;

                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.Open();
                    //lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();

                    if (lbusPermitApplication.idoBase.status_value == PermitApplicationConstants.PermitApplication.rejected_status_value
                        && abusVisa.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit
                        )
                    {
                        lbusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.approved_status_value;
                        lbusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.approved_status_value;
                        lbusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.issuance_of_permit_action_value;
                        lbusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.approved_recommendation_value;
                        lbusPermitApplication.idoBase.start_date = abusVisa.idoBase.valid_from_date;
                        lbusPermitApplication.idoBase.end_date = abusVisa.idoBase.valid_to_date;
                        lbusPermitApplication.idoBase.no_of_days_valid = abusVisa.idoBase.no_of_days_valid;
                        lbusPermitApplication.idoBase.permit_number = abusVisa.idoBase.permit_number;
                        lbusPermitApplication.idoBase.letter_remarks = abusVisa.idoBase.letter_remarks;

                    }
                    lblPermitApplication.SavePermitApplication();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SendMailNotification(busVisa abusVisa, string previous_status_value)
        {
            try
            {
                ibusVisaChangeRequest.userInfo = DBInfo.iDBInfo.iUserInfo;
                if (ibusVisaChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_APPLIED)
                {
                    SendMailNotificationToIndividual(ibusVisaChangeRequest.userInfo, abusVisa, previous_status_value);
                }
            }
            catch (Exception)
            {

                throw;
            }

        }

        private void SendMailNotificationToIndividual(UserInfo iUserInfo, busVisa abusPermit, string previous_status_value)
        {
            string IBMS_Permit_no = string.Empty;
            byte[] lbytes = [];
            try
            {
                if (abusPermit != null && abusPermit.idoBase != null)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = abusPermit.idoBase.permit_application_id;

                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.Open();


                    if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
                    {
                        blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                        lblVisitorsVisaApplication.OpenVisitorVisaApplication();
                    }


                    if (previous_status_value != ibusVisaChangeRequest.idoBase.permit_status_value)
                    {
                        if (abusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                        {
                            lbytes = lblPermitApplication.PrintPermitLetterForVisitorsVisa(true, lbusPermitApplication.idoBase.permit_application_id);

                            string file_path = string.Empty;
                            if (lbytes != null)
                            {
                                file_path = lblPermitApplication.SavePDFandReturnSavedFilePath(lbytes, "VisaLetter", lbusPermitApplication.idoBase.permit_application_no);
                            }
                            SendApprovedMail(iUserInfo, lbusPermitApplication, file_path, abusPermit.idoBase.ibms_permit_ref_no);
                        }
                        else if (abusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit)
                        {
                            lbytes = lblPermitApplication.PrintRejectionVisitorsVisa(true, lbusPermitApplication.idoBase.permit_application_id);

                            string file_path = string.Empty;
                            if (lbytes != null)
                            {
                                file_path = lblPermitApplication.SavePDFandReturnSavedFilePath(lbytes, "RejectionLetter", lbusPermitApplication.idoBase.permit_application_no);
                            }
                            SendRejectedMail(iUserInfo, lbusPermitApplication, file_path, abusPermit.idoBase.ibms_permit_ref_no);
                        }
                        else if (abusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit)
                        {
                            SendCancelledMail(iUserInfo, lbusPermitApplication, abusPermit.idoBase.ibms_permit_ref_no);
                        }
                    }
                    else
                    {

                        lbytes = lblPermitApplication.PrintPermitLetterForVisitorsVisa(true, lbusPermitApplication.idoBase.permit_application_id);



                        string file_path = string.Empty;
                        if (lbytes != null)
                        {
                            file_path = lblPermitApplication.SavePDFandReturnSavedFilePath(lbytes, "VisaLetter", lbusPermitApplication.idoBase.permit_application_no);
                        }

                        SendVisaChangeddMail(iUserInfo, lbusPermitApplication, file_path, abusPermit.idoBase.ibms_permit_ref_no);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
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


                string cc_email_id1 = string.Empty;

                cc_email_id1 = abusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.email_id;
                AddDelimiter(ref cc_email_id, cc_email_id1);


                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.ChangeofDecisionApprovalMailForVisa, iUserInfo, atteachment_paths, cc_email_id);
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
                parammeters.Add("Visa");
                parammeters.Add(abusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.surname);
                parammeters.Add(abusPermitApplication.idoBase.permit_number);
                // parammeters.Add(IBMS_Permit_no);// ApplicantDesignation
                parammeters.Add(abusPermitApplication.idoBase.permit_application_no);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return parammeters;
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

                string cc_email_id1 = string.Empty;

                cc_email_id1 = abusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.email_id;


                AddDelimiter(ref cc_email_id, cc_email_id1);

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.ChangeofDecisionRejectionForVisa, iUserInfo, atteachment_paths, cc_email_id);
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
                cc_mail_id1 = abusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.email_id;

                AddDelimiter(ref cc_email_id, cc_mail_id1);

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.ChangeofDecisionCancelledForVisa, iUserInfo, atteachment_paths, cc_email_id);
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

        private void SendVisaChangeddMail(UserInfo iUserInfo, busPermitApplication abusPermitApplication, string file_path, string IBMS_Permit_no)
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

                string cc_mail_id1 = string.Empty;
                cc_mail_id1 = abusPermitApplication.ibusVisitorsVisaApplication.ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.email_id;

                AddDelimiter(ref cc_email_id, cc_mail_id1);

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.ChangeofDecisionReveciedForVisa, iUserInfo, atteachment_paths, cc_email_id);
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
    }

}
