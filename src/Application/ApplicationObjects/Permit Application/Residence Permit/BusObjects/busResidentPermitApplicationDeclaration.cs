using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationDeclaration : busBase
    {
        public busResidentPermitApplicationDeclaration()
        {
            idoBase = new cdoResidentPermitApplicationDeclaration();


        }

        [DataMember]
        public cdoResidentPermitApplicationDeclaration idoBase { get; set; }
    }
}
