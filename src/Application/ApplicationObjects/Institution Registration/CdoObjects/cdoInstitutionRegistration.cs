using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Microsoft.AspNetCore.Identity.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoInstitutionRegistration : doInstitutionRegistration
    {
        public cdoInstitutionRegistration()
        {
            organization_type_id = InstitutionRegistrationConstants.InstitutionRegistration.organization_type_id;
            industry_type_id = InstitutionRegistrationConstants.InstitutionRegistration.industry_type_id;
            status_id = InstitutionRegistrationConstants.InstitutionRegistration.status_id;
            has_foreign_shareholder = MasterConstants.NoConst;
            registration_printed = MasterConstants.NoConst;
            is_document_uploaded = MasterConstants.NoConst;
            is_listed_institution = MasterConstants.NoConst;

            institution_type_id = InstitutionRegistrationConstants.InstitutionRegistration.institution_type;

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

        [DataMember]
        [ITGIgnoreProto]
        public bool bln_show_self_assign_btn { get; set; }

        [DataMember]
        [ITGIgnoreProto]
        public bool bln_show_re_assign_btn { get; set; }

        //Login user and assign user different
        [DataMember]
        public bool read_only { get; set; }


        //login user and assigne user same full access true
        [DataMember]
        public bool full_access { get; set; }

        [DataMember]
        [ITGIgnoreProto]
        public bool bln_is_assigned_officer { get; set; }

        //[DataMember]
        //public long Folder_Id { get; set; }

        [DataMember]
        public string previous_application_status { get; set; }

        [DataMember]
        public long previous_update_seq { get; set; }

        [DataMember]
        public string str_expiry_comment { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string institution_type_description { get; set; }


    }
}
