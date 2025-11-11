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

    public class blExemptionApplicationAuthorizedPersonDetail : blBase
    {
        public busExemptionApplicationAuthorizedPersonDetail ibusExemptionApplicationAuthorizedPersonDetail { get; set; }
        public blExemptionApplicationAuthorizedPersonDetail(busExemptionApplicationAuthorizedPersonDetail abusExemptionApplicationAuthorizedPersonDetail) : base(abusExemptionApplicationAuthorizedPersonDetail)
        {
            ibusExemptionApplicationAuthorizedPersonDetail = abusExemptionApplicationAuthorizedPersonDetail;
            iDLBase = new dlBase(ibusExemptionApplicationAuthorizedPersonDetail.idoBase);
        }
        internal void SaveExemptionApplicationPrimaryApplicantAuthorizedReceiptInformation()
        {
            try
            {
                if (ibusExemptionApplicationAuthorizedPersonDetail != null && ibusExemptionApplicationAuthorizedPersonDetail.idoBase != null)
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
