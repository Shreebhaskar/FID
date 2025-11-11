using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;

namespace ExternalBusinessLogics
{
    public class blExemptionApplicationPrimaryApplicantExemptedPersonDetail : blBase
    {
        public busExemptionApplicationPrimaryApplicantExemptedPersonDetail ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail { get; set; }
        public blExemptionApplicationPrimaryApplicantExemptedPersonDetail(busExemptionApplicationPrimaryApplicantExemptedPersonDetail abusExemptionApplicationPrimaryApplicantExemptedPersonDetail) : base(abusExemptionApplicationPrimaryApplicantExemptedPersonDetail)
        {
            ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail = abusExemptionApplicationPrimaryApplicantExemptedPersonDetail;
            iDLBase = new dlBase(ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail.idoBase);
        }
        internal void SaveExemptionApplicationPrimaryApplicantExemptedDetail()
        {
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail != null && ibusExemptionApplicationPrimaryApplicantExemptedPersonDetail.idoBase != null)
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
