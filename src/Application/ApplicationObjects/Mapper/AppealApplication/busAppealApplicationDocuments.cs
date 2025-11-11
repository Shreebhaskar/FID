using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busAppealApplicationDocuments
    {
        public void GetBus(entAppealApplicationDocuments aentAppealApplicationDocuments)
        {
            Mapper.GetBus(aentAppealApplicationDocuments, this.idoBase);
        }

        public entAppealApplicationDocuments GetProto()
        {
            entAppealApplicationDocuments lentAppealApplicationDocuments = new entAppealApplicationDocuments();
            Mapper.GetProto(this.idoBase, lentAppealApplicationDocuments);

            CommonMapper.SetMessages(this, lentAppealApplicationDocuments);
            return lentAppealApplicationDocuments;
        }
    }
}
