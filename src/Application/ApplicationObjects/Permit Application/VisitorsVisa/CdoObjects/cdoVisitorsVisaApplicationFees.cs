using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoVisitorsVisaApplicationFees : doVisitorsVisaApplicationFees
    {
        public cdoVisitorsVisaApplicationFees()
        {

        }

        [DataMember]
        public string Fee_Type { get; set; }

        [DataMember]
        public string Mandatory { get; set; }
    }
}
