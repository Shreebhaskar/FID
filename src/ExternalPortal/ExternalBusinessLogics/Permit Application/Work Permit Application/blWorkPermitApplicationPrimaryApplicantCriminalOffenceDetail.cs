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

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail(busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail abusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail) : base(abusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = abusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail ibusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public List<busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail> DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail()
        {
            List<busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail> lstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = new List<busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail>();
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail != null && ibusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.idoBase != null && ibusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.idoBase.work_permit_application_primary_applicant_criminal_offence_detail_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = dlBase.Select<busWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.idoBase.work_permit_application_primary_applicant_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail;
        }

        internal void SaveWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail != null && ibusWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail.idoBase != null)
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
