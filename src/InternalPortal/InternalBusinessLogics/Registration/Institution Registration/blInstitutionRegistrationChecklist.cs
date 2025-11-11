using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blInstitutionRegistrationChecklist : blBase
    {
        public blInstitutionRegistrationChecklist(busInstitutionRegistrationChecklist abusInstitutionRegistrationChecklist) : base(abusInstitutionRegistrationChecklist)
        {
            ibusInstitutionRegistrationChecklist = abusInstitutionRegistrationChecklist;
            iDLBase = new dlBase(abusInstitutionRegistrationChecklist.idoBase);
        }

        [DataMember]
        public busInstitutionRegistrationChecklist ibusInstitutionRegistrationChecklist { get; private set; }
    }
}
