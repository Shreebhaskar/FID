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
    public class blVisitorsVisaApplicationPrimaryApplicantTravelDetail : blBase
    {
        public blVisitorsVisaApplicationPrimaryApplicantTravelDetail(busVisitorsVisaApplicationPrimaryApplicantTravelDetail abusVisitorsVisaApplicationPrimaryApplicantOtherDetail) : base(abusVisitorsVisaApplicationPrimaryApplicantOtherDetail)
        {
            ibusVisitorsVisaApplicationPrimaryApplicantTravelDetail = abusVisitorsVisaApplicationPrimaryApplicantOtherDetail;
            iDLBase = new dlBase(abusVisitorsVisaApplicationPrimaryApplicantOtherDetail.idoBase);
        }
        public busVisitorsVisaApplicationPrimaryApplicantTravelDetail ibusVisitorsVisaApplicationPrimaryApplicantTravelDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveVisitorsVisaPrimaryApplicantTravelDetails()
        {
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantTravelDetail != null && ibusVisitorsVisaApplicationPrimaryApplicantTravelDetail.idoBase != null)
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
