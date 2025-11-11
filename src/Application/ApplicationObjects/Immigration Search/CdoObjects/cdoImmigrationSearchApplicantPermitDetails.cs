using System.Runtime.Serialization;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchApplicantPermitDetails : doImmigrationSearchApplicantPermitDetails
    {
        public cdoImmigrationSearchApplicantPermitDetails()
        {
            permit_type_id = 7008;
            permit_status_id = 7009;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string permit_type_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string permit_status_description { get; set; }
    }
}
