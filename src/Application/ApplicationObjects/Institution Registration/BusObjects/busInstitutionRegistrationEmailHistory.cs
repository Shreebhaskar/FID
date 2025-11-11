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
    public partial class busInstitutionRegistrationEmailHistory : busBase
    {
        public busInstitutionRegistrationEmailHistory()
        {
            idoBase = new cdoInstitutionRegistrationEmailHistory();
            ientCommunicationTracking=new entCommunicationTracking();
        }


        [DataMember]
        public cdoInstitutionRegistrationEmailHistory idoBase { get; set; }

        [DataMember]
        public entCommunicationTracking ientCommunicationTracking { get; set; }
    }
}
