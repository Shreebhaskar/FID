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
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busVisitorsVisaApplicationDocuments : busBase
    {
        public busVisitorsVisaApplicationDocuments() 
        {
            idoBase = new cdoVisitorsVisaApplicationDocuments();
            ilstbusVisitorsVisaApplicationDocumentDetails = new List<busVisitorsVisaApplicationDocumentDetail>();
        }

        [DataMember]
        public cdoVisitorsVisaApplicationDocuments idoBase { get; set; }

        [DataMember]

        public List<busVisitorsVisaApplicationDocumentDetail> ilstbusVisitorsVisaApplicationDocumentDetails { get; set; }


        [DataMember]
        public entDDLClass ientDDLClass { get; set; }
    }
}
