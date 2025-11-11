using Galaxy.BaseObjects;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busReceipt : busBase
    {
        public busReceipt()
        {
            idoBase = new cdoReceipt();
        }

        [DataMember]

        public cdoReceipt idoBase { get; set; }
        [DataMember]
        public entDDL ientDDL { get; set; }
    }
    public class busPermitApplicationReceiptChangeData
    {
        [DataMember]
        public long permit_application_id { get; set; }
        [DataMember]
        public string permit_application_no { get; set; }
        [DataMember]
        public string status_value { get; set; }
        [DataMember]
        public string nationality_value { get; set; }
        [DataMember]
        public string passport_number { get; set; }
    }

}
