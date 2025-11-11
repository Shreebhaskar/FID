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
    public partial class busAgentComments 
    {
        public void GetBus(entAgentComments aentAgentComments)
        {
            Mapper.GetBus(aentAgentComments, this.idoBase);
        }

        public entAgentComments GetProto()
        {
            entAgentComments lentAgentComments = new entAgentComments();
            Mapper.GetProto(this.idoBase, lentAgentComments);

            CommonMapper.SetMessages(this, lentAgentComments);
            return lentAgentComments;
        }
    }
}
