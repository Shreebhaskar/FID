using Galaxy.BaseObjects;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace PolicePortal.BusinessObject
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busPolicePortalUploadDocument : busBase
    {
        public busPolicePortalUploadDocument()
        {
            idoBase = new cdoPolicePortalUploadDocument();
            ientDocumentFile = new entDocumentFile();
            ilstbusPolicePortalUploadHistory = new List<busPolicePortalUploadHistory>();
        }

        [DataMember]
        public cdoPolicePortalUploadDocument idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }


        [DataMember]
        public List<busPolicePortalUploadHistory> ilstbusPolicePortalUploadHistory { get; set; }
    }
}
