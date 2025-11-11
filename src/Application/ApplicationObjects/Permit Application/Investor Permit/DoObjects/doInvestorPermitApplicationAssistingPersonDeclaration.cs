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
[ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_DECLARATION")]
public class doInvestorPermitApplicationAssistingPersonDeclaration : doBase
{
    [DataMember]
    [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_ASSISTING_PERSON_DECLARATION_ID", IsPrimary = true, IsIdentity = true)]
    public long investor_permit_application_assisting_person_declaration_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_ASSISTING_PERSON_DETAIL_ID")]
    public long investor_permit_application_assisting_person_detail_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "PERMIT_MASTER_APPLICATION_DECLARATION_ID")]
    public long permit_master_application_declaration_id { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "DECLARATION")]
    public string declaration { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "COMMENTS")]
    public string comments { get; set; }

    [DataMember]
    [ITGColumn(ColumnName = "IS_MANDATORY")]
    public string is_mandatory { get; set; }

   

  

}
}
