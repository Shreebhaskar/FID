using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantRenunciationDetails
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantRenunciationDetails aentCitizenshipApplicationPrimaryApplicantRenunciationDetails)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantRenunciationDetails, this.idoBase);
        }

        public entCitizenshipApplicationPrimaryApplicantRenunciationDetails GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantRenunciationDetails laentCitizenshipApplicationPrimaryApplicantRenunciationDetails = new entCitizenshipApplicationPrimaryApplicantRenunciationDetails();
            Mapper.GetProto(this.idoBase, laentCitizenshipApplicationPrimaryApplicantRenunciationDetails);
            CommonMapper.SetMessages(this, laentCitizenshipApplicationPrimaryApplicantRenunciationDetails);

            return laentCitizenshipApplicationPrimaryApplicantRenunciationDetails;
        }
    }
}
