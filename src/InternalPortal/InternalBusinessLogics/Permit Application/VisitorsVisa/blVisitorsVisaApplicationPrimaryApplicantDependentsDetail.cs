using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blVisitorsVisaApplicationPrimaryApplicantDependentsDetail : blBase
    {
        public blVisitorsVisaApplicationPrimaryApplicantDependentsDetail(busVisitorsVisaApplicationPrimaryApplicantDependentsDetail abusVisitorsVisaApplicationPrimaryApplicantDependentsDetail) : base(abusVisitorsVisaApplicationPrimaryApplicantDependentsDetail)
        {
            ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = abusVisitorsVisaApplicationPrimaryApplicantDependentsDetail;
            iDLBase = new dlBase(abusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase);
        }
        public busVisitorsVisaApplicationPrimaryApplicantDependentsDetail ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        private void AddVisitorsVisaApplicationPrimaryApplicantDependentsDetailSetErrorMsg(int aMessageNo, string ParameterValue = null)
        {
            try
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(aMessageNo);
                luMessage.errorMsgType = messageType.Error;
                if (ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList == null)
                    ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList = new List<uMessage>();
                if (!string.IsNullOrEmpty(ParameterValue))
                {
                    if (luMessage.errorMsg.Contains("{0}"))
                    {
                        luMessage.errorMsg = string.Format(luMessage.errorMsg, ParameterValue);
                    }
                }
                ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail> SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail()
        {
            ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList = new List<uMessage>();
            List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail> lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail>();
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail != null && ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase != null)
                {
                    ValidateMandatoryFields();
                    if (ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList != null || ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList.Count == 0)
                    {
                        Save();


                        if (ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.visitors_visa_application_primary_applicant_dependents_detail_id > 0)
                        {
                            lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = LoadVisitorsVisaApplicationPrimaryApplicantDependentsDetail(ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.visitors_visa_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail;
        }

        public List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail> LoadVisitorsVisaApplicationPrimaryApplicantDependentsDetail(long visitors_visa_application_primary_applicant_detail_id)
        {
            List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail> lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = new List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail>();
            try
            {
                lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail = dlBase.Select<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail>(new string[] { "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { visitors_visa_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetail;
        }

        private void ValidateMandatoryFields()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.given_name))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.full_name);
                    }
                    ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }
                if (string.IsNullOrWhiteSpace(ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.gender_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.gender_name);
                    }
                    ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }

                if (ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth == null)
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.date_of_birth_name);
                    }
                    ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }

                if (string.IsNullOrWhiteSpace(ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.country_of_birth_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.Place_of_birth);
                    }
                    ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail> DeleteVisitorsVisaApplicationPrimaryApplicantDependentsDetail()
        {
            List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail> lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails = new List<busVisitorsVisaApplicationPrimaryApplicantDependentsDetail>();
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail != null && ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.visitors_visa_application_primary_applicant_dependents_detail_id > 0)
                {
                    Open();
                    long VisitorvisaPrimaryApplicantId = ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails = LoadVisitorsVisaApplicationPrimaryApplicantDependentsDetail(VisitorvisaPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusVisitorsVisaApplicationPrimaryApplicantDependentsDetails;
        }

        public void OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetail()
        {
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase != null && ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.visitors_visa_application_primary_applicant_dependents_detail_id > 0)
                {
                    Open();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        internal void SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetailForInternal()
        {
            ValidateVisitorsVisaApplicationPrimaryApplicantDependentsDetailSave();
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail != null && ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase != null && (ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList == null || ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList.Count == 0))
                {
                    Save();
                    ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.last_edited_by_full_name =
                        AdminWrapper.GetUserFullNameByUserLoginId(ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.modified_by);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void ValidateVisitorsVisaApplicationPrimaryApplicantDependentsDetailSave()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.gender_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.full_name);
                    }
                    ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }
                if (string.IsNullOrWhiteSpace(ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.gender_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.gender_name);
                    }
                    ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }

                if (ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.date_of_birth == null)
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.date_of_birth_name);
                    }
                    ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }

                if (string.IsNullOrWhiteSpace(ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.idoBase.country_of_birth_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.Place_of_birth);
                    }
                    ibusVisitorsVisaApplicationPrimaryApplicantDependentsDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

    }
}
