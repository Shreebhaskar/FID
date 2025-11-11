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
[ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_CHARACTOR_DECLARATION_COMMENT")]
public class doWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment : doBase
{
    [DataMember]
    [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_CHARACTOR_DECLARATION_ID", IsPrimary = true, IsIdentity = true)]
    public long work_permit_application_primary_applicant_charactor_declaration_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
    public long work_permit_application_primary_applicant_detail_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "COMMENTS")]
    public string comments { get; set; }

}
}
