using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    public class cdoEmployerRegistration : doEmployerRegistration
    {
        public cdoEmployerRegistration()
        {
            organization_type_id = EmployerRegistrationConstants.EmployerRegistration.organization_type_id;
            industry_type_id = EmployerRegistrationConstants.EmployerRegistration.industry_type_id;
            status_id = EmployerRegistrationConstants.EmployerRegistration.status_id;
            has_foreign_shareholder = MasterConstants.NoConst;
            registration_printed = MasterConstants.NoConst;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string organization_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string industry_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

        public bool bln_show_self_assign_btn { get; set; }

        [DataMember]
        public bool bln_show_re_assign_btn { get; set; }

        [DataMember]
        public bool read_only { get; set; }

        [DataMember]
        public bool full_access { get; set; }

        [DataMember]
        public bool bln_is_assigned_officer { get; set; }
		
		[DataMember]
        public long Folder_Id { get; set; }
    }
}
