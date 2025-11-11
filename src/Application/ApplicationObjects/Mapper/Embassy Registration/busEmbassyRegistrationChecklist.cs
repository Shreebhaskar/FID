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
    public partial class busEmbassyRegistrationChecklist
    {
        public void GetBus(entEmbassyRegistrationChecklist aentEmbassyRegistrationChecklist)
        {
            Mapper.GetBus(aentEmbassyRegistrationChecklist, this.idoBase);
        }

        public entEmbassyRegistrationChecklist GetProto()
        {
            entEmbassyRegistrationChecklist lentEmbassyRegistrationChecklist = new entEmbassyRegistrationChecklist();
            Mapper.GetProto(this.idoBase, lentEmbassyRegistrationChecklist);
            CommonMapper.SetMessages(this, lentEmbassyRegistrationChecklist);
            return lentEmbassyRegistrationChecklist;
        }
    }
}
