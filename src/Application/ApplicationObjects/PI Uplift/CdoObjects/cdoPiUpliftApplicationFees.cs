using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoPiUpliftApplicationFees : doPiUpliftApplicationFees
    {
        public cdoPiUpliftApplicationFees()
        {

        }

        [DataMember]
        public string Fee_Type { get; set; }

        [DataMember]
        public string Mandatory { get; set; }
    }
}
