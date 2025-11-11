using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationCharactorDeclarationComments : busBase
    {
        public busResidentPermitApplicationCharactorDeclarationComments()
        {
            idoBase = new cdoResidentPermitApplicationCharactorDeclarationComments();


        }

        [DataMember]
        public cdoResidentPermitApplicationCharactorDeclarationComments idoBase { get; set; }
    }
}
