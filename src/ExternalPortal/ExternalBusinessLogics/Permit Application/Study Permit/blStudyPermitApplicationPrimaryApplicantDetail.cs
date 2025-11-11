using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using ApplicationConstants;
using Galaxy.BaseObjectLogics;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.DBUtility;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantDetail : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantDetail(busStudyPermitApplicationPrimaryApplicantDetail abusStudyPermitApplicationPrimaryApplicantDetail) : base(abusStudyPermitApplicationPrimaryApplicantDetail)
        {
            ibusStudyPermitApplicationPrimaryApplicantDetail = abusStudyPermitApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantDetail.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDetail ibusStudyPermitApplicationPrimaryApplicantDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.old_value = string.Empty;
            ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase);
            return base.BeforeSave();
        }

        public void SaveStudyPermitApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDetail != null && ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase != null)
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
    }

}

