using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoAppealApplicationDocuments : doAppealApplicationDocuments
    {
        public cdoAppealApplicationDocuments()
        {
            document_type_id = 1;
            document_for_id = 2;
        }

        [ITGConfigValueDescription]
        [DataMember]
        public string document_type_description { get; set; }

        [ITGConfigValueDescription]
        [DataMember]
        public string document_for_description { get; set; }

        [DataMember]
        public string uploaded_by_full_name { get; set; }

        [DataMember]
        public DateTime? uploaded_date { get; set; }

        [DataMember]
        public long previous_update_seq { get; set; }
    }
}
