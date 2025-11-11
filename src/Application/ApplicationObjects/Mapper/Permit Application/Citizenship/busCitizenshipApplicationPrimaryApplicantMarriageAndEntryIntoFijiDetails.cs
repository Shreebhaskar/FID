using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails aentCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails, this.idoBase);
        }

        public entCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails lentCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails = new entCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails);

            return lentCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails;
        }
    }
}
