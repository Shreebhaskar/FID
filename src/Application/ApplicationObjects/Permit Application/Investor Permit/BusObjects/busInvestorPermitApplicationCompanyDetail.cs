using ApplicationEntity;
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
    public partial class busInvestorPermitApplicationCompanyDetail : busBase
    {
        public busInvestorPermitApplicationCompanyDetail()
        {
            idoBase = new cdoInvestorPermitApplicationCompanyDetail();
            ilstbusInvestorPermitApplicationEmployedPersonDetail = new List<busInvestorPermitApplicationEmployedPersonDetail>();
            ilstbusInvestorPermitApplicationInvestmentThreshold = new List<busInvestorPermitApplicationInvestmentThreshold>();
            ilstbusInvestorPermitApplicationDocuments = new List<busInvestorPermitApplicationDocuments>();
            ibusInvestorPermitApplicationEmployerDeclarationSummary = new busInvestorPermitApplicationEmployerDeclarationSummary();


            ientcompanyAddress = new entAddress();
        }

        [DataMember]
        public cdoInvestorPermitApplicationCompanyDetail idoBase { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationEmployedPersonDetail> ilstbusInvestorPermitApplicationEmployedPersonDetail { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationInvestmentThreshold> ilstbusInvestorPermitApplicationInvestmentThreshold { get; set; }
        [DataMember]
        public List<busInvestorPermitApplicationDocuments> ilstbusInvestorPermitApplicationDocuments { get; set; }
        [DataMember]
        public busInvestorPermitApplicationEmployerDeclarationSummary ibusInvestorPermitApplicationEmployerDeclarationSummary { get; set; }

        [DataMember]
        public entAddress ientcompanyAddress { get; set; }


    }
}
