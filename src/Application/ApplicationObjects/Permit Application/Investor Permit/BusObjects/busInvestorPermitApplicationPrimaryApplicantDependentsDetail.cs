using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationPrimaryApplicantDependentsDetail : busBase
    {
        public busInvestorPermitApplicationPrimaryApplicantDependentsDetail()
        {
            idoBase = new cdoInvestorPermitApplicationPrimaryApplicantDependentsDetail();
            ilstbusInvestorPermitApplicationDocuments = new List<busInvestorPermitApplicationDocuments>();
            ibusInvestorPermitApplicationDependentCharactorDeclarationComment=new busInvestorPermitApplicationDependentCharactorDeclarationComment();
            ilstbusInvestorPermitApplicationCharacterDeclaration = new List<busInvestorPermitApplicationCharacterDeclaration>(); 



        }

        [DataMember]
        public cdoInvestorPermitApplicationPrimaryApplicantDependentsDetail idoBase { get; set; }

        [DataMember]
        public List<busInvestorPermitApplicationDocuments> ilstbusInvestorPermitApplicationDocuments { get; set; }

        [DataMember]
        public busInvestorPermitApplicationDependentCharactorDeclarationComment ibusInvestorPermitApplicationDependentCharactorDeclarationComment { get; set; }


        [DataMember]
        public List<busInvestorPermitApplicationCharacterDeclaration> ilstbusInvestorPermitApplicationCharacterDeclaration { get; set; }
    }
}
