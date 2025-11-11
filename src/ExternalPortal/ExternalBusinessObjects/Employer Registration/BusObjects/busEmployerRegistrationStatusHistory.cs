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
    public partial class busEmployerRegistrationStatusHistory : busBase
    {
        public busEmployerRegistrationStatusHistory()
        {
            idoBase = new cdoEmployerRegistrationStatusHistory();
        }


        [DataMember]
        public cdoEmployerRegistrationStatusHistory idoBase { get; set; }
    }
}
