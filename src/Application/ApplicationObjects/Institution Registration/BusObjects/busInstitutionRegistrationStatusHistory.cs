using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busInstitutionRegistrationStatusHistory : busBase
    {
        public busInstitutionRegistrationStatusHistory()
        {
            idoBase = new cdoInstitutionRegistrationStatusHistory();
        }


        [DataMember]
        public cdoInstitutionRegistrationStatusHistory idoBase { get; set; }
    }
}
