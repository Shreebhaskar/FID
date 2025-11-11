using System.Runtime.Serialization;

namespace DMSRestAPIIntegration
{
    [Serializable]
    [DataContract]
    public class busIndiceValue
    {
        public busIndiceValue()
        {

        }

        [DataMember]
        public string document_no { get; set; }

        [DataMember]
        public DateTime? expiry_date { get; set; }

    }
}
