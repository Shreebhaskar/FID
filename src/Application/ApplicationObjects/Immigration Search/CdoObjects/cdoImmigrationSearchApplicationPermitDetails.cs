using System.Runtime.Serialization;
using ApplicationConstants;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchApplicationPermitDetails : doImmigrationSearchApplicationPermitDetails
    {
        public cdoImmigrationSearchApplicationPermitDetails()
        {
            permit_type_id = 4004;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_type_description { get; set; }
    }
}
