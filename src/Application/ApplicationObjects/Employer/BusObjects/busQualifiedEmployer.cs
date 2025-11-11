using ApplicationObjects;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busQualifiedEmployer : busBase
    {
        public busQualifiedEmployer()
        {
            idoBase = new cdoQualifiedEmployer();
        }

        [DataMember]
        public cdoQualifiedEmployer idoBase { get; set; }
    }
}
