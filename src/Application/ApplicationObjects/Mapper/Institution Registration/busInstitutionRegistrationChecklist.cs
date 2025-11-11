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
    public partial class busInstitutionRegistrationChecklist
    {
        public void GetBus(entInstitutionRegistrationChecklist aentInstitutionRegistrationChecklist)
        {
            Mapper.GetBus(aentInstitutionRegistrationChecklist, this.idoBase);
        }

        public entInstitutionRegistrationChecklist GetProto()
        {
            entInstitutionRegistrationChecklist lentInstitutionRegistrationChecklist = new entInstitutionRegistrationChecklist();
            Mapper.GetProto(this.idoBase, lentInstitutionRegistrationChecklist);
            CommonMapper.SetMessages(this, lentInstitutionRegistrationChecklist);
            return lentInstitutionRegistrationChecklist;
        }
    }
}
