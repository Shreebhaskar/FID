using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails aentCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails, this.idoBase);
        }

        public entCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails lentCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails = new entCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails);

            return lentCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails;
        }
    }
}
