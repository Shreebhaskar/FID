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
    public class blVisitorsVisaApplicationPrimaryApplicantStayDetail : blBase
    {
        public blVisitorsVisaApplicationPrimaryApplicantStayDetail(busVisitorsVisaApplicationPrimaryApplicantStayDetail abusVisitorsVisaApplicationPrimaryApplicantStayDetail) : base(abusVisitorsVisaApplicationPrimaryApplicantStayDetail)
        {
            ibusVisitorsVisaApplicationPrimaryApplicantStayDetail = abusVisitorsVisaApplicationPrimaryApplicantStayDetail;
            iDLBase = new dlBase(abusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase);
        }
        public busVisitorsVisaApplicationPrimaryApplicantStayDetail ibusVisitorsVisaApplicationPrimaryApplicantStayDetail { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveVisitorsVisaApplicationPrimaryApplicantStayDetail()
        {
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantStayDetail != null && ibusVisitorsVisaApplicationPrimaryApplicantStayDetail.idoBase != null)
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
