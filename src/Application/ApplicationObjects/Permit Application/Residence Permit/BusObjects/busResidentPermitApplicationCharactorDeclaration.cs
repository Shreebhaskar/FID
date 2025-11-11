using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationCharactorDeclaration : busBase
    {
        public busResidentPermitApplicationCharactorDeclaration()
        {
            idoBase = new cdoResidentPermitApplicationCharactorDeclaration();


        }

        [DataMember]
        public cdoResidentPermitApplicationCharactorDeclaration idoBase { get; set; }
    }
}
