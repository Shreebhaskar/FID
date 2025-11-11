using System.Runtime.Serialization;
using ApplicationConstants;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchApplicationDocumentDetail : doImmigrationSearchApplicationDocumentDetail
    {
        public cdoImmigrationSearchApplicationDocumentDetail()
        {
            document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string document_status_description { get; set; }

        [DataMember]
        public string changed_by_full_name { get; set; }

        [DataMember]
        public string str_expiry_comment { get; set; }
    }
}
