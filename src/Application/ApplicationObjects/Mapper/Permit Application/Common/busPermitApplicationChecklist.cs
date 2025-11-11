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
    public partial class busPermitApplicationChecklist
    {
        public void GetBus(entPermitApplicationChecklist aentPermitApplicationChecklist)
        {
            Mapper.GetBus(aentPermitApplicationChecklist, this.idoBase);
        }

        public entPermitApplicationChecklist GetProto()
        {
            entPermitApplicationChecklist lentPermitApplicationChecklist = new entPermitApplicationChecklist();
            Mapper.GetProto(this.idoBase, lentPermitApplicationChecklist);

            CommonMapper.SetMessages(this, lentPermitApplicationChecklist);
            return lentPermitApplicationChecklist;
        }
    }
}
