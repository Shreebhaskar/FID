using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization aentCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization, this.idoBase);
        }

        public entCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization lentCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization = new entCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization);

            return lentCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization;
        }
    }
}
