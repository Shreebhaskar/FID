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
    public class blVisitorsVisaApplicationPrimaryApplicantDetail : blBase
    {
        public blVisitorsVisaApplicationPrimaryApplicantDetail(busVisitorsVisaApplicationPrimaryApplicantDetail abusVisitorsVisaApplicationPrimaryApplicantDetail) : base(abusVisitorsVisaApplicationPrimaryApplicantDetail)
        {
            ibusVisitorsVisaApplicationPrimaryApplicantDetail = abusVisitorsVisaApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase);
        }
        public busVisitorsVisaApplicationPrimaryApplicantDetail ibusVisitorsVisaApplicationPrimaryApplicantDetail { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.old_value = string.Empty;
            ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase);
            return base.BeforeSave();
        }
        internal void SaveVisitorsVisaApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantDetail != null && ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase != null)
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
