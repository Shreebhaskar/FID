using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationDeclaration : busBase
    {
        public busPiUpliftApplicationDeclaration()
        {
            idoBase = new cdoPiUpliftApplicationDeclaration();
        }
        [DataMember]

        public cdoPiUpliftApplicationDeclaration idoBase { get; set; }
    }
}
