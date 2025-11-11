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
    public partial class busEmployerRegistrationNotesRejectionReason : busBase
    {
        public busEmployerRegistrationNotesRejectionReason()
        {
            idoBase = new cdoEmployerRegistrationNotesRejectionReason();
        }

        [DataMember]
        public cdoEmployerRegistrationNotesRejectionReason idoBase { get; set; }
    }
}
