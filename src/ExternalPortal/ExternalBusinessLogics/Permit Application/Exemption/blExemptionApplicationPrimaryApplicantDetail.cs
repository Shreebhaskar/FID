using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;

namespace ExternalBusinessLogics
{

    public class blExemptionApplicationPrimaryApplicantDetail : blBase
    {
        public busExemptionApplicationPrimaryApplicantDetail ibusExemptionApplicationPrimaryApplicantDetail { get; set; }
        public blExemptionApplicationPrimaryApplicantDetail(busExemptionApplicationPrimaryApplicantDetail abusExemptionApplicationPrimaryApplicantDetail) : base(abusExemptionApplicationPrimaryApplicantDetail)
        {
            ibusExemptionApplicationPrimaryApplicantDetail = abusExemptionApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusExemptionApplicationPrimaryApplicantDetail.idoBase);
        }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusExemptionApplicationPrimaryApplicantDetail.idoBase.old_value = string.Empty;
            ibusExemptionApplicationPrimaryApplicantDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusExemptionApplicationPrimaryApplicantDetail.idoBase);
            return base.BeforeSave();
        }

        internal void SaveExemptionApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantDetail != null && ibusExemptionApplicationPrimaryApplicantDetail.idoBase != null)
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
