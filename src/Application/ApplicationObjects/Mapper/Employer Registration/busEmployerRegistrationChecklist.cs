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
    public partial class busEmployerRegistrationChecklist
    {
        public void GetBus(entEmployerRegistrationChecklist aentEmployerRegistrationChecklist)
        {
            Mapper.GetBus(aentEmployerRegistrationChecklist, this.idoBase);
        }

        public entEmployerRegistrationChecklist GetProto()
        {
            entEmployerRegistrationChecklist lentEmployerRegistrationChecklist = new entEmployerRegistrationChecklist();
            Mapper.GetProto(this.idoBase, lentEmployerRegistrationChecklist);
            CommonMapper.SetMessages(this, lentEmployerRegistrationChecklist);
            return lentEmployerRegistrationChecklist;
        }
    }
}
