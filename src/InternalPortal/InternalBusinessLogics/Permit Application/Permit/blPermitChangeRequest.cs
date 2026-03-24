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
    public class blPermitChangeRequest : blBase
    {
        public blPermitChangeRequest(busPermitChangeRequest abusPermitChangeRequest) : base(abusPermitChangeRequest)
        {
            ibusPermitChangeRequest = abusPermitChangeRequest;
        }
        public string iPreviousStatusValue = string.Empty;

        public busPermitChangeRequest ibusPermitChangeRequest { get; private set; }

        public void CreateNewPermitChangeRequest()
        {
            UserInfo userInfo = DBInfo.iDBInfo.iUserInfo;
            if (userInfo == null)
            {
                userInfo = new UserInfo();
                userInfo.userLoginID = JsonToken.Instance.GetUserLoginID();
            }

            ibusPermitChangeRequest.idoBase.request_date = DateTime.Now;
            ibusPermitChangeRequest.idoBase.request_by = userInfo.userLoginID;
            ibusPermitChangeRequest.idoBase.request_status_value = PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_PENDING;
            SetPermitDetailIntoChangeRequest();
            SetPermitApplicationNo();
            SetRequestByFullName();
            LoadRemarksForChangeInDetails();
        }

        public void OpenPermitChangeRequest()
        {
            if (CheckPrimaryKeyIsZero())
                return;
            try
            {
                Open();
                LoadRemarksForChangeInDetails();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public override busBase AfterOpen()
        {
            SetRequestByFullName();
            SetPermitApplicationNo();
            return base.AfterOpen();
        }

        public override busBase BeforeSave()
        {
            base.BeforeSave();
            if (ibusPermitChangeRequest.idoBase.iOldColumnValues != null && ibusPermitChangeRequest.idoBase.iOldColumnValues.Count > 0)
            {
                iPreviousStatusValue = ibusPermitChangeRequest.idoBase.iOldColumnValues["PERMIT_STATUS_VALUE"].ToString();
            }
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return ibusPermitChangeRequest;
        }

        internal void SetRequestByFullName()
        {
            if (CheckNativeBusIsNull())
                return;

            if (!string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.request_by))
            {
                ibusPermitChangeRequest.idoBase.request_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPermitChangeRequest.idoBase.request_by);
            }
        }

        private void SaveInternal()
        {
            if (CheckNativeBusIsNull())
                return;

            try
            {
                if (ibusPermitChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_APPLIED)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication = LoadPermitApplicationDetail();

                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.Open();
                    lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();

                    if (ibusPermitChangeRequest.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                    {

                        if (ibusPermitChangeRequest.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                        {
                            if (string.IsNullOrEmpty(ibusPermitChangeRequest.idoBase.permit_number))
                            {
                                if (lbusPermitApplication.idoBase.permit_category_value == "STUPR")
                                {
                                    ibusPermitChangeRequest.idoBase.permit_number = lblPermitApplication.GenerateStudyPermitRefNO();
                                }
                                else if (lbusPermitApplication.idoBase.permit_category_value == "RESPR")
                                {
                                    (var residentPermitApplication, var primaryApplicantDetail) = lblPermitApplication.LoadResidentPermitApplicationDetails(lbusPermitApplication.idoBase.permit_application_id);
                                    lbusPermitApplication.ibusResidentPermitApplication = residentPermitApplication ?? new busResidentPermitApplication();
                                    lbusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail = primaryApplicantDetail ?? new busResidentPermitApplicationPrimaryApplicantDetail();
                                    ibusPermitChangeRequest.idoBase.permit_number = lblPermitApplication.GenerateResidentPermitApplicationRefNO(lbusPermitApplication.idoBase.permit_application_no);
                                }
                                else if (lbusPermitApplication.idoBase.permit_category_value == "VISPR")
                                {
                                    lbusPermitApplication.ibusVisitorsVisaApplication = lblPermitApplication.LoadVisaPermitExtensionDetails(lbusPermitApplication.idoBase.permit_application_id);
                                    ibusPermitChangeRequest.idoBase.permit_number = lblPermitApplication.GenerateVisitorsVisaPermitReferenceNO();
                                }
                                else
                                {
                                    ibusPermitChangeRequest.idoBase.permit_number = lblPermitApplication.GeneratePermitReferenceNO();
                                }
                            }
                        }
                        else if (ibusPermitChangeRequest.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                        {
                            if (lbusPermitApplication.idoBase.permit_category_value == "RESPR")
                            {
                                (var residentPermitApplication, var primaryApplicantDetail) = lblPermitApplication.LoadResidentPermitApplicationDetails(lbusPermitApplication.idoBase.permit_application_id);
                                lbusPermitApplication.ibusResidentPermitApplication = residentPermitApplication ?? new busResidentPermitApplication();
                                lbusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail = primaryApplicantDetail ?? new busResidentPermitApplicationPrimaryApplicantDetail();
                                if (string.IsNullOrEmpty(ibusPermitChangeRequest.idoBase.permit_number))
                                {
                                    ibusPermitChangeRequest.idoBase.permit_number = lblPermitApplication.GenerateDependentResidentPermitApplicationRefNO(ibusPermitChangeRequest.idoBase.permit_number);
                                }
                            }
                            else if (string.IsNullOrEmpty(ibusPermitChangeRequest.idoBase.permit_number))
                            {
                                ibusPermitChangeRequest.idoBase.permit_number = lblPermitApplication.GenerateDependentPermitReferenceNO(ibusPermitChangeRequest.idoBase.permit_number);
                            }
                        }
                    }


                }
                Save();
                SaveRemarktoChangeIndetails();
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
                if (ibusPermitChangeRequest.idoBase.is_remark_to_be_in_letter == MasterConstants.YesConst && ibusPermitChangeRequest.ilstbusPermitApplicationRecommendationRemark.Any(x => x.idoBase.is_checked == MasterConstants.YesConst))
                {
                    List<busPermitApplicationRecommendationRemark> lstbusPermitApplicationRecommendationRemark = ibusPermitChangeRequest.ilstbusPermitApplicationRecommendationRemark.Where(x => x.idoBase.is_checked == MasterConstants.YesConst).ToList();
                    if (lstbusPermitApplicationRecommendationRemark != null && lstbusPermitApplicationRecommendationRemark.Count > 0)
                    {
                        if (ibusPermitChangeRequest.idoBase.letter_remarks != null)
                        {
                            ibusPermitChangeRequest.idoBase.letter_remarks = null;
                        }
                        foreach (var obj in lstbusPermitApplicationRecommendationRemark)
                        {
                            if (obj.idoBase.remark_value != PermitApplicationConstants.PermitApplication.other_remark_type)
                            {
                                ibusPermitChangeRequest.idoBase.letter_remarks += (!string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.letter_remarks) ? "," : "") + obj.idoBase.remark_description;
                                //ibusPermitApplication.idoBase.letter_remarks = obj.idoBase.remark_description;
                            }
                            else
                            {
                                ibusPermitChangeRequest.idoBase.letter_remarks += (!string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.letter_remarks) ? "," : "") + obj.idoBase.other_remarks;
                                //ibusPermitApplication.idoBase.letter_remarks = obj.idoBase.other_remarks;
                            }

                            blPermitApplicationRecommendationRemark lblPermitApplicationRecommendationRemark = new blPermitApplicationRecommendationRemark(obj);
                            obj.idoBase.is_remarks_on_change_in_details = "Y";
                            obj.idoBase.permit_change_request_id = ibusPermitChangeRequest.idoBase.permit_change_request_id;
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

        private busPermitApplication LoadPermitApplicationDetail()
        {
            busPermitApplication lbusPermitApplication = new busPermitApplication();

            try
            {
                lbusPermitApplication.idoBase.permit_application_id = ibusPermitChangeRequest.idoBase.permit_application_id;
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


        public void LoadRemarksForChangeInDetails()
        {
            List<cdoPermitApplicationRecommendationRemark> lscdoPermitApplicationRecommendationRemark = new List<cdoPermitApplicationRecommendationRemark>();
            try
            {
                string query = "select * from APP_PERMIT_APPLICATION_RECOMMENDATION_REMARK with(nolock) where IS_REMARKS_ON_CHANGE_IN_DETAILS ='Y'and PERMIT_APPLICATION_RECOMMENDATION_ID in(select PERMIT_APPLICATION_RECOMMENDATION_ID from APP_PERMIT_APPLICATION_RECOMMENDATION with(nolock)where PERMIT_APPLICATION_ID = @PERMIT_APPLICATION_ID) ";

                lscdoPermitApplicationRecommendationRemark = dlBase.Select<cdoPermitApplicationRecommendationRemark>(query, new string[] { "@PERMIT_APPLICATION_ID" }, new object[] { ibusPermitChangeRequest.idoBase.permit_application_id }).ToList();


                if (lscdoPermitApplicationRecommendationRemark != null && lscdoPermitApplicationRecommendationRemark.Count > 0)
                {
                    foreach (var obj in lscdoPermitApplicationRecommendationRemark)
                    {
                        busPermitApplicationRecommendationRemark lbusPermitApplicationRecommendationRemark = new busPermitApplicationRecommendationRemark();
                        lbusPermitApplicationRecommendationRemark.idoBase = obj;

                        ibusPermitChangeRequest.ilstbusPermitApplicationRecommendationRemark.Add(lbusPermitApplicationRecommendationRemark);
                    }
                }
                else
                {
                    string querys = "select * from APP_PERMIT_APPLICATION_RECOMMENDATION_REMARK with(nolock) where IS_REMARKS_ON_CHANGE_IN_DETAILS ='Y' and PERMIT_CHANGE_REQUEST_ID =@PERMIT_CHANGE_REQUEST_ID";

                    lscdoPermitApplicationRecommendationRemark = dlBase.Select<cdoPermitApplicationRecommendationRemark>(querys, new string[] { "@PERMIT_CHANGE_REQUEST_ID" }, new object[] { ibusPermitChangeRequest.idoBase.permit_change_request_id }).ToList();
                    if (lscdoPermitApplicationRecommendationRemark != null && lscdoPermitApplicationRecommendationRemark.Count > 0)
                    {
                        foreach (var obj in lscdoPermitApplicationRecommendationRemark)
                        {
                            busPermitApplicationRecommendationRemark lbusPermitApplicationRecommendationRemark = new busPermitApplicationRecommendationRemark();
                            lbusPermitApplicationRecommendationRemark.idoBase = obj;

                            ibusPermitChangeRequest.ilstbusPermitApplicationRecommendationRemark.Add(lbusPermitApplicationRecommendationRemark);
                        }
                    }
                }



                if (ibusPermitChangeRequest.ilstbusPermitApplicationRecommendationRemark == null || ibusPermitChangeRequest.ilstbusPermitApplicationRecommendationRemark.Count == 0)
                {
                    entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.remark_id);
                    if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                    {
                        if (ibusPermitChangeRequest.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.work_permit_category)
                        {
                            entConfigValue lentConfigValue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == PermitApplicationConstants.PermitApplication.investor_new_remark_type).FirstOrDefault();
                            lentconfigValueList.IlistConfigValue.Remove(lentConfigValue);
                        }
                        foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                        {
                            busPermitApplicationRecommendationRemark lbusPermitApplicationRecommendationRemark = new busPermitApplicationRecommendationRemark();
                            lbusPermitApplicationRecommendationRemark.idoBase.remark_value = lentConfigValue.ConfigConstant;
                            lbusPermitApplicationRecommendationRemark.idoBase.remark_description = lentConfigValue.ConfigConstDescription;
                            lbusPermitApplicationRecommendationRemark.idoBase.is_checked = MasterConstants.NoConst;
                            if (ibusPermitChangeRequest.ilstbusPermitApplicationRecommendationRemark == null)
                            {
                                ibusPermitChangeRequest.ilstbusPermitApplicationRecommendationRemark = new List<busPermitApplicationRecommendationRemark>();
                            }
                            ibusPermitChangeRequest.ilstbusPermitApplicationRecommendationRemark.Add(lbusPermitApplicationRecommendationRemark);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public override busBase AfterSave()
        {
            SetPermitApplicationNo();
            return base.AfterSave();
        }
        public void SavePermitChangeRequest()
        {
            try
            {
                if (ValidatePermitChangeRequest())
                {
                    SetChangeRequestNo();
                    SaveInternal();
                    UpdatePermit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void UpdateApplicationStatus(busPermit abusPermit)
        {
            try
            {
                if (ibusPermitChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_APPLIED)
                {
                    busPermitApplication lbusPermitApplication = new busPermitApplication();
                    lbusPermitApplication.idoBase.permit_application_id = abusPermit.idoBase.permit_application_id;

                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                    lblPermitApplication.Open();
                    lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();

                    if (lbusPermitApplication.idoBase.status_value == PermitApplicationConstants.PermitApplication.rejected_status_value
                        && abusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit
                        )
                    {
                        lbusPermitApplication.idoBase.status_value = PermitApplicationConstants.PermitApplication.approved_status_value;
                        lbusPermitApplication.idoBase.external_status_value = PermitApplicationConstants.PermitApplication.approved_status_value;
                        lbusPermitApplication.idoBase.current_action_value = PermitApplicationConstants.PermitApplication.issuance_of_permit_action_value;
                        lbusPermitApplication.idoBase.recommendation_value = PermitApplicationConstants.PermitApplication.approved_recommendation_value;
                        lbusPermitApplication.idoBase.start_date = abusPermit.idoBase.valid_from_date;
                        lbusPermitApplication.idoBase.end_date = abusPermit.idoBase.valid_to_date;
                        lbusPermitApplication.idoBase.permit_number = abusPermit.idoBase.permit_number;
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
            if (ibusPermitChangeRequest != null && ibusPermitChangeRequest.idoBase != null &&
                string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.permit_change_request_no))
            {
                List<cdoPermitChangeRequest> lstcdoPermitChangeRequest = GetPermitChangeRequestByPermitId(ibusPermitChangeRequest.idoBase.permit_id);
                if (lstcdoPermitChangeRequest != null && lstcdoPermitChangeRequest.Count > 0)
                {
                    int count = lstcdoPermitChangeRequest.Count + 1;
                    if (count.ToString().Length == 1)
                    {
                        ibusPermitChangeRequest.idoBase.permit_change_request_no = "0" + count.ToString();
                        return;
                    }
                    ibusPermitChangeRequest.idoBase.permit_change_request_no = count.ToString();
                }
                else
                {
                    ibusPermitChangeRequest.idoBase.permit_change_request_no = "01";
                }
            }
        }

        private bool ValidatePermitChangeRequest()
        {
            if (ibusPermitChangeRequest.errorMsgList == null)
                ibusPermitChangeRequest.errorMsgList = new List<uMessage>();

            if (ValidatePermitChangeRequestMandatoryFields() && !CheckChangeRequestAlreadyExists())
            {
                if (CheckDataModificationIsDoneOrNot())
                {
                    ValidateLoggedUserIsValid();
                }
                ValidateAppealForPermitModification();
                ValidateApplicantPermitISRejected();
            }

            if (ibusPermitChangeRequest.errorMsgList != null && ibusPermitChangeRequest.errorMsgList.Count == 0)
                return true;

            return false;
        }


        private List<busPermit> GetPermitListBasedonPermitApplicationID(long PermitApplicationID)
        {
            List<busPermit> lstpermit = new List<busPermit>();
            try
            {

                lstpermit = dlBase.Select<busPermit>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { PermitApplicationID }).ToList();

                if (lstpermit != null)
                    return lstpermit;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstpermit;
        }


        private void ValidateApplicantPermitISRejected()
        {
            try
            {
                if (ibusPermitChangeRequest.idoBase.permit_application_id > 0)
                {
                    cdoPermit lcdoPermit = blPermit.GetCdoPermitById(ibusPermitChangeRequest.idoBase.permit_id);
                    if (lcdoPermit != null)
                    {
                        if (lcdoPermit.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value)
                        {
                            List<busPermit> lstpermit = GetPermitListBasedonPermitApplicationID(ibusPermitChangeRequest.idoBase.permit_application_id);

                            if (lstpermit != null && lstpermit.Count > 0)
                            {
                                busPermit lbuspermit = lstpermit.Where(x => x.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value && (x.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit || x.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit)).FirstOrDefault();

                                if (lbuspermit != null)
                                {
                                    entStringData lentStringData = new srvAdminServiceUtility().Getmessagebasedonmessagenumber(3551, false);
                                    string message = lentStringData.Data;
                                    ibusPermitChangeRequest.AddErrorMsg(message, lbuspermit.idoBase.ibms_permit_ref_no);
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
                ibusPermitChangeRequest.AddErrorMsg("The logged-in user is not authorized to create or update a permit change request.");
            }
        }

        private bool CheckLoggedUserIsValid()
        {
            try
            {
                string userLoginId = DBInfo.iDBInfo.iUserInfo.userLoginID;
                string currentStatus = ibusPermitChangeRequest.idoBase.permit_status_value;
                string previousStatus = GetPermitStatusForValidation();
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

        private string GetPermitStatusForValidation()
        {
            if (CheckNativeBusIsNull())
                return string.Empty;

            try
            {
                cdoPermit lcdoPermit = JsonUtility.DeserializeObject<cdoPermit>(ibusPermitChangeRequest.idoBase.previous_permit);
                if (lcdoPermit != null)
                    return lcdoPermit.permit_status_value;
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }

            cdoPermit llcdoPermit = blPermit.GetCdoPermitById(ibusPermitChangeRequest.idoBase.permit_id);
            if (llcdoPermit != null)
                return llcdoPermit.permit_status_value;

            return string.Empty;
        }

        private bool CheckDataModificationIsDoneOrNot()
        {
            cdoPermit lcdoPermit = blPermit.GetCdoPermitById(ibusPermitChangeRequest.idoBase.permit_id);
            if (lcdoPermit != null && lcdoPermit.permit_id > 0)
            {
                if (!CheckPermitIsChanged(lcdoPermit))
                {
                    ibusPermitChangeRequest.AddErrorMsg("Please update any permit details to initiate a change request.");
                    return false;
                }
                //newly added....s
                if (ibusPermitChangeRequest.idoBase.valid_to_date > ibusPermitChangeRequest.idoBase.passport_expiry_date)
                {
                    ibusPermitChangeRequest.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = string.Format(AdminWrapper.GetMessageBasedOnMessageNo(6002), ibusPermitChangeRequest.idoBase.passport_expiry_date.Value.ToString("dd/MMM/yyyy")) });
                    return false;
                }
            }
            return true;
        }

        private bool CheckPermitIsChanged(cdoPermit lcdoPermit)
        {
            if (lcdoPermit == null)
                return false;

            if (string.Equals(ibusPermitChangeRequest.idoBase.first_name, lcdoPermit.first_name) &&
                string.Equals(ibusPermitChangeRequest.idoBase.last_name, lcdoPermit.last_name) &&
                string.Equals(ibusPermitChangeRequest.idoBase.date_of_birth, lcdoPermit.date_of_birth) &&
                string.Equals(ibusPermitChangeRequest.idoBase.passport_no, lcdoPermit.passport_no) &&
                string.Equals(ibusPermitChangeRequest.idoBase.nationality_value, lcdoPermit.nationality_value) &&
                string.Equals(ibusPermitChangeRequest.idoBase.valid_from_date, lcdoPermit.valid_from_date) &&
                string.Equals(ibusPermitChangeRequest.idoBase.valid_to_date, lcdoPermit.valid_to_date) &&
                string.Equals(ibusPermitChangeRequest.idoBase.permit_status_value, lcdoPermit.permit_status_value) &&
                string.Equals(ibusPermitChangeRequest.idoBase.employed_as, lcdoPermit.employed_as) &&
                string.Equals(ibusPermitChangeRequest.idoBase.organization, lcdoPermit.organization) &&
                string.Equals(ibusPermitChangeRequest.idoBase.is_remark_to_be_in_letter, lcdoPermit.is_remark_to_be_in_letter) &&
                string.Equals(ibusPermitChangeRequest.idoBase.gender_value, lcdoPermit.GENDER_VALUE) &&
                string.Equals(ibusPermitChangeRequest.idoBase.passport_expiry_date, lcdoPermit.passport_expiry_date))
            {
                return false;
            }
            return true;
        }

        private bool CheckChangeRequestAlreadyExists()
        {
            cdoPermitChangeRequest lcdoPermitChangeRequest = dlBase.Select<cdoPermitChangeRequest>(new string[] { "PERMIT_CHANGE_REQUEST_ID", "PERMIT_ID", "REQUEST_STATUS_VALUE" },
                new string[] { "!=", "=", "=" }, new object[] {ibusPermitChangeRequest.idoBase.permit_change_request_id,
                ibusPermitChangeRequest.idoBase.permit_id,PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_PENDING}).OrderByDescending(x => x.permit_change_request_id).FirstOrDefault();

            if (lcdoPermitChangeRequest != null)
            {
                ibusPermitChangeRequest.AddErrorMsg("Change Request already exists for current Permit.");
                return true;
            }
            return false;
        }

        private bool ValidatePermitChangeRequestMandatoryFields()
        {
            if (ibusPermitChangeRequest.errorMsgList == null)
                ibusPermitChangeRequest.errorMsgList = new List<uMessage>();
            string mandatory = "{0} is mandatory.";

            if (string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.comments))
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Comments");
            if (string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.request_status_value))
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Request status");
            if (ibusPermitChangeRequest.idoBase.permit_id <= 0)
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Permit Id");
            if (string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.first_name))
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "First Name");
            if (string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.last_name))
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Last Name");
            if (ibusPermitChangeRequest.idoBase.date_of_birth == null)
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Date of birth");
            if (string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.passport_no))
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Passport No");
            if (string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.nationality_value))
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Nationality");
            if (ibusPermitChangeRequest.idoBase.valid_from_date == null)
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Valid From Date");
            if (ibusPermitChangeRequest.idoBase.valid_to_date == null)
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Valid To Date");
            if (string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.permit_status_value))
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Permit Status Value");
            if (string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.gender_value))
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Gender Value");
            if(string.IsNullOrWhiteSpace(ibusPermitChangeRequest.idoBase.passport_expiry_date.ToString()))
                ibusPermitChangeRequest.AddErrorMsg(mandatory, "Passport Expiry Date");

            if (ibusPermitChangeRequest.errorMsgList != null && ibusPermitChangeRequest.errorMsgList.Count == 0)
                return true;

            return false;
        }

        private bool CheckNativeBusIsNull()
        {
            if (ibusPermitChangeRequest == null || ibusPermitChangeRequest.idoBase == null)
                return true;

            return false;
        }
        private bool CheckPrimaryKeyIsZero()
        {
            if (CheckNativeBusIsNull() || ibusPermitChangeRequest.idoBase.permit_change_request_id <= 0)
                return true;

            return false;
        }

        internal List<cdoPermitChangeRequest> GetPermitChangeRequestByPermitId(long permit_id)
        {
            return dlBase.Select<cdoPermitChangeRequest>(new string[] { "permit_id" }, new string[] { "=" },
                new object[] { permit_id }).ToList();
        }
        private void SetPermitDetailIntoChangeRequest()
        {
            cdoPermit lcdoPermit = blPermit.GetCdoPermitById(ibusPermitChangeRequest.idoBase.permit_id);
            if (lcdoPermit != null)
            {
                ibusPermitChangeRequest.idoBase.permit_id = lcdoPermit.permit_id;
                ibusPermitChangeRequest.idoBase.permit_application_id = lcdoPermit.permit_application_id;
                ibusPermitChangeRequest.idoBase.passport_no = lcdoPermit.passport_no;
                ibusPermitChangeRequest.idoBase.nationality_value = lcdoPermit.nationality_value;
                ibusPermitChangeRequest.idoBase.issued_date = lcdoPermit.issued_date;
                ibusPermitChangeRequest.idoBase.valid_from_date = lcdoPermit.valid_from_date;
                ibusPermitChangeRequest.idoBase.valid_to_date = lcdoPermit.valid_to_date;
                ibusPermitChangeRequest.idoBase.permit_category_value = lcdoPermit.permit_category_value;
                ibusPermitChangeRequest.idoBase.permit_type_value = lcdoPermit.permit_type_value;
                ibusPermitChangeRequest.idoBase.permit_status_value = lcdoPermit.permit_status_value;
                ibusPermitChangeRequest.idoBase.ibms_permit_ref_no = lcdoPermit.ibms_permit_ref_no;
                ibusPermitChangeRequest.idoBase.passport_expiry_date = lcdoPermit.passport_expiry_date;
                ibusPermitChangeRequest.idoBase.first_name = lcdoPermit.first_name;
                ibusPermitChangeRequest.idoBase.last_name = lcdoPermit.last_name;
                ibusPermitChangeRequest.idoBase.date_of_birth = lcdoPermit.date_of_birth;
                ibusPermitChangeRequest.idoBase.gender_value = lcdoPermit.GENDER_VALUE;
                ibusPermitChangeRequest.idoBase.application_type_value = lcdoPermit.application_type_value;
                ibusPermitChangeRequest.idoBase.permit_category = lcdoPermit.permit_category;
                ibusPermitChangeRequest.idoBase.applicant_type_value = lcdoPermit.applicant_type_value;
                ibusPermitChangeRequest.idoBase.permit_number = lcdoPermit.permit_number;
                ibusPermitChangeRequest.idoBase.source_primary_id = lcdoPermit.source_primary_id;
                ibusPermitChangeRequest.idoBase.permit_id = lcdoPermit.permit_id;
                ibusPermitChangeRequest.idoBase.organization = lcdoPermit.organization;
                ibusPermitChangeRequest.idoBase.employed_as = lcdoPermit.employed_as;
                ibusPermitChangeRequest.idoBase.natioanlity_description = lcdoPermit.natioanlity_description;
                ibusPermitChangeRequest.idoBase.permit_status_description = lcdoPermit.permit_status_description;
                ibusPermitChangeRequest.idoBase.permit_category_description = lcdoPermit.permit_category_description;
                ibusPermitChangeRequest.idoBase.permit_type_description = lcdoPermit.permit_type_description;
                ibusPermitChangeRequest.idoBase.is_status_updated = lcdoPermit.is_status_updated;
                ibusPermitChangeRequest.idoBase.no_of_days_valid = lcdoPermit.no_of_days_valid;
                ibusPermitChangeRequest.idoBase.is_remark_to_be_in_letter = lcdoPermit.is_remark_to_be_in_letter;
                ibusPermitChangeRequest.idoBase.letter_remarks = lcdoPermit.letter_remarks;

                ibusPermitChangeRequest.idoBase.previous_permit = JsonUtility.SerializeObject(lcdoPermit);
            }
        }

        private void UpdatePermit()
        {
            if (CheckPrimaryKeyIsZero())
                return;

            if (ibusPermitChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_APPLIED)
            {
                cdoPermit lcdoPermit = blPermit.GetCdoPermitById(ibusPermitChangeRequest.idoBase.permit_id);
                if (lcdoPermit != null)
                {
                    busPermit lbusPermit = new busPermit();
                    lbusPermit.idoBase = lcdoPermit;
                    lbusPermit.idoBase.first_name = ibusPermitChangeRequest.idoBase.first_name;
                    lbusPermit.idoBase.last_name = ibusPermitChangeRequest.idoBase.last_name;
                    lbusPermit.idoBase.date_of_birth = ibusPermitChangeRequest.idoBase.date_of_birth;
                    lbusPermit.idoBase.passport_no = ibusPermitChangeRequest.idoBase.passport_no;
                    lbusPermit.idoBase.nationality_value = ibusPermitChangeRequest.idoBase.nationality_value;
                    lbusPermit.idoBase.valid_from_date = ibusPermitChangeRequest.idoBase.valid_from_date;
                    lbusPermit.idoBase.valid_to_date = ibusPermitChangeRequest.idoBase.valid_to_date;
                    lbusPermit.idoBase.permit_status_value = ibusPermitChangeRequest.idoBase.permit_status_value;
                    lbusPermit.idoBase.no_of_days_valid = ibusPermitChangeRequest.idoBase.no_of_days_valid;
                    lbusPermit.idoBase.is_status_updated = PermitApplicationConstants.Permit.Permit_Change_Request.Y;
                    lbusPermit.idoBase.employed_as = ibusPermitChangeRequest.idoBase.employed_as;
                    lbusPermit.idoBase.organization = ibusPermitChangeRequest.idoBase.organization;
                    lbusPermit.idoBase.permit_number = ibusPermitChangeRequest.idoBase.permit_number;
                    lbusPermit.idoBase.is_remark_to_be_in_letter = ibusPermitChangeRequest.idoBase.is_remark_to_be_in_letter;
                    lbusPermit.idoBase.letter_remarks = ibusPermitChangeRequest.idoBase.letter_remarks;
                    lbusPermit.idoBase.issued_date = DateTime.Now;
                    lbusPermit.idoBase.GENDER_VALUE = ibusPermitChangeRequest.idoBase.gender_value;
                    lbusPermit.idoBase.passport_expiry_date = ibusPermitChangeRequest.idoBase.passport_expiry_date;

                    new blPermit(lbusPermit).SavePermit();



                    UpdateDependentPermitStatus(lbusPermit);

                    UpdateApplicationStatus(lbusPermit);

                    SendMailNotification(lbusPermit);
                }
            }
        }

        private void UpdateDependentPermitStatus(busPermit abusPermit)
        {
            try
            {
                if (abusPermit != null)
                {
                    List<busPermit> lstdependentpermit = GetDependentPermitList(abusPermit.idoBase.permit_application_id);

                    if (abusPermit.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value && (abusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit || abusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit))
                    {
                        busPermitApplication lbusPermitApplication = new busPermitApplication();
                        lbusPermitApplication = LoadPermitApplicationDetail();
                        blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);

                        if (lstdependentpermit != null && lstdependentpermit.Count > 0)
                        {
                            foreach (var dependentpermit in lstdependentpermit)
                            {
                                dependentpermit.idoBase.is_status_updated = PermitApplicationConstants.Permit.Permit_Change_Request.Y;

                                dependentpermit.idoBase.permit_status_value = ibusPermitChangeRequest.idoBase.permit_status_value;

                                new blPermit(dependentpermit).SavePermit();
                            }
                        }
                    }

                    else if (abusPermit.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value && lstdependentpermit.Count > 0 && abusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                    {
                        DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAllPermitApplicantDependentDetails", new string[] { "@PERMIT_APPLICATION_ID" }, new object[] { abusPermit.idoBase.permit_application_id });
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
                            DateTime permitValidityTo = ibusPermitChangeRequest.idoBase.valid_to_date.Value;
                            DateTime permitValidityFrom = ibusPermitChangeRequest.idoBase.valid_from_date.Value;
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
                            new blPermit(dependentpermit).SavePermit();
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private void SetPermitApplicationNo()
        {
            if (ibusPermitChangeRequest.idoBase.permit_application_id <= 0)
                return;

            cdoPermitApplication lcdoPermitApplication = blPermitApplication.GetPermitApplicationById(ibusPermitChangeRequest.idoBase.permit_application_id);
            if (lcdoPermitApplication != null)
            {
                ibusPermitChangeRequest.idoBase.permit_application_no = lcdoPermitApplication.permit_application_no;
                ibusPermitChangeRequest.idoBase.permit_application_status = lcdoPermitApplication.status_description;
                ibusPermitChangeRequest.idoBase.permit_application_status_value = lcdoPermitApplication.status_value;
            }
        }
        private void ValidateAppealForPermitModification()
        {
            if (CheckAppealExistsForPermitApplication())
            {
                ibusPermitChangeRequest.AddErrorMsg("While the appeal is in progress, we can't modify the rejected permit.");
            }
        }
        private bool CheckAppealExistsForPermitApplication()
        {
            cdoPermitApplication lcdoPermitApplication = blPermitApplication.GetPermitApplicationByColumnNameAndValue("original_application_id",
                ibusPermitChangeRequest.idoBase.permit_application_id);
            if (lcdoPermitApplication != null && lcdoPermitApplication.status_value != PermitApplicationConstants.PermitApplication.application_Cancelled_status_value)
            {
                return true;
            }
            return false;
        }

        private void SendMailNotification(busPermit lbusPermit)
        {
            try
            {
                ibusPermitChangeRequest.userInfo = DBInfo.iDBInfo.iUserInfo;
                if (ibusPermitChangeRequest.idoBase.request_status_value == PermitApplicationConstants.Permit.Permit_Change_Request.PERMIT_CHANGE_REQUEST_APPLIED)
                {
                    SendMailNotificationToIndividual(ibusPermitChangeRequest.userInfo, lbusPermit);
                }
            }
            catch (Exception)
            {

                throw;
            }

        }


        private void SendMailNotificationToIndividual(UserInfo iUserInfo, busPermit abusPermit)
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
                    else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Study_permit_category)
                    {
                        blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                        lblStudyPermitApplication.OpenStudyPermitApplication();
                    }
                    else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.resident_permit_category)
                    {
                        blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
                        lblResidentPermitApplication.OpenResidentPermitApplication();
                    }
                    else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Investor_permit_category)
                    {
                        lblPermitApplication.LoadInvesterPermitApplicationPrimaryApplicantDetails();
                    }
                    else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.work_permit_category)
                    {
                        lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();
                    }

                    if (iPreviousStatusValue != ibusPermitChangeRequest.idoBase.permit_status_value)
                    {
                        if (abusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                        {
                            if (abusPermit.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
                            {
                                lbytes = lblPermitApplication.PrintPermitLetterForVisitorsVisa(true, lbusPermitApplication.idoBase.permit_application_id);
                            }
                            else if (abusPermit.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Study_permit_category)
                            {
                                lbytes = lblPermitApplication.PrintPermitLetterForStudyPermit(true, lbusPermitApplication.idoBase.permit_application_id);
                            }
                            else
                            {
                                lbytes = lblPermitApplication.PrintPermitLetter(true, lbusPermitApplication.idoBase.permit_application_id);
                            }

                            string file_path = string.Empty;
                            if (lbytes != null)
                            {
                                file_path = lblPermitApplication.SavePDFandReturnSavedFilePath(lbytes, "PermitLetter", lbusPermitApplication.idoBase.permit_application_no);
                            }
                            SendApprovedMail(iUserInfo, lbusPermitApplication, file_path, abusPermit.idoBase.ibms_permit_ref_no);
                        }
                        else if (abusPermit.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit)
                        {
                            if (abusPermit.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
                            {
                                lbytes = lblPermitApplication.PrintRejectionVisitorsVisa(true, lbusPermitApplication.idoBase.permit_application_id);
                            }
                            else if (abusPermit.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Study_permit_category)
                            {
                                lbytes = lblPermitApplication.PrintRejectionStudyPermit(true, lbusPermitApplication.idoBase.permit_application_id);
                            }
                            else
                            {
                                lbytes = lblPermitApplication.PrintRejectionLetter(true, lbusPermitApplication.idoBase.permit_application_id);
                            }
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
                        if (abusPermit.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
                        {
                            lbytes = lblPermitApplication.PrintPermitLetterForVisitorsVisa(true, lbusPermitApplication.idoBase.permit_application_id);
                        }
                        else if (abusPermit.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Study_permit_category)
                        {
                            lbytes = lblPermitApplication.PrintPermitLetterForStudyPermit(true, lbusPermitApplication.idoBase.permit_application_id);
                        }
                        else
                        {
                            lbytes = lblPermitApplication.PrintPermitLetter(true, lbusPermitApplication.idoBase.permit_application_id);
                        }

                        string file_path = string.Empty;
                        if (lbytes != null)
                        {
                            file_path = lblPermitApplication.SavePDFandReturnSavedFilePath(lbytes, "PermitLetter", lbusPermitApplication.idoBase.permit_application_no);
                        }

                        SendPermitChangeddMail(iUserInfo, lbusPermitApplication, file_path, abusPermit.idoBase.ibms_permit_ref_no);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SendPermitChangeddMail(UserInfo iUserInfo, busPermitApplication abusPermitApplication, string file_path, string IBMS_Permit_no)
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

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.RevisedPermitMail, iUserInfo, atteachment_paths, cc_email_id);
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
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.ChangeofDecisionCancelled, iUserInfo, atteachment_paths, cc_email_id);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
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

                if (abusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Study_permit_category)
                {
                    string to_email_id2 = string.Empty, to_email_id3 = string.Empty, to_email_id4 = string.Empty;

                    to_email_id2 = abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.email_id;
                    to_email_id3 = abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.institution_or_school_email_id;
                    to_email_id4 = abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.sponsor_email_id;


                    AddDelimiter(ref to_email_id, to_email_id2);
                    AddDelimiter(ref to_email_id, to_email_id3);
                    AddDelimiter(ref to_email_id, to_email_id4);
                }


                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.ChangeofDecisionRejection, iUserInfo, atteachment_paths, cc_email_id);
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

                if (abusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Study_permit_category)
                {
                    string to_email_id2 = string.Empty, to_email_id3 = string.Empty, to_email_id4 = string.Empty;

                    to_email_id2 = abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.email_id;
                    to_email_id3 = abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.institution_or_school_email_id;
                    to_email_id4 = abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase.sponsor_email_id;


                    AddDelimiter(ref to_email_id, to_email_id2);
                    AddDelimiter(ref to_email_id, to_email_id3);
                    AddDelimiter(ref to_email_id, to_email_id4);
                }

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.ChangeofDecisionApprovalMail, iUserInfo, atteachment_paths, cc_email_id);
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








        private void SendNotificationToEmployerOrAgent(UserInfo iUserInfo, busPermitApplication abusPermitApplication, busPermitApplicationRecommendation abusPermitApplicationRecommendation)
        {
            try
            {
                blPermitApplication lblPermitApplication = new blPermitApplication(abusPermitApplication);

                if (abusPermitApplicationRecommendation != null && abusPermitApplication.idoBase != null && !string.IsNullOrWhiteSpace(abusPermitApplication.idoBase.recommendation_value))
                {
                    string position_name = string.Empty;
                    cdoWorkPermitApplicationPrimaryApplicantPositionDetail lcdoWorkPermitApplicationPrimaryApplicantPositionDetail = dlBase.Select<cdoWorkPermitApplicationPrimaryApplicantPositionDetail>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id }).FirstOrDefault();
                    if (lcdoWorkPermitApplicationPrimaryApplicantPositionDetail != null)
                    {
                        position_name = lcdoWorkPermitApplicationPrimaryApplicantPositionDetail.position_name;
                    }
                    if (abusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.approved_recommendation_value)
                    {
                        byte[] lbytes = lblPermitApplication.PrintPermitLetter(true, abusPermitApplication.idoBase.permit_application_id);
                        string file_path = string.Empty;
                        if (lbytes != null)
                        {
                            file_path = lblPermitApplication.SavePDFandReturnSavedFilePath(lbytes, "PermitLetter", abusPermitApplication.idoBase.permit_application_no);
                        }
                        SendApprovedMailToEmployerOrAgentPrimaryContact(iUserInfo, abusPermitApplication, file_path, position_name);
                        //SendApprovedMailToPrimaryApplicant(iUserInfo, abusPermitApplication, abusPermitApplicationRecommendation, file_path, position_name);
                    }
                    else if (abusPermitApplicationRecommendation.idoBase.recommendation_value == PermitApplicationConstants.PermitApplication.rejected_recommendation_value)
                    {
                        byte[] lbytes = lblPermitApplication.PrintRejectionLetter(true, abusPermitApplication.idoBase.permit_application_id);
                        string file_path = string.Empty;
                        if (lbytes != null)
                        {
                            file_path = lblPermitApplication.SavePDFandReturnSavedFilePath(lbytes, "RejectionLetter", abusPermitApplication.idoBase.permit_application_no);
                        }
                        SendRejectedMailToEmployerOrAgentPrimaryContact(iUserInfo, abusPermitApplication, abusPermitApplicationRecommendation, file_path, position_name);
                        //SendRejectedMailToPrimaryApplicant(iUserInfo, abusPermitApplication, abusPermitApplicationRecommendation, file_path, position_name);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }


        private void SendApprovedMailToEmployerOrAgentPrimaryContact(UserInfo aUserInfo,
            busPermitApplication abusPermitApplication, string file_path, string position_name)
        {
            try
            {
                List<string> paramerters = GetParametersForApprovedMailToEmployerOrAgentPrimaryContact(abusPermitApplication, position_name);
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
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.ApprovedMailToEmployerOrAgentPrimaryContact, aUserInfo, atteachment_paths, cc_email_id);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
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


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return parammeters;
        }




        private List<string> GetParametersForApprovedMailToEmployerOrAgentPrimaryContact(busPermitApplication abusPermitApplication, string position_name)
        {
            List<string> parammeters = new List<string>();
            try
            {
                parammeters.Add(abusPermitApplication.idoBase.permit_type_description);
                parammeters.Add(abusPermitApplication.idoBase.permit_number);
                parammeters.Add(abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.surname);
                parammeters.Add(position_name);// ApplicantDesignation
                parammeters.Add(abusPermitApplication.idoBase.end_date.Value.ToString("dd/MM/yyyy"));
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return parammeters;
        }


        private void SendRejectedMailToEmployerOrAgentPrimaryContact(UserInfo aUserInfo, busPermitApplication abusPermitApplication, busPermitApplicationRecommendation abusPermitApplicationRecommendation, string file_path, string position_name)
        {
            try
            {
                List<string> paramerters = GetParametersForRejectedMailToEmployerOrAgentPrimaryContact(abusPermitApplication, position_name, abusPermitApplicationRecommendation);
                string to_email_id = string.Empty;
                string cc_email_id = string.Empty;
                List<string> atteachment_paths = null;
                if (!string.IsNullOrWhiteSpace(file_path))
                {
                    atteachment_paths = new List<string>();
                    atteachment_paths.Add(file_path);
                }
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
                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_email_id, paramerters, EmailTemplatesConstants.RejectedMailToEmployerOrAgentPrimaryContact, aUserInfo, atteachment_paths, cc_email_id);
                //InsertPermitApplicaitonEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusPermitApplication);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        private List<string> GetParametersForRejectedMailToEmployerOrAgentPrimaryContact(busPermitApplication abusPermitApplication, string position_name, busPermitApplicationRecommendation abusPermitApplicationRecommendation)
        {
            List<string> parammeters = new List<string>();
            try
            {
                parammeters.Add(abusPermitApplication.idoBase.permit_type_description);
                parammeters.Add(abusPermitApplication.idoBase.permit_application_no);
                parammeters.Add(abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.surname);
                parammeters.Add(position_name);// ApplicantDesignation
                if (abusPermitApplication.idoBase.end_date != null)
                {
                    parammeters.Add(abusPermitApplication.idoBase.end_date.Value.ToString("dd/MM/yyyy"));
                }
                else
                {
                    parammeters.Add(string.Empty);
                }
                string reject_reason = string.Empty;
                if (abusPermitApplicationRecommendation != null && abusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason != null && abusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason.Count > 0)
                {
                    int count = 0;
                    foreach (busPermitApplicationRecommendationRejectReason lbusPermitApplicationRecommendationRejectReason in abusPermitApplicationRecommendation.ilstbusPermitApplicationRecommendationRejectReason)
                    {
                        string reject_reason_single = string.Empty;
                        if (lbusPermitApplicationRecommendationRejectReason.idoBase.is_checked == MasterConstants.YesConst)
                        {
                            if (lbusPermitApplicationRecommendationRejectReason.idoBase.reason_value != PermitApplicationConstants.PermitApplication.other_reject_reason_value && lbusPermitApplicationRecommendationRejectReason.idoBase.reason_value != PermitApplicationConstants.PermitApplication.section_reject_reason_value)
                            {
                                reject_reason_single = lbusPermitApplicationRecommendationRejectReason.idoBase.reason_description;
                            }
                            else if (lbusPermitApplicationRecommendationRejectReason.idoBase.reason_value == PermitApplicationConstants.PermitApplication.other_reject_reason_value)
                            {
                                reject_reason_single = lbusPermitApplicationRecommendationRejectReason.idoBase.other_reason;
                            }
                            else if (lbusPermitApplicationRecommendationRejectReason.idoBase.reason_value == PermitApplicationConstants.PermitApplication.section_reject_reason_value)
                            {
                                if (!string.IsNullOrWhiteSpace(lbusPermitApplicationRecommendationRejectReason.idoBase.reason_description) && lbusPermitApplicationRecommendationRejectReason.idoBase.reason_description.Contains("<span></span>"))
                                {
                                    // Replace first <span></span> with section_suffix_1
                                    string firstReplacement = ReplaceFirstOccurrence(lbusPermitApplicationRecommendationRejectReason.idoBase.reason_description, "<span></span>", lbusPermitApplicationRecommendationRejectReason.idoBase.section_suffix_1);

                                    // Replace second <span></span> with section_suffix_2
                                    reject_reason_single = ReplaceFirstOccurrence(firstReplacement, "<span></span>", lbusPermitApplicationRecommendationRejectReason.idoBase.section_suffix_2);
                                }
                            }
                            if (!string.IsNullOrWhiteSpace(reject_reason_single))
                            {
                                if (count == 0)
                                {
                                    reject_reason = reject_reason + reject_reason_single;
                                }
                                else
                                {
                                    reject_reason = reject_reason + "\r\n" + reject_reason_single;
                                }
                            }
                            count++;
                        }
                    }
                }
                parammeters.Add(reject_reason);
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

        public List<busPermit> GetDependentPermitListBasedonPrincipleApplicant(long PermitApplicationId)
        {
            List<busPermit> lstdependentpermit = new List<busPermit>();
            try
            {
                busPermit lbusPermit = new busPermit();
                busPermitApplication lbusPermitApplication = new busPermitApplication();
                lbusPermitApplication.idoBase.permit_application_id = PermitApplicationId;
                blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);
                lblPermitApplication.Open();
                PermitApplicationId = 0;
                if (!string.IsNullOrWhiteSpace(lbusPermitApplication.idoBase.principal_applicant_application_number))
                {
                    busPermitApplication llbusPermitApplication = dlBase.Select<busPermitApplication>(new string[] { "PERMIT_APPLICATION_NO" },
                             new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.principal_applicant_application_number }).FirstOrDefault();
                    if (llbusPermitApplication != null)
                    {
                        PermitApplicationId = llbusPermitApplication.idoBase.permit_application_id;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(lbusPermitApplication.idoBase.principal_applicant_permit_number))
                {
                    lbusPermit = dlBase.Select<busPermit>(new string[] { "IBMS_PERMIT_REF_NO" },
                        new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.principal_applicant_permit_number }).FirstOrDefault();
                    if (lbusPermit != null)
                    {
                        PermitApplicationId = lbusPermit.idoBase.permit_application_id;
                    }
                }


                if (PermitApplicationId > 0)
                {
                    lstdependentpermit = GetPermitListBasedonPermitApplicationID(PermitApplicationId);

                    lstdependentpermit = lstdependentpermit.Where(x => x.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value).ToList();

                    if (lstdependentpermit != null && lstdependentpermit.Count > 0)
                    {
                        return lstdependentpermit;
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstdependentpermit;
        }


        public List<busPermit> GetDependentPermitList(long PermitApplicationId)
        {
            List<busPermit> lstdependentpermit = new List<busPermit>();
            try
            {

                if (PermitApplicationId > 0)
                {
                    lstdependentpermit = GetPermitListBasedonPermitApplicationID(PermitApplicationId);

                    lstdependentpermit = lstdependentpermit.Where(x => x.idoBase.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_dependent_value).ToList();

                    if (lstdependentpermit != null && lstdependentpermit.Count > 0)
                    {
                        return lstdependentpermit;
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstdependentpermit;
        }

        public entStringData AlertPopupForPermitStatusChanged(string isPopupMessageShow)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (ibusPermitChangeRequest.idoBase.permit_id > 0)
                {

                    cdoPermit lcdoPermit = blPermit.GetCdoPermitById(ibusPermitChangeRequest.idoBase.permit_id);
                    if (lcdoPermit != null)
                    {
                        if (lcdoPermit.applicant_type_value == PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value)
                        {
                            if (isPopupMessageShow == MasterConstants.YesConst)
                            {
                                if (ibusPermitChangeRequest.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.ActiveStatusForpermit)
                                {
                                    List<busPermit> lstdependentpermit = GetDependentPermitList(lcdoPermit.permit_application_id);

                                    List<busPermit> lstdependentpermitbasedonprincipleapplican = GetDependentPermitListBasedonPrincipleApplicant(lcdoPermit.permit_application_id);
                                    if (lstdependentpermitbasedonprincipleapplican != null && lstdependentpermitbasedonprincipleapplican.Count > 0)
                                    {
                                        lstdependentpermit.AddRange(lstdependentpermitbasedonprincipleapplican);
                                    }

                                    if (lstdependentpermit != null && lstdependentpermit.Count > 0)
                                    {
                                        //Dependents are added to this Permit, hence those dependent's Permit Nos: {0} also are to be approved.
                                        entStringData lentstringdata = new srvAdminServiceUtility().Getmessagebasedonmessagenumber(3549, false);
                                        string message = lentstringdata.Data;

                                        List<string> dependentPermitNumbers = new List<string>();

                                        // Iterate over each dependent in lstdependentpermit
                                        foreach (var obj in lstdependentpermit)
                                        {
                                            string dependentPermitNumber = obj.idoBase.ibms_permit_ref_no;

                                            // Add the permit number to the list
                                            dependentPermitNumbers.Add(dependentPermitNumber);
                                        }

                                        // Join all the permit numbers into a single string
                                        string permitNumbersString = string.Join(", ", dependentPermitNumbers);

                                        lentstringdata.Data = string.Format(message, permitNumbersString);

                                        return lentstringdata;
                                    }



                                }
                            }

                            else if (ibusPermitChangeRequest.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.InActiveStatusForpermit ||
                                ibusPermitChangeRequest.idoBase.permit_status_value == PermitApplicationConstants.PermitApplication.RejectedStatusForpermit)
                            {
                                List<busPermit> lstdependentpermit = GetDependentPermitList(lcdoPermit.permit_application_id);

                                List<busPermit> lstdependentpermitbasedonprincipleapplican = GetDependentPermitListBasedonPrincipleApplicant(lcdoPermit.permit_application_id);
                                if (lstdependentpermitbasedonprincipleapplican != null && lstdependentpermitbasedonprincipleapplican.Count > 0)
                                {
                                    lstdependentpermit.AddRange(lstdependentpermitbasedonprincipleapplican);
                                }

                                if (lstdependentpermit != null && lstdependentpermit.Count > 0)
                                {
                                    entStringData lentstringdata = new srvAdminServiceUtility().Getmessagebasedonmessagenumber(3550, false);
                                    string message = lentstringdata.Data;

                                    List<string> dependentNames = new List<string>();

                                    // Iterate over each dependent in lstdependentpermit
                                    foreach (var obj in lstdependentpermit)
                                    {
                                        string dependentName = string.Concat(obj.idoBase.first_name, " ", obj.idoBase.last_name);

                                        // Add the permit number to the list
                                        dependentNames.Add(dependentName);
                                    }

                                    // Join all the permit numbers into a single string
                                    string dependentNamesString = string.Join(", ", dependentNames);

                                    lentstringdata.Data = string.Format(message, dependentNamesString);

                                    return lentstringdata;
                                    //Dependents are added to this Permit, hence Permits of those Dependent's namely {0}, {1} also will be rejected.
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
