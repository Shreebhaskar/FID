using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantDependentDetails : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantDependentDetails(busStudyPermitApplicationPrimaryApplicantDependentDetails abusStudyPermitApplicationPrimaryApplicantDependentDetails) : base(abusStudyPermitApplicationPrimaryApplicantDependentDetails)
        {
            ibusStudyPermitApplicationPrimaryApplicantDependentDetails = abusStudyPermitApplicationPrimaryApplicantDependentDetails;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDependentDetails ibusStudyPermitApplicationPrimaryApplicantDependentDetails { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetUserInfo();
            ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.old_value = string.Empty;
            ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.old_value = JsonUtility.SerializeObject(ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase);
            return base.BeforeSave();
        }

        public List<busStudyPermitApplicationPrimaryApplicantDependentDetails> DeleteStudyPermitApplicationPrimaryApplicantDependentDetails()
        {
            List<busStudyPermitApplicationPrimaryApplicantDependentDetails> lstbusStudyPermitApplicationPrimaryApplicantDependentDetails = new List<busStudyPermitApplicationPrimaryApplicantDependentDetails>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDependentDetails != null && ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.study_permit_application_primary_applicant_dependent_details_id > 0)
                {
                    Open();
                    long studyPermitPrimaryApplicantId = ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.study_permit_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusStudyPermitApplicationPrimaryApplicantDependentDetails = LoadStudyPermitApplicationPrimaryApplicantDependentDetails(studyPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusStudyPermitApplicationPrimaryApplicantDependentDetails;
        }
        public void OpenStudyPermitApplicationPrimaryApplicantDependentsDetail()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.study_permit_application_primary_applicant_dependent_details_id > 0)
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

        public void OpenStudyPermitApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.study_permit_application_primary_applicant_dependent_details_id > 0)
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

        public List<busStudyPermitApplicationPrimaryApplicantDependentDetails> SaveStudyPermitApplicationPrimaryApplicantDetail()
        {
            ibusStudyPermitApplicationPrimaryApplicantDependentDetails.errorMsgList = new List<uMessage>();
            List<busStudyPermitApplicationPrimaryApplicantDependentDetails> lstbusStudyPermitApplicationPrimaryApplicantDependentDetails = new List<busStudyPermitApplicationPrimaryApplicantDependentDetails>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDependentDetails != null && ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    ValidationforSonandDaughterDOB();
                    if (ibusStudyPermitApplicationPrimaryApplicantDependentDetails.errorMsgList == null || ibusStudyPermitApplicationPrimaryApplicantDependentDetails.errorMsgList.Count == 0)
                    {
                        Save();
                        if (ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.study_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusStudyPermitApplicationPrimaryApplicantDependentDetails = LoadStudyPermitApplicationPrimaryApplicantDependentDetails(ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.study_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusStudyPermitApplicationPrimaryApplicantDependentDetails;
        }

        private void ValidationforSonandDaughterDOB()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.relationship_value == MasterConstants.son_relationship_value ||
                    ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.relationship_value == MasterConstants.daughter_relationship_value)
                {
                    bool isabove18 = false;
                    int age = 0;
                    isabove18 = ApplicationWrapper.IsAbove18(ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.date_of_birth.Value);
                    age = ApplicationWrapper.CalculateAge(ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.date_of_birth.Value);
                    // DateTime Applieddateplus3years = ApplicationWrapper.Applieddateplus3years(ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.applied_date);
                    if (isabove18)
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3560);
                        luMessage.errorMsgType = messageType.Error;
                        //luMessage.errorMsg = "Son or Daughter Age is above 18.So Please apply the Special Purpose resident Permit";
                        ibusStudyPermitApplicationPrimaryApplicantDependentDetails.errorMsgList.Add(luMessage);
                    }


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<busStudyPermitApplicationPrimaryApplicantDependentDetails> LoadStudyPermitApplicationPrimaryApplicantDependentDetails(long study_permit_application_primary_applicant_detail_id)
        {
            List<busStudyPermitApplicationPrimaryApplicantDependentDetails> lstbusStudyPermitApplicationPrimaryApplicantDependentDetails = new List<busStudyPermitApplicationPrimaryApplicantDependentDetails>();
            try
            {
                lstbusStudyPermitApplicationPrimaryApplicantDependentDetails = dlBase.Select<busStudyPermitApplicationPrimaryApplicantDependentDetails>(new string[] { "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { study_permit_application_primary_applicant_detail_id }).ToList();

                if(lstbusStudyPermitApplicationPrimaryApplicantDependentDetails != null && lstbusStudyPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                {
                    foreach(var obj in lstbusStudyPermitApplicationPrimaryApplicantDependentDetails)
                    {
                        obj.idoBase.last_edited_by_full_name =
                         AdminWrapper.GetUserFullNameByUserLoginId(obj.idoBase.modified_by);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusStudyPermitApplicationPrimaryApplicantDependentDetails;
        }

        internal void SaveStudypermitApplicationPrimaryApplicantDependentsDetailForInternal()
        {
            ValidateStudyPermitApplicationPrimaryApplicantDependentsDetailSave();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDependentDetails != null && ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase != null && (ibusStudyPermitApplicationPrimaryApplicantDependentDetails.errorMsgList == null || ibusStudyPermitApplicationPrimaryApplicantDependentDetails.errorMsgList.Count == 0))
                {
                    Save();
                    ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.last_edited_by_full_name =
                        AdminWrapper.GetUserFullNameByUserLoginId(ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.modified_by);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void ValidateStudyPermitApplicationPrimaryApplicantDependentsDetailSave()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.gender_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.full_name);
                    }
                    ibusStudyPermitApplicationPrimaryApplicantDependentDetails.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }
                if (string.IsNullOrWhiteSpace(ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.gender_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.gender_name);
                    }
                    ibusStudyPermitApplicationPrimaryApplicantDependentDetails.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }

                if (ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.date_of_birth == null)
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.date_of_birth_name);
                    }
                    ibusStudyPermitApplicationPrimaryApplicantDependentDetails.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
                }

                if (string.IsNullOrWhiteSpace(ibusStudyPermitApplicationPrimaryApplicantDependentDetails.idoBase.country_of_birth_value))
                {
                    string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                    if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                    {
                        string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.Place_of_birth);
                    }
                    ibusStudyPermitApplicationPrimaryApplicantDependentDetails.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = errorMsg });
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
