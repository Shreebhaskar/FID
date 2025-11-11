using AdminUtility;
using ApplicationObjects;
using ApplicationUtility;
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
    public class blCitizenshipApplicationPrimaryApplicantDetail : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantDetail(busCitizenshipApplicationPrimaryApplicantDetail abusCitizenshipApplicationPrimaryApplicantDetail) : base(abusCitizenshipApplicationPrimaryApplicantDetail)
        {
            ibusCitizenshipApplicationPrimaryApplicantDetail = abusCitizenshipApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantDetail.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantDetail ibusCitizenshipApplicationPrimaryApplicantDetail { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.old_value = string.Empty;
            ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase);
            return base.BeforeSave();
        }


        public void SaveCitizenshipApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantDetail != null && ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    Save();

                    ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusCitizenshipApplicationPrimaryApplicantDetail.idoBase.modified_by);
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
