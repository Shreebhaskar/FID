using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoVisitorsVisaApplicationDocuments : doVisitorsVisaApplicationDocuments
    {
        public cdoVisitorsVisaApplicationDocuments()
        {
            document_for_id = 4010;
            document_type_id = 4011;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_for_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_type_description { get; set; }
    }
}
