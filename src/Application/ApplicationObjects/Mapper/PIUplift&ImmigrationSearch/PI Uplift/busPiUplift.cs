using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busPiUplift
    {
        public void GetBus(entPiUplift aentPiUplift)
        {
            Mapper.GetBus(aentPiUplift, this.idoBase);
        }

        public entPiUplift GetProto()
        {
            entPiUplift lentPiUplift = new entPiUplift();
            Mapper.GetProto(this.idoBase, lentPiUplift);
            CommonMapper.SetMessages(this, lentPiUplift);

            return lentPiUplift;
        }
    }
}
