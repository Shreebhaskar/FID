using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationAssistingPersonDetail :busBase
    {
        public busInvestorPermitApplicationAssistingPersonDetail()
        {
            idoBase = new cdoInvestorPermitApplicationAssistingPersonDetail();

            ibusInvestorPermitApplicationAssistingPersonDeclarationComment = new busInvestorPermitApplicationAssistingPersonDeclarationComment();
            ilstbusInvestorPermitApplicationAssistingPersonDeclaration = new List<busInvestorPermitApplicationDeclaration>();
        }

        [DataMember]
        public cdoInvestorPermitApplicationAssistingPersonDetail idoBase { get; set; }


        [DataMember]
        public busInvestorPermitApplicationAssistingPersonDeclarationComment ibusInvestorPermitApplicationAssistingPersonDeclarationComment { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationDeclaration> ilstbusInvestorPermitApplicationAssistingPersonDeclaration { get; set; }        
    }
}
