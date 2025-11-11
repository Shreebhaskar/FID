using Galaxy.BaseObjects;
using System;
using System.Runtime.Serialization;

namespace PolicePortal.BusinessObject
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busPolicePortalUploadHistory : busBase
    {
        public busPolicePortalUploadHistory()
        {
            idoBase = new cdoPolicePortalUploadHistory();
        }

        [DataMember]
        public cdoPolicePortalUploadHistory idoBase { get; set; }
    }
}

