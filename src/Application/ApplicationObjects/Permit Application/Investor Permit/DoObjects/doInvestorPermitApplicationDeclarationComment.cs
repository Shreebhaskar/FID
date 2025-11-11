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
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_DECLARATION_COMMENT")]
    public class doInvestorPermitApplicationDeclarationComment : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_DECLARATION_COMMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_declaration_comment_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long investor_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NAME_OF_DECLARATION_PERSON")]
        public string name_of_declaration_person { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POSITION_IN_ORGANIZATION")]
        public string position_in_organization { get; set; }

    }
}
