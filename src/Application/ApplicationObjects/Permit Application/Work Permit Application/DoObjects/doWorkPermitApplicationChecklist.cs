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
[ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_CHECKLIST")]
public class doWorkPermitApplicationChecklist : doBase
{
    [DataMember]
    [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_CHECKLIST_ID", IsPrimary = true, IsIdentity = true)]
    public long work_permit_application_checklist_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "WORK_PERMIT_application_id")]
    public long work_permit_application_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "PERMIT_MASTER_CHECKLIST_ID")]
    public long permit_master_checklist_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "CHECKLIST")]
    public string checklist { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "IS_MANDATORY")]
    public string is_mandatory { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "OLD_VALUE")]
    public string old_value { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "CHECKED_BY")]
    public string checked_by { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "CHECK_DATE")]
    public DateTime? check_date { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "GROUP_ID")]
    public long group_id { get; set; }

}
}
