using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using ApplicationConstants;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoPermitApplicationRecommendation : doPermitApplicationRecommendation
    {
        public cdoPermitApplicationRecommendation()
        {
            stage_id = PermitApplicationConstants.PermitApplication.permit_application_stage_id;
            status_id = PermitApplicationConstants.PermitApplication.permit_application_status_id;
            current_action_id = PermitApplicationConstants.PermitApplication.permit_application_next_action_id;
            recommendation_id = PermitApplicationConstants.PermitApplication.permit_application_recommondation_id;
            next_action_id = PermitApplicationConstants.PermitApplication.permit_application_next_action_id;
            recommended_for_id = PermitApplicationConstants.PermitApplication.recommended_for_id;
            parent_recommendation_id = PermitApplicationConstants.PermitApplication.permit_application_recommondation_id;
            permit_validity_type_id = PermitApplicationConstants.PermitApplication.permit_validity_type_id;
            is_recommendation_completed = MasterConstants.NoConst;
            is_remark_to_be_in_letter = MasterConstants.NoConst;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string stage_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string current_action_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string recommendation_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string next_action_description { get; set; }

        [DataMember]
        public string next_officer_full_name{ get; set; }

        [DataMember]
        public string current_officer_full_name { get; set; }

        [DataMember]
        public string entered_by_full_name { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string parent_recommendation_description { get; set; }

        
    }
}
