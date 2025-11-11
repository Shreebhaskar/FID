using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busEmbassyRegistrationNotes : busBase
    {
        public busEmbassyRegistrationNotes()
        {
            idoBase = new cdoEmbassyRegistrationNotes();
            ilstbusEmbassyRegistrationNotesRejectionReason = new List<busEmbassyRegistrationNotesRejectionReason>();
        }


        [DataMember]
        public cdoEmbassyRegistrationNotes idoBase { get; set; }

        [DataMember]
        public List<entDDLClass> iDDLStatus { get; set; }

        [DataMember]
        public List<busEmbassyRegistrationNotesRejectionReason> ilstbusEmbassyRegistrationNotesRejectionReason { get; set; }

       
    }
}
