using System.Runtime.Serialization;
using ApplicationConstants;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchApplicationDocumentDetailRejectionReason : doImmigrationSearchApplicationDocumentDetailRejectionReason
    {
        public cdoImmigrationSearchApplicationDocumentDetailRejectionReason()
        {
            reason_id = PermitApplicationConstants.PermitApplication.document_rejection_reason_id;
            is_checked = MasterConstants.NoConst;
        }
        [DataMember]
        public string reason_description { get; set; }
    }
}
