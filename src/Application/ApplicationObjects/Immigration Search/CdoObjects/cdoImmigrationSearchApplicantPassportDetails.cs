using System.Runtime.Serialization;
using ApplicationConstants;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchApplicantPassportDetails : doImmigrationSearchApplicantPassportDetails
    {
        public cdoImmigrationSearchApplicantPassportDetails()
        {
            nationality_id = MasterConstants.nationality_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string nationality_description { get; set; }
    }
}
