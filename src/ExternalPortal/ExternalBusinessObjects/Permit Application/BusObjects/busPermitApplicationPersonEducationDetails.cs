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
    public partial class busPermitApplicationPersonEducationDetails : busBase
    {
        public busPermitApplicationPersonEducationDetails()
        {
            idoBase = new cdoPermitApplicationPersonEducationDetails();
        }


        [DataMember]
        public cdoPermitApplicationPersonEducationDetails idoBase { get; set; }
    }
}
