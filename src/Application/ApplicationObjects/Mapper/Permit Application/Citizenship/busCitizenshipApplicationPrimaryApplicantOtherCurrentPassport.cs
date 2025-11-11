using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantOtherCurrentPassport
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantOtherCurrentPassport aentCitizenshipApplicationPrimaryApplicantOtherCurrentPassport)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantOtherCurrentPassport, this.idoBase);
        }

        public entCitizenshipApplicationPrimaryApplicantOtherCurrentPassport GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantOtherCurrentPassport lentCitizenshipApplicationPrimaryApplicantOtherCurrentPassport = new entCitizenshipApplicationPrimaryApplicantOtherCurrentPassport();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantOtherCurrentPassport);
            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantOtherCurrentPassport);

            return lentCitizenshipApplicationPrimaryApplicantOtherCurrentPassport;
        }
    }
}
