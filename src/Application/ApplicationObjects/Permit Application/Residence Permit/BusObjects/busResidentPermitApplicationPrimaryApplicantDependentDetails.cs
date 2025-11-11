using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantDependentDetails : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantDependentDetails()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantDependentDetails();
            ilstbusResidentPermitApplicationDocuments = new List<busResidentPermitApplicationDocuments>();
            ibusResidentPermitApplicationCharactorDeclarationComments = new busResidentPermitApplicationCharactorDeclarationComments();
            ilstbusResidentPermitApplicationCharactorDeclaration = new List<busResidentPermitApplicationCharactorDeclaration>();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantDependentDetails idoBase { get; set; }

        [DataMember]
        public List<busResidentPermitApplicationDocuments> ilstbusResidentPermitApplicationDocuments { get; set; }

        [DataMember]
        public busResidentPermitApplicationCharactorDeclarationComments ibusResidentPermitApplicationCharactorDeclarationComments { get; set; }


        [DataMember]
        public List<busResidentPermitApplicationCharactorDeclaration> ilstbusResidentPermitApplicationCharactorDeclaration { get; set; }

    }
}
