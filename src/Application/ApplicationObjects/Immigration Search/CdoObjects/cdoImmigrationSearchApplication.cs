using System.Runtime.Serialization;
using ApplicationConstants;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchApplication : doImmigrationSearchApplication
    {
        public cdoImmigrationSearchApplication()
        {
            immigration_search_other_type_id = 4090;
            immigration_search_type_id = 4090;
            exemption_by_desent_qualify_id = 4093;
            dual_citizenship_type_id = MasterConstants.nationality_id;
            source_of_fiji_citizenship_id = 4094;
        }


        [DataMember]
        [ITGConfigValueDescription]
        public string immigration_search_type_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string immigration_search_other_type_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string exemption_by_desent_qualify_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string dual_citizenship_type_description { get; set; }



        [DataMember]
        [ITGConfigValueDescription]
        public string source_of_fiji_citizenship_description { get; set; }
    }
}
