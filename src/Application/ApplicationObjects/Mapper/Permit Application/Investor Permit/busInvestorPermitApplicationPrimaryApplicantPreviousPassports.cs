using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationPrimaryApplicantPreviousPassports
    {
        public void GetBus(entInvestorPermitApplicationPrimaryApplicantPreviousPassports aentInvestorPermitApplicationPrimaryApplicantPreviousPassports)
        {
            Mapper.GetBus(aentInvestorPermitApplicationPrimaryApplicantPreviousPassports, this.idoBase);
        }

        public entInvestorPermitApplicationPrimaryApplicantPreviousPassports GetProto()
        {
            entInvestorPermitApplicationPrimaryApplicantPreviousPassports lentInvestorPermitApplicationPrimaryApplicantPreviousPassports = new entInvestorPermitApplicationPrimaryApplicantPreviousPassports();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationPrimaryApplicantPreviousPassports);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationPrimaryApplicantPreviousPassports);
            return lentInvestorPermitApplicationPrimaryApplicantPreviousPassports;
        }
    }
}
