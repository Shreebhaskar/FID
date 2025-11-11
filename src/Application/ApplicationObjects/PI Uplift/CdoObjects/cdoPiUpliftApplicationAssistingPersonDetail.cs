using System.Runtime.Serialization;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoPiUpliftApplicationAssistingPersonDetail : doPiUpliftApplicationAssistingPersonDetail
    {
        public cdoPiUpliftApplicationAssistingPersonDetail()
        {
            type_of_assisting_id = 4080;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_assisting_description { get; set; }
    }
}
