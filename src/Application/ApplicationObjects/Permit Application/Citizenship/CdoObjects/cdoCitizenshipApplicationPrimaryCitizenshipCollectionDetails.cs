using System.Runtime.Serialization;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationPrimaryCitizenshipCollectionDetails : doCitizenshipApplicationPrimaryCitizenshipCollectionDetails
    {
        public cdoCitizenshipApplicationPrimaryCitizenshipCollectionDetails()
        {
            citizenship_collection_details_id = 4081;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string citizenship_collection_details_description { get; set; }

    }
}
