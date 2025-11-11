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
    [ITGTable(TableName = "APP_EMPLOYER_PERSON_EMPLOYED_POSITION_DETAIL")]
    public class doEmployerPersonEmployedPositionDetails : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_PERSON_EMPLOYED_POSITION_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long employer_person_employed_position_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_EMPLOYER_DETAIL_ID")]
        public long work_permit_application_employer_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_LOCAL")]
        public string is_local { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NUMBER_OF_EMPLOYEE")]
        public long number_of_employee { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POSITION")]
        public string position { get; set; }
    }
}
