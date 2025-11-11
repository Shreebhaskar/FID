using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails aentCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails, this.idoBase);
        }

        public entCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails lentCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails = new entCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails);

            return lentCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails;
        }
    }
}
