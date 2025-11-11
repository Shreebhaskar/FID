using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationAssistingPersonDetail : doCitizenshipApplicationAssistingPersonDetail
    {
        public cdoCitizenshipApplicationAssistingPersonDetail()
        {
            type_of_assisting_id = 4080;
        }


        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_assisting_description { get; set; }
    }
}
