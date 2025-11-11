using System.Runtime.Serialization;
using ApplicationConstants;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchApplicantTravelHistoryDetails : doImmigrationSearchApplicantTravelHistoryDetails
    {
        public cdoImmigrationSearchApplicantTravelHistoryDetails()
        {
            nationality_id = MasterConstants.nationality_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string nationality_description { get; set; }
    }
}
