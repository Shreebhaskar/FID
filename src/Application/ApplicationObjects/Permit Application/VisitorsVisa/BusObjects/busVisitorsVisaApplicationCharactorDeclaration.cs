using Galaxy.BaseObjects;
using Galaxy.Workflow.Runtime;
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
    public partial class busVisitorsVisaApplicationCharactorDeclaration : busBase
    {
        public busVisitorsVisaApplicationCharactorDeclaration()
        {
            idoBase = new cdoVisitorsVisaApplicationCharactorDeclaration();
        }

        [DataMember]
        public cdoVisitorsVisaApplicationCharactorDeclaration idoBase { get; set; }
    }
}
