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
    public class cdoPermitApplicationRecommendationCheckList : doPermitApplicationRecommendationCheckList
    {
        public cdoPermitApplicationRecommendationCheckList()
        {
            check_list_id = PermitApplicationConstants.PermitApplication.document_type_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string check_list_description {  get; set; }
    }
}
