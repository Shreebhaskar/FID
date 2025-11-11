using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchFees
    {
        public void GetBus(entImmigrationSearchFees aentImmigrationSearchFees)
        {
            Mapper.GetBus(aentImmigrationSearchFees, this.idoBase);
        }

        public entImmigrationSearchFees GetProto()
        {
            entImmigrationSearchFees lentImmigrationSearchFees = new entImmigrationSearchFees();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchFees);
            CommonMapper.SetMessages(this, lentImmigrationSearchFees);

            return lentImmigrationSearchFees;
        }
    }
}
