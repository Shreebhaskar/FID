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
    public partial class busInstitutionRegistrationDocumentRejectionReason : busBase
    {
        public busInstitutionRegistrationDocumentRejectionReason()
        {
            idoBase = new cdoInstitutionRegistrationDocumentRejectionReason();
        }

        [DataMember]
        public cdoInstitutionRegistrationDocumentRejectionReason idoBase { get; set; }
    }
}
