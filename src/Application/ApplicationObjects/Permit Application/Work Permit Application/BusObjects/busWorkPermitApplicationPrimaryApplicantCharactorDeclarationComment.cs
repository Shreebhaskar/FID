using ApplicationObjects.Permit_Application.Work_Permit_Application.CdoObjects;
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
    public partial class busWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment : busBase
    {
        public busWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment()
        {
            idoBase = new cdoWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment();

        }

        [DataMember]
        public cdoWorkPermitApplicationPrimaryApplicantCharactorDeclarationComment idoBase { get; set; }
    }
}
