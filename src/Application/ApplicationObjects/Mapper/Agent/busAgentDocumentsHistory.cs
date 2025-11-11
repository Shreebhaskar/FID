using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busAgentDocumentsHistory
    {
        public void GetBus(entAgentDocumentsHistory aentAgentDocumentsHistory)
        {
            Mapper.GetBus(aentAgentDocumentsHistory, this.idoBase);

        }

        public entAgentDocumentsHistory GetProto()
        {
            entAgentDocumentsHistory lentAgentDocumentsHistory = new entAgentDocumentsHistory();
            Mapper.GetProto(this.idoBase, lentAgentDocumentsHistory);

            CommonMapper.SetMessages(this, lentAgentDocumentsHistory);
            return lentAgentDocumentsHistory;
        }
    }
}
