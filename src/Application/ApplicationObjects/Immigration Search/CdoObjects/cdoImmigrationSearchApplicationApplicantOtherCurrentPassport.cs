using System.Runtime.Serialization;
using ApplicationConstants;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchApplicationApplicantOtherCurrentPassport : doImmigrationSearchApplicationApplicantOtherCurrentPassport
    {
        public cdoImmigrationSearchApplicationApplicantOtherCurrentPassport()
        {
            country_of_passport_id = MasterConstants.nationality_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string country_of_passport_description { get; set; }
    }
}
