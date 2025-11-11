using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationDeclaration : busBase
    {
        public busCitizenshipApplicationDeclaration()
        {
            idoBase = new cdoCitizenshipApplicationDeclaration();
        }

        [DataMember]
        public cdoCitizenshipApplicationDeclaration idoBase { get; set; }
    }
}
