using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationParentsDetails  
    {
        public void GetBus(entImmigrationSearchApplicationParentsDetails aentImmigrationSearchApplicationParentsDetails)
        {
            Mapper.GetBus(aentImmigrationSearchApplicationParentsDetails, this.idoBase);
        }

        public entImmigrationSearchApplicationParentsDetails GetProto()
        {
            entImmigrationSearchApplicationParentsDetails lentImmigrationSearchApplicationParentsDetails = new entImmigrationSearchApplicationParentsDetails();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicationParentsDetails);
            CommonMapper.SetMessages(this, lentImmigrationSearchApplicationParentsDetails);

            return lentImmigrationSearchApplicationParentsDetails;
        }
    }
}
