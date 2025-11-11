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
    public partial class busEmployerComments 
    {
        public void GetBus(entEmployerComments aentEmployerComments)
        {
            Mapper.GetBus(aentEmployerComments, this.idoBase);
        }

        public entEmployerComments GetProto()
        {
            entEmployerComments lentEmployerComments = new entEmployerComments();
            Mapper.GetProto(this.idoBase, lentEmployerComments);

            CommonMapper.SetMessages(this, lentEmployerComments);
            return lentEmployerComments;
        }
    }
}
