using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicationCharactorDeclaration : doCitizenshipApplicationCharactorDeclaration
    {
        public cdoCitizenshipApplicationCharactorDeclaration()
        {
            declaration_for_id = 4010;
            declaration_type_id = 4010;
        }


        [DataMember]
        [ITGConfigValueDescription]
        public string declaration_for_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string declaration_type_description { get; set; }
    }
}
