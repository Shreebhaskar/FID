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
    public class blWorkPermitApplicationPrimaryApplicantPreviousVisitDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantPreviousVisitDetail(busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail abusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail) : base(abusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = abusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail ibusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public override busBase BeforeDelete()
        {
            DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeDelete();


        }
        public List<busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail> DeleteWorkPermitApplicationPrimaryApplicantPreviousVisitDetail()
        {
            List<busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail> lstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = new List<busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail>();
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail != null && ibusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.idoBase != null && ibusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.idoBase.work_permit_application_primary_applicant_previous_visit_detail_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = dlBase.Select<busWorkPermitApplicationPrimaryApplicantPreviousVisitDetail>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.idoBase.work_permit_application_primary_applicant_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail;
        }

        internal void SaveWorkPermitApplicationPrimaryApplicantPreviousVisitDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail != null && ibusWorkPermitApplicationPrimaryApplicantPreviousVisitDetail.idoBase != null)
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
