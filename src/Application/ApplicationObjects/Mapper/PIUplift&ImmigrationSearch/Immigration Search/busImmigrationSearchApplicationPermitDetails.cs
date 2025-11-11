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
    public partial class busImmigrationSearchApplicationPermitDetails 
    {
        public void GetBus(entImmigrationSearchApplicationPermitDetails aentImmigrationSearchApplicationPermitDetails)
        {
            Mapper.GetBus(aentImmigrationSearchApplicationPermitDetails, this.idoBase);
        }

        public entImmigrationSearchApplicationPermitDetails GetProto()
        {
            entImmigrationSearchApplicationPermitDetails lentImmigrationSearchApplicationPermitDetails = new entImmigrationSearchApplicationPermitDetails();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicationPermitDetails);
            CommonMapper.SetMessages(this, lentImmigrationSearchApplicationPermitDetails);

            return lentImmigrationSearchApplicationPermitDetails;
        }
    }
}
