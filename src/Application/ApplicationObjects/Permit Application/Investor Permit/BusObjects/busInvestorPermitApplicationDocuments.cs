using Galaxy.BaseObjects;
using ITGCommonServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationDocuments : busBase
    {
        public busInvestorPermitApplicationDocuments()
        {
            idoBase = new cdoInvestorPermitApplicationDocuments();
            ilstbusInvestorPermitApplicationDocumentsDetail = new List<busInvestorPermitApplicationDocumentsDetail>();

        }

        [DataMember]
        public cdoInvestorPermitApplicationDocuments idoBase { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationDocumentsDetail> ilstbusInvestorPermitApplicationDocumentsDetail { get; set; }


        [DataMember]
        public entDDLClass ientDDLClass { get; set; }
    }
}
