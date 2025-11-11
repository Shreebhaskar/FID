using ApplicationConstants;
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
    public class cdoPermitApplicationChecklist : doPermitApplicationChecklist
    {
        public cdoPermitApplicationChecklist()
        {
            is_checked = MasterConstants.NoConst;
            checklist_type_id = PermitApplicationConstants.PermitApplication.Check_List_type_id;
            checklist_for_id = PermitApplicationConstants.PermitApplication.Check_List_For_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string checklist_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string checklist_for_description { get; set; }
    }
}
