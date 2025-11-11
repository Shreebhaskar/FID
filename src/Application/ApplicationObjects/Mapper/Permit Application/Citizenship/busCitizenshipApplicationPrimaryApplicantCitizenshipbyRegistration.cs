using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration aentCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration, this.idoBase);
        }

        public entCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration lentCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration = new entCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration);

            return lentCitizenshipApplicationPrimaryApplicantCitizenshipbyRegistration;
        }
    }
}
