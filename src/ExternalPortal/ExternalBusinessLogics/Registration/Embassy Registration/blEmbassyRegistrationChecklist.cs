using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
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
    public class blEmbassyRegistrationChecklist : blBase
    {
        public blEmbassyRegistrationChecklist(busEmbassyRegistrationChecklist abusEmbassyRegistrationChecklist) : base(abusEmbassyRegistrationChecklist)
        {
            ibusEmbassyRegistrationChecklist = abusEmbassyRegistrationChecklist;
            iDLBase = new dlBase(abusEmbassyRegistrationChecklist.idoBase);
        }

        public override busBase BeforeSave()
        {

            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        [DataMember]
        public busEmbassyRegistrationChecklist ibusEmbassyRegistrationChecklist { get; private set; }
    }
}
