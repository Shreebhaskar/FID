using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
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

                cdoPermitApplication lcdoPermitApplication =blVisa.GetPermitapplicationDetails(lcdoVisa.permit_application_id);
                if(lcdoPermitApplication != null)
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
                if(lcdoVisa != null)
                {
                    cdoPermitApplication lcdoPermitApplication = blVisa.GetPermitapplicationDetails(lcdoVisa.permit_application_id);
                    {
                        if(lcdoPermitApplication != null)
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

            if (!CheckChangeRequestAlreadyExists())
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
                    metaDataName = PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_OFFICER_META + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_MANAGER_META;
                }
                else if (previousStatus == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit &&
                    (currentStatus == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit ||
                    currentStatus == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit))
                {
                    metaDataName = PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_OFFICER_META + "," + PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_MANAGER_META;
                }
                else if (currentStatus == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit &&
                   (previousStatus == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit ||
                   previousStatus == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit))
                {
                    metaDataName = PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_MANAGER_META;
                }

                entUserList lentUserList = AdminWrapper.GetUsersBasedOnConfiguredMetaData(
                    PermitApplicationConstants.PermitApplication.permit_application_group_config_id, PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_OFFICER_CONST, metaDataName, "");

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
                string.Equals(ibusVisaChangeRequest.idoBase.permit_status_value, lcdoVisa.permit_status_value))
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
                Save();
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

                    new blVisa(lbusVisa).SaveVisa();
                }
            }
        }

    }
    
}
