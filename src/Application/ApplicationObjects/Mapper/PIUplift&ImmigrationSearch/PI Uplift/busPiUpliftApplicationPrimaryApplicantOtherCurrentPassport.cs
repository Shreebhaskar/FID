using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationPrimaryApplicantOtherCurrentPassport
    {
        public void GetBus(entPiUpliftApplicationPrimaryApplicantOtherCurrentPassport aentPiUpliftApplicationPrimaryApplicantOtherCurrentPassport)
        {
            Mapper.GetBus(aentPiUpliftApplicationPrimaryApplicantOtherCurrentPassport, this.idoBase);
        }

        public entPiUpliftApplicationPrimaryApplicantOtherCurrentPassport GetProto()
        {
            entPiUpliftApplicationPrimaryApplicantOtherCurrentPassport lentPiUpliftApplicationPrimaryApplicantOtherCurrentPassport = new entPiUpliftApplicationPrimaryApplicantOtherCurrentPassport();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplicationPrimaryApplicantOtherCurrentPassport);
            CommonMapper.SetMessages(this, lentPiUpliftApplicationPrimaryApplicantOtherCurrentPassport);

            return lentPiUpliftApplicationPrimaryApplicantOtherCurrentPassport;
        }
    }
}
