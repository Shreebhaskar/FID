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
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_DEPENDENT_CHARACTOR_DECLARATION_COMMENT")]
    public class doInvestorPermitApplicationDependentCharactorDeclarationComment : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_DEPENDENT_CHARACTOR_DECLARATION_COMMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_dependent_charactor_declaration_comment_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DEPENDENTS_DETAIL_ID")]
        public long investor_permit_application_primary_applicant_dependents_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }

    }
}
