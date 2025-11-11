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
    public partial class busEmployerRegistrationSearch : busBase
    {
        public busEmployerRegistrationSearch()
        {
            idoBase = new cdoEmployerRegistrationSearch();
        }


        [DataMember]
        public cdoEmployerRegistrationSearch idoBase { get; set; }
    }
}
