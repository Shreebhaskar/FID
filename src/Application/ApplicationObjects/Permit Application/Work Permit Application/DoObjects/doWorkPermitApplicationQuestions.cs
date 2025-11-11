using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;

namespace  ApplicationObjects
 {
    [DataContract]
[Serializable]
[ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_QUESTIONS")]
public class doWorkPermitApplicationQuestions : doBase
{
    [DataMember]
    [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_QUESTIONS_ID", IsPrimary = true, IsIdentity = true)]
    public long work_permit_application_questions_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "WORK_PERMIT_application_id")]
    public long work_permit_application_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "PERMIT_MASTER_QUESTIONS_ID")]
    public long permit_master_questions_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "QUESTIONS")]
    public string questions { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "ANSWER")]
    public string answer { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "IS_MANDATORY")]
    public string is_mandatory { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "COMMENTS")]
    public string comments { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "OLD_VALUE")]
    public string old_value { get; set; }

}
}
