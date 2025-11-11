using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationPrimaryApplicantOtherPassports
    {
        public void GetBus(entInvestorPermitApplicationPrimaryApplicantOtherPassports aentInvestorPermitApplicationPrimaryApplicantOtherPassports)
        {
            Mapper.GetBus(aentInvestorPermitApplicationPrimaryApplicantOtherPassports, this.idoBase);
        }

        public entInvestorPermitApplicationPrimaryApplicantOtherPassports GetProto()
        {
            entInvestorPermitApplicationPrimaryApplicantOtherPassports lentInvestorPermitApplicationPrimaryApplicantOtherPassports = new entInvestorPermitApplicationPrimaryApplicantOtherPassports();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationPrimaryApplicantOtherPassports);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationPrimaryApplicantOtherPassports);
            return lentInvestorPermitApplicationPrimaryApplicantOtherPassports;
        }
    }
}
