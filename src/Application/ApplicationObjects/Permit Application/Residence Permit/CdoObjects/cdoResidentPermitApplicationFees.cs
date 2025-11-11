using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoResidentPermitApplicationFees : doResidentPermitApplicationFees
    {
        public cdoResidentPermitApplicationFees() 
        { 

        }
        [DataMember]
        public string Fee_Type { get; set; }

        [DataMember]
        public string Mandatory { get; set; }

        [DataMember]
        public string declaration_for_value { get; set; }
    }
}
