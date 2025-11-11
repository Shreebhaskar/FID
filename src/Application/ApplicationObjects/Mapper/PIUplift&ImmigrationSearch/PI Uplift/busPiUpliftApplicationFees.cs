using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationFees
    {
        public void GetBus(entPiUpliftApplicationFees aentPiUpliftApplicationFees)
        {
            Mapper.GetBus(aentPiUpliftApplicationFees, this.idoBase);
        }

        public entPiUpliftApplicationFees GetProto()
        {
            entPiUpliftApplicationFees lentPiUpliftApplicationFees = new entPiUpliftApplicationFees();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplicationFees);
            CommonMapper.SetMessages(this, lentPiUpliftApplicationFees);

            return lentPiUpliftApplicationFees;
        }
    }
}
