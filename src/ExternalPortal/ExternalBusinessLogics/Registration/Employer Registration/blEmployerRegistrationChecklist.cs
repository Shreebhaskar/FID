using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmployerRegistrationChecklist : blBase
    {
        public blEmployerRegistrationChecklist(busEmployerRegistrationChecklist abusEmployerRegistrationChecklist) : base(abusEmployerRegistrationChecklist)
        {
            ibusEmployerRegistrationChecklist = abusEmployerRegistrationChecklist;
            iDLBase = new dlBase(abusEmployerRegistrationChecklist.idoBase);
        }

        [DataMember]
        public busEmployerRegistrationChecklist ibusEmployerRegistrationChecklist { get; private set; }
    }
}
