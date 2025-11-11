using Galaxy.BaseObjects;
using Master.Entity;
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
    public partial class busWorkPermitApplicationEmployerDetail : busBase
    {
        public busWorkPermitApplicationEmployerDetail()
        {
            idoBase = new cdoWorkPermitApplicationEmployerDetail();
            ibusWorkPermitApplicationEmployerDeclarationSummary= new busWorkPermitApplicationEmployerDeclarationSummary();
            ientAddress = new entAddress();
            ilstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();

            ilsbusLocalEmployerPersonEmployedPositionDetails = new List<busEmployerPersonEmployedPositionDetails>();
            ilsbusExpatriateEmployerPersonEmployedPositionDetails = new List<busEmployerPersonEmployedPositionDetails>();
        }

        [DataMember]
        public cdoWorkPermitApplicationEmployerDetail idoBase { get; set; }
        [DataMember]
        public busWorkPermitApplicationEmployerDeclarationSummary ibusWorkPermitApplicationEmployerDeclarationSummary { get; set; }
        [DataMember]
        public List<busWorkPermitApplicationDocuments> ilstbusWorkPermitApplicationDocuments { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; } 
        
        [DataMember]
        public List<busEmployerPersonEmployedPositionDetails> ilsbusLocalEmployerPersonEmployedPositionDetails { get; set; }

        [DataMember]
        public List<busEmployerPersonEmployedPositionDetails> ilsbusExpatriateEmployerPersonEmployedPositionDetails { get; set; }


    }
}
