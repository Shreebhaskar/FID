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

    public class blExemptionApplicationAssistingPersonDetail : blBase
    {
        public busExemptionApplicationAssistingPersonDetail ibusExemptionApplicationAssistingPersonDetail { get; set; }
        public blExemptionApplicationAssistingPersonDetail(busExemptionApplicationAssistingPersonDetail abusExemptionApplicationAssistingPersonDetail) : base(abusExemptionApplicationAssistingPersonDetail)
        {
            ibusExemptionApplicationAssistingPersonDetail = abusExemptionApplicationAssistingPersonDetail;
            iDLBase = new dlBase(ibusExemptionApplicationAssistingPersonDetail.idoBase);
        }
        internal void SaveExemptionApplicationPrimaryApplicantAssistancePerson()
        {
            try
            {
                if (ibusExemptionApplicationAssistingPersonDetail != null && ibusExemptionApplicationAssistingPersonDetail.idoBase != null)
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
