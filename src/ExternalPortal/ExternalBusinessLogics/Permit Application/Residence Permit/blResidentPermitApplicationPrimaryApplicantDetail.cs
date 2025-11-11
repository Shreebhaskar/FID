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

namespace ExternalBusinessLogics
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
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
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
    }
}
