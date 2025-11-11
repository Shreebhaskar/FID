using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using AdminUtility;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchApplicationPrimaryApplicantDetail : blBase
    {
        public blImmigrationSearchApplicationPrimaryApplicantDetail(busImmigrationSearchApplicationPrimaryApplicantDetail abusImmigrationSearchApplicationPrimaryApplicantDetail) : base(abusImmigrationSearchApplicationPrimaryApplicantDetail)
        {
            ibusImmigrationSearchApplicationPrimaryApplicantDetail = abusImmigrationSearchApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationPrimaryApplicantDetail ibusImmigrationSearchApplicationPrimaryApplicantDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.old_value = string.Empty;
            ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase);
            return base.BeforeSave();
        }

        public void SavePrimaryApplicantDetail()
        {
            try
            {
                if (ibusImmigrationSearchApplicationPrimaryApplicantDetail != null && ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    ValidateImmigrationSearchPrimaryApplicantDetailSave();
                    if (ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList == null || ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        Save();
                        ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase.modified_by);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateImmigrationSearchPrimaryApplicantDetailSave()
        {
            try
            {
                if (ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList == null)
                {
                    ibusImmigrationSearchApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal void SaveImmigrationSearchApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusImmigrationSearchApplicationPrimaryApplicantDetail != null && ibusImmigrationSearchApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    Save();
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
