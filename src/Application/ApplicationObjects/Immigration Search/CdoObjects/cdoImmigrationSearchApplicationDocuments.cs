using System.Runtime.Serialization;
using ApplicationConstants;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoImmigrationSearchApplicationDocuments : doImmigrationSearchApplicationDocuments
    {
        public cdoImmigrationSearchApplicationDocuments() 
        {
            document_for_id = PermitApplicationConstants.PermitApplication.document_for_id;
            document_type_id = PermitApplicationConstants.PermitApplication.document_type_id;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string document_for_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_type_description { get; set; }

    }
}
