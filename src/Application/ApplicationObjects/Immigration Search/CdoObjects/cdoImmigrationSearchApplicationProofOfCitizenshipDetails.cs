using System.Runtime.Serialization;
using ApplicationConstants;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchApplicationProofOfCitizenshipDetails : doImmigrationSearchApplicationProofOfCitizenshipDetails
    {
        public cdoImmigrationSearchApplicationProofOfCitizenshipDetails()
        {
            country_of_citizenship_id = MasterConstants.nationality_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_citizenship_description { get; set; }
    }
}
