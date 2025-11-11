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
    public class blInstitutionRegistrationChecklist : blBase
    {
        public blInstitutionRegistrationChecklist(busInstitutionRegistrationChecklist abusInstitutionRegistrationChecklist) : base(abusInstitutionRegistrationChecklist)
        {
            ibusInstitutionRegistrationChecklist = abusInstitutionRegistrationChecklist;
            iDLBase = new dlBase(abusInstitutionRegistrationChecklist.idoBase);
        }

        public override busBase BeforeSave()
        {

            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        [DataMember]
        public busInstitutionRegistrationChecklist ibusInstitutionRegistrationChecklist { get; private set; }
    }
}
