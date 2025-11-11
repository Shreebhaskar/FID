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

    public class blExemptionApplicationPrimaryApplicantPreviousPassports : blBase
    {
        public busExemptionApplicationPrimaryApplicantPreviousPassports ibusExemptionApplicationPrimaryApplicantPreviousPassports { get; set; }
        public blExemptionApplicationPrimaryApplicantPreviousPassports(busExemptionApplicationPrimaryApplicantPreviousPassports abusExemptionApplicationPrimaryApplicantPreviousPassports) : base(abusExemptionApplicationPrimaryApplicantPreviousPassports)
        {
            ibusExemptionApplicationPrimaryApplicantPreviousPassports = abusExemptionApplicationPrimaryApplicantPreviousPassports;
            iDLBase = new dlBase(ibusExemptionApplicationPrimaryApplicantPreviousPassports.idoBase);
        }
        public void SaveExemptionApplicationPreviouspassportdetail()
        {
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantPreviousPassports != null && ibusExemptionApplicationPrimaryApplicantPreviousPassports.idoBase != null)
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
