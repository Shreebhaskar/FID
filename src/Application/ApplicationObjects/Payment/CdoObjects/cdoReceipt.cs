using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoReceipt : doReceipt
    {
        public cdoReceipt() 
        {
            payment_mode_id = 5010;
            permit_type_id = PermitApplicationConstants.PermitApplication.permit_type_id;
        }

        [DataMember]
        public string receipt_type { get; set; }
        [DataMember]
        [ITGConfigValueDescription]
        public string payment_mode_description { get; set; }
        [DataMember]
        [ITGConfigValueDescription]
        public string permit_type_description { get; set; }
        [DataMember]
        public string permit_application_no { get; set; }
        [DataMember]
        public long new_permit_application_id { get; set; }
        [DataMember]
        public string nationality_value { get; set; }
        [DataMember]
        public string passport_number { get; set; }
    }
}
