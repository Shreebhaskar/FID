using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    public partial class busPermitApplicationNotes : busBase
    {
        public busPermitApplicationNotes()
        {
            idoBase = new cdoPermitApplicationNotes();
        }


        [DataMember]
        public cdoPermitApplicationNotes idoBase { get; set; }
    }
}
