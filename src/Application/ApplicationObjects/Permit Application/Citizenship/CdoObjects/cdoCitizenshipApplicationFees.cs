using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationFees : doCitizenshipApplicationFees
    {
        public cdoCitizenshipApplicationFees()
        {

        }

        [DataMember]
        public string Fee_Type { get; set; }

        [DataMember]
        public string Mandatory { get; set; }
    }
}
