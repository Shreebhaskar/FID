using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantOtherPreviousPassport
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantOtherPreviousPassport aentCitizenshipApplicationPrimaryApplicantOtherPreviousPassport)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantOtherPreviousPassport, this.idoBase);
        }

        public entCitizenshipApplicationPrimaryApplicantOtherPreviousPassport GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantOtherPreviousPassport lentCitizenshipApplicationPrimaryApplicantOtherPreviousPassport = new entCitizenshipApplicationPrimaryApplicantOtherPreviousPassport();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantOtherPreviousPassport);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantOtherPreviousPassport);

            return lentCitizenshipApplicationPrimaryApplicantOtherPreviousPassport;
        }
    }
}
