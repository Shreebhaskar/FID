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

    public class blExemptionApplicationPrimaryApplicantFamilyMemberDetail : blBase
    {
        public busExemptionApplicationPrimaryApplicantFamilyMemberDetail ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail { get; set; }
        public blExemptionApplicationPrimaryApplicantFamilyMemberDetail(busExemptionApplicationPrimaryApplicantFamilyMemberDetail abusExemptionApplicationPrimaryApplicantFamilyMemberDetail) : base(abusExemptionApplicationPrimaryApplicantFamilyMemberDetail)
        {
            ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail = abusExemptionApplicationPrimaryApplicantFamilyMemberDetail;
            iDLBase = new dlBase(ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase);
        }
        internal void SaveExemptionApplicationPrimaryApplicantFamilyMemberDetail()
        {
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail != null && ibusExemptionApplicationPrimaryApplicantFamilyMemberDetail.idoBase != null)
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
