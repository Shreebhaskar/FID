using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit
    {
        public void GetBus(entPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit aentPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit)
        {
            Mapper.GetBus(aentPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit, this.idoBase);
        }

        public entPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit GetProto()
        {
            entPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit lentPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit = new entPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit);
            CommonMapper.SetMessages(this, lentPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit);

            return lentPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit;
        }
    }
}
