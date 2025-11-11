using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails aentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails, this.idoBase);

            this.ientResidentialAddress = new entAddress();
            if (aentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.IentResidentialAddress;
            }

            this.ientPostalAddress = new entAddress();
            if (aentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.IentPostalAddress != null)
            {
                this.ientPostalAddress = aentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.IentPostalAddress;
            }
        }

        public entCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails lentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails = new entCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails);

            lentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.IentResidentialAddress = this.ientResidentialAddress;
            }

            lentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.IentPostalAddress = new entAddress();
            if (this.ientPostalAddress != null)
            {
                lentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails.IentPostalAddress = this.ientPostalAddress;
            }


            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails);

            return lentCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails;
        }
    }
}
