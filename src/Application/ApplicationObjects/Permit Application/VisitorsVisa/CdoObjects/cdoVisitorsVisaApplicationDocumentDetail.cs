using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoVisitorsVisaApplicationDocumentDetail : doVisitorsVisaApplicationDocumentDetail
    {
        public cdoVisitorsVisaApplicationDocumentDetail()
        {
            document_status_id = 4025;
        }
        [DataMember]
        [ITGConfigValueDescription]

        public string document_status_description { get; set; }
        [DataMember]
        public string changed_by_full_name { get; set; }

        [DataMember]
        public string str_expiry_comment  { get; set; }
    }
}
