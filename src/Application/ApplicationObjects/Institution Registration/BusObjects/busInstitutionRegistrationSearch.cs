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
    public partial class busInstitutionRegistrationSearch : busBase
    {
        public busInstitutionRegistrationSearch()
        {
            idoBase = new cdoInstitutionRegistrationSearch();
        }


        [DataMember]
        public cdoInstitutionRegistrationSearch idoBase { get; set; }
    }
}
