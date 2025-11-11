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
    public class blEmbassyRegistrationChecklist : blBase
    {
        public blEmbassyRegistrationChecklist(busEmbassyRegistrationChecklist abusEmbassyRegistrationChecklist) : base(abusEmbassyRegistrationChecklist)
        {
            ibusEmbassyRegistrationChecklist = abusEmbassyRegistrationChecklist;
            iDLBase = new dlBase(abusEmbassyRegistrationChecklist.idoBase);
        }

        [DataMember]
        public busEmbassyRegistrationChecklist ibusEmbassyRegistrationChecklist { get; private set; }
    }
}
