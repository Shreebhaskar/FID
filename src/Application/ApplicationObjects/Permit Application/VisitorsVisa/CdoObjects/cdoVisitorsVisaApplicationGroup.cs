using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoVisitorsVisaApplicationGroup : doVisitorsVisaApplicationGroup
    {
        public cdoVisitorsVisaApplicationGroup()
        {
            natue_of_group_id = 4053;
            status_id = 1;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string natue_of_group_description { get;set;}

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }
    }
}

