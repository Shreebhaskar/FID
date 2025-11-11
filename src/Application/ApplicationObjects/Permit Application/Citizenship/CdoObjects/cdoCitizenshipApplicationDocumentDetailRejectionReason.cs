using ApplicationConstants;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationDocumentDetailRejectionReason : doCitizenshipApplicationDocumentDetailRejectionReason
    {
        public cdoCitizenshipApplicationDocumentDetailRejectionReason()
        {
            reason_id = PermitApplicationConstants.PermitApplication.document_rejection_reason_id;
            is_checked = MasterConstants.NoConst;
        }

        [DataMember]
        public string reason_description { get; set; }
    }
}
