using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationCharactorDeclaration : busBase
    {
        public busCitizenshipApplicationCharactorDeclaration()
        {
            idoBase = new cdoCitizenshipApplicationCharactorDeclaration();
        }

        [DataMember]

        public cdoCitizenshipApplicationCharactorDeclaration idoBase { get; set; }
    }
}
