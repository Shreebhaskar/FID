using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoStudyPermitApplicationFees : doStudyPermitApplicationFees
    {
        public cdoStudyPermitApplicationFees()
        {

        }

        [DataMember]
        public string Fee_Type { get; set; }

        [DataMember]
        public string Mandatory { get; set; }
    }
}
