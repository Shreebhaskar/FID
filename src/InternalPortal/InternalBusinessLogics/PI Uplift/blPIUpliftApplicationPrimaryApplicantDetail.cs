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
    public class blPiUpliftApplicationPrimaryApplicantDetail : blBase
    {
        public blPiUpliftApplicationPrimaryApplicantDetail(busPiUpliftApplicationPrimaryApplicantDetail abusPiUpliftApplicationPrimaryApplicantDetail) : base(abusPiUpliftApplicationPrimaryApplicantDetail)
        {
            ibusPiUpliftApplicationPrimaryApplicantDetail = abusPiUpliftApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusPiUpliftApplicationPrimaryApplicantDetail.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationPrimaryApplicantDetail ibusPiUpliftApplicationPrimaryApplicantDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.old_value = string.Empty;
            ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase);
            return base.BeforeSave();
        }


        internal void SavePIUpliftApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusPiUpliftApplicationPrimaryApplicantDetail != null && ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase != null)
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


        public void SavePrimaryApplicantDetail()
        {
            try
            {
                if (ibusPiUpliftApplicationPrimaryApplicantDetail != null && ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    ValidatePIUpliftPrimaryApplicantDetailSave();
                    if (ibusPiUpliftApplicationPrimaryApplicantDetail.errorMsgList == null || ibusPiUpliftApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        Save();
                        ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusPiUpliftApplicationPrimaryApplicantDetail.idoBase.modified_by);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidatePIUpliftPrimaryApplicantDetailSave()
        {
            try
            {
                if (ibusPiUpliftApplicationPrimaryApplicantDetail.errorMsgList == null)
                {
                    ibusPiUpliftApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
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
