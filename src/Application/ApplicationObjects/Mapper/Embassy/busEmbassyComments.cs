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
    public partial class busEmbassyComments 
    {
        public void GetBus(entEmbassyComments aentEmbassyComments)
        {
            Mapper.GetBus(aentEmbassyComments, this.idoBase);
        }

        public entEmbassyComments GetProto()
        {
            entEmbassyComments lentEmbassyComments = new entEmbassyComments();
            Mapper.GetProto(this.idoBase, lentEmbassyComments);

            CommonMapper.SetMessages(this, lentEmbassyComments);
            return lentEmbassyComments;
        }
    }
}
