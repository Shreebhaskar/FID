using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_ASSISTING_PERSON_DECLARATION_COMMENT")]
    public class doInvestorPermitApplicationAssistingPersonDeclarationComment : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_ASSISTING_PERSON_DECLARATION_COMMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_assisting_person_declaration_comment_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_ASSISTING_PERSON_DETAIL_ID")]
        public long investor_permit_application_assisting_person_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NAME")]
        public string name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMAIL")]
        public string email { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TELEPHONE")]
        public string telephone { get; set; }

    }
}
