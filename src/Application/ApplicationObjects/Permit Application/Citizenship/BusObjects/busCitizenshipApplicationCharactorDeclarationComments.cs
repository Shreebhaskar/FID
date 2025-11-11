using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationCharactorDeclarationComments : busBase
    {
        public busCitizenshipApplicationCharactorDeclarationComments()
        {
            idoBase = new cdoCitizenshipApplicationCharactorDeclarationComments();
        }

        [DataMember]
        public cdoCitizenshipApplicationCharactorDeclarationComments idoBase { get; set; }  
    }
}
