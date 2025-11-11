using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails aentResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails, this.idoBase);
        }

        public entResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails lentResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails = new entResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails);

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails);
            return lentResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails;
        }
    }
}
