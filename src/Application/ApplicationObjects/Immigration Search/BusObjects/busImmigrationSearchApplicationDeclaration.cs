using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationDeclaration : busBase
    {
        public busImmigrationSearchApplicationDeclaration()
        {
            idoBase = new cdoImmigrationSearchApplicationDeclaration();
        }

        [DataMember]
        public cdoImmigrationSearchApplicationDeclaration idoBase { get; set; }
    }
}
