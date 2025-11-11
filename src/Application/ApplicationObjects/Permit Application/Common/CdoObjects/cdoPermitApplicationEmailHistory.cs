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
    public class cdoPermitApplicationEmailHistory : doPermitApplicationEmailHistory
    {
        public cdoPermitApplicationEmailHistory()
        {
            status_id = PermitApplicationConstants.PermitApplication.permit_application_status_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }
    }
}
