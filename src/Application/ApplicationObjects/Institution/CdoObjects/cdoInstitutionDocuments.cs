using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoInstitutionDocuments : doInstitutionDocuments
    {


        public cdoInstitutionDocuments()
        {
            document_type_id = InstitutionConstants.Institution.document_type_id;

            isforForigner = false;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string organization_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string industry_type_description { get; set; }
        [DataMember]

        public string str_expiry_comment;
        [DataMember]

        public bool isforForigner;
        [DataMember]
        [ITGConfigValueDescription]
        public string document_type_description { get; set; }

    }
}
