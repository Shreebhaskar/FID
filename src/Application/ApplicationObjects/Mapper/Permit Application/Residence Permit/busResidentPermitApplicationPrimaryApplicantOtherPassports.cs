using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationPrimaryApplicantOtherPassports
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantOtherPassports aentResidentPermitApplicationPrimaryApplicantOtherPassports)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantOtherPassports, this.idoBase);
        }

        public entResidentPermitApplicationPrimaryApplicantOtherPassports GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantOtherPassports lentResidentPermitApplicationPrimaryApplicantOtherPassports = new entResidentPermitApplicationPrimaryApplicantOtherPassports();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantOtherPassports);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantOtherPassports);
            return lentResidentPermitApplicationPrimaryApplicantOtherPassports;
        }
    }

}
