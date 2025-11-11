using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchFees : doImmigrationSearchFees
    {
        public cdoImmigrationSearchFees()
        {
        }

        [DataMember]
        public string Fee_Type { get; set; }

        [DataMember]
        public string Mandatory { get; set; }
    }
}
