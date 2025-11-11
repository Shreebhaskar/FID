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
    [ITGTable(TableName = "APP_AGENT_REGISTRATION_CONTACT")]
    public class doAgentRegistrationContact : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "AGENT_REGISTRATION_CONTACT_ID", IsPrimary = true, IsIdentity = true)]
        public long agent_registration_contact_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "AGENT_REGISTRATION_ID")]
        public long agent_registration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_FIRST_NAME")]
        public string contact_first_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_SUR_NAME")]
        public string contact_sur_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_MAIL_ID")]
        public string contact_mail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_PHONE_NUMBER")]
        public string contact_phone_number { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_DESIGNATION")]
        public string contact_designation { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ADDRESS_ID")]
        public long address_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
