using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busEmployerRegistrationEmailHistory : busBase
    {
        public busEmployerRegistrationEmailHistory()
        {
            idoBase = new cdoEmployerRegistrationEmailHistory();
            ientCommunicationTracking=new entCommunicationTracking();
        }


        [DataMember]
        public cdoEmployerRegistrationEmailHistory idoBase { get; set; }

        [DataMember]
        public entCommunicationTracking ientCommunicationTracking { get; set; }
    }
}
