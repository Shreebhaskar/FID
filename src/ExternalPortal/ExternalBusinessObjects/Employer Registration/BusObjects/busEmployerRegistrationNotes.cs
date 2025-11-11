using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    public partial class busEmployerRegistrationNotes : busBase
    {
        public busEmployerRegistrationNotes()
        {
            idoBase = new cdoEmployerRegistrationNotes();
        }


        [DataMember]
        public cdoEmployerRegistrationNotes idoBase { get; set; }

        [DataMember]
        public List<entDDLClass> iDDLStatus { get; set; }

       
    }
}
