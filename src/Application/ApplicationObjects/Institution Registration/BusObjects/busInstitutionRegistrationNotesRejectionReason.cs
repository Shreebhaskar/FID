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
    public partial class busInstitutionRegistrationNotesRejectionReason : busBase
    {
        public busInstitutionRegistrationNotesRejectionReason()
        {
            idoBase = new cdoInstitutionRegistrationNotesRejectionReason();
        }

        [DataMember]
        public cdoInstitutionRegistrationNotesRejectionReason idoBase { get; set; }
    }
}
