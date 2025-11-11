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
    public partial class busEmployerRegistrationDocumentRejectionReason : busBase
    {
        public busEmployerRegistrationDocumentRejectionReason()
        {
            idoBase = new cdoEmployerRegistrationDocumentRejectionReason();
        }

        [DataMember]
        public cdoEmployerRegistrationDocumentRejectionReason idoBase { get; set; }
    }
}
