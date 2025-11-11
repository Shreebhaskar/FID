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
    public partial class busInstitutionRegistrationNotes : busBase
    {
        public busInstitutionRegistrationNotes()
        {
            idoBase = new cdoInstitutionRegistrationNotes();
            ilstbusInstitutionRegistrationNotesRejectionReason = new List<busInstitutionRegistrationNotesRejectionReason>();
        }


        [DataMember]
        public cdoInstitutionRegistrationNotes idoBase { get; set; }

        [DataMember]
        public List<entDDLClass> iDDLStatus { get; set; }

        [DataMember]
        public List<busInstitutionRegistrationNotesRejectionReason> ilstbusInstitutionRegistrationNotesRejectionReason { get; set; }

       
    }
}
