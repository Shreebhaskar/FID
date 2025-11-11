using Galaxy.BaseObjects;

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
    public partial class busWorkPermitApplicationPrimaryApplicantDependentsDetail : busBase
    {
        public busWorkPermitApplicationPrimaryApplicantDependentsDetail()
        {
            idoBase = new cdoWorkPermitApplicationPrimaryApplicantDependentsDetail();
            ilstbusWorkPermitApplicationDocuments = new List<busWorkPermitApplicationDocuments>();
            ibusWorkPermitApplicationDependentCharactorDeclarationComment = new busWorkPermitApplicationDependentCharactorDeclarationComment();
            ilstbusWorkPermitApplicationCharactorDeclaration = new List<busWorkPermitApplicationCharactorDeclaration>();
        }

        [DataMember]
        public cdoWorkPermitApplicationPrimaryApplicantDependentsDetail idoBase { get; set; }
        [DataMember]
        public List<busWorkPermitApplicationDocuments> ilstbusWorkPermitApplicationDocuments { get; set; }

        [DataMember]
        public busWorkPermitApplicationDependentCharactorDeclarationComment ibusWorkPermitApplicationDependentCharactorDeclarationComment { get; set; }


        [DataMember]
        public List<busWorkPermitApplicationCharactorDeclaration> ilstbusWorkPermitApplicationCharactorDeclaration { get; set; }
    }
}
