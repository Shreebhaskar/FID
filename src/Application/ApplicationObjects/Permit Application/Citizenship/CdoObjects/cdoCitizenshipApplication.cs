using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplication : doCitizenshipApplication
    {
        public cdoCitizenshipApplication()
        {
            citizenship_age_type_id = 4077;
            permit_subtype_id = 4078;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string citizenship_age_type_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string permit_subtype_description { get; set; }

        [DataMember]
        public string uploaded_by_full_name { get; set; }
    }
}
