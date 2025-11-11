using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationPrimaryApplicantOtherPreviousPassport
    {
        public void GetBus(entPiUpliftApplicationPrimaryApplicantOtherPreviousPassport aentPiUpliftApplicationPrimaryApplicantOtherPreviousPassport)
        {
            Mapper.GetBus(aentPiUpliftApplicationPrimaryApplicantOtherPreviousPassport, this.idoBase);
        }

        public entPiUpliftApplicationPrimaryApplicantOtherPreviousPassport GetProto()
        {
            entPiUpliftApplicationPrimaryApplicantOtherPreviousPassport lentPiUpliftApplicationPrimaryApplicantOtherPreviousPassport = new entPiUpliftApplicationPrimaryApplicantOtherPreviousPassport();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplicationPrimaryApplicantOtherPreviousPassport);
            CommonMapper.SetMessages(this,lentPiUpliftApplicationPrimaryApplicantOtherPreviousPassport);

            return lentPiUpliftApplicationPrimaryApplicantOtherPreviousPassport;
        }
    }
}
