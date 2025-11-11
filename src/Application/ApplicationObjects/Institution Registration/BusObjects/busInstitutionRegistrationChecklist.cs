using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busInstitutionRegistrationChecklist : busBase
    {
        public busInstitutionRegistrationChecklist()
        {
            idoBase = new cdoInstitutionRegistrationChecklist();
        }


        [DataMember]
        public cdoInstitutionRegistrationChecklist idoBase { get; set; }
    }
}
