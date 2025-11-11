using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;

namespace ExternalBusinessLogics.Permit_Application.Exemption
{

    public class blExemptionApplicationPrimaryApplicantEmploymentDetail : blBase
    {
        public busExemptionApplicationPrimaryApplicantEmploymentDetail ibusExemptionApplicationPrimaryApplicantEmploymentDetail { get; set; }
        public blExemptionApplicationPrimaryApplicantEmploymentDetail(busExemptionApplicationPrimaryApplicantEmploymentDetail abusExemptionApplicationPrimaryApplicantEmploymentDetail) : base(abusExemptionApplicationPrimaryApplicantEmploymentDetail)
        {
            ibusExemptionApplicationPrimaryApplicantEmploymentDetail = abusExemptionApplicationPrimaryApplicantEmploymentDetail;
            iDLBase = new dlBase(ibusExemptionApplicationPrimaryApplicantEmploymentDetail.idoBase);
        }
        internal void SaveExemptionApplicationPrimaryApplicantEmployementDetail()
        {
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantEmploymentDetail != null && ibusExemptionApplicationPrimaryApplicantEmploymentDetail.idoBase != null)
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
