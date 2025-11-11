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
    public partial class busImmigrationSearchApplicationDocumentDetailRejectionReason   
    {
        public void GetBus(entImmigrationSearchApplicationDocumentDetailRejectionReason aentImmigrationSearchApplicationDocumentDetailRejectionReason)
        {
            Mapper.GetBus(aentImmigrationSearchApplicationDocumentDetailRejectionReason, this.idoBase);
        }

        public entImmigrationSearchApplicationDocumentDetailRejectionReason GetProto()
        {
            entImmigrationSearchApplicationDocumentDetailRejectionReason lentImmigrationSearchApplicationDocumentDetailRejectionReason = new entImmigrationSearchApplicationDocumentDetailRejectionReason();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicationDocumentDetailRejectionReason);
            CommonMapper.SetMessages(this, lentImmigrationSearchApplicationDocumentDetailRejectionReason);

            return lentImmigrationSearchApplicationDocumentDetailRejectionReason;
        }
    }
}
