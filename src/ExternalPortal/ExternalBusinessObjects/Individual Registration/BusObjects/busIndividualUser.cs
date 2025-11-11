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
    public class busIndividualUser : busBase
    {
        public busIndividualUser()
        {
            idoBase = new cdoIndividualUser();
        }


        [DataMember]
        public cdoIndividualUser idoBase { get; set; }
    }
}
