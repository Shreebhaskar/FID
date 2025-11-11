using AdminUtility;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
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
    public class blResidentPermitApplicationPrimaryApplicantDetail : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantDetail(busResidentPermitApplicationPrimaryApplicantDetail abusResidentPermitApplicationPrimaryApplicantDetail) : base(abusResidentPermitApplicationPrimaryApplicantDetail)
        {
            ibusResidentPermitApplicationPrimaryApplicantDetail = abusResidentPermitApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantDetail.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantDetail ibusResidentPermitApplicationPrimaryApplicantDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetUserInfo();
            ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.old_value = string.Empty;
            ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase);
            return base.BeforeSave();
        }

        public void SaveResidentPermitApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDetail != null && ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }
        public void SaveResidentPermitPrimaryApplicantDetail()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDetail != null && ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    ValidateResidentPermitPrimaryApplicantDetailSave();
                    if (ibusResidentPermitApplicationPrimaryApplicantDetail.errorMsgList == null || ibusResidentPermitApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        Save();
                        ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.modified_by);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void ValidateResidentPermitPrimaryApplicantDetailSave()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDetail.errorMsgList == null)
                {
                    ibusResidentPermitApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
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
