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
    public partial class busEmbassyRegistrationDocumentRejectionReason : busBase
    {
        public busEmbassyRegistrationDocumentRejectionReason()
        {
            idoBase = new cdoEmbassyRegistrationDocumentRejectionReason();
        }

        [DataMember]
        public cdoEmbassyRegistrationDocumentRejectionReason idoBase { get; set; }
    }
}
