using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busCitizenship : busBase
    {
        public busCitizenship()
        {
            idoBase = new cdoCitizenship();
        }

        [DataMember]
        public cdoCitizenship idoBase {  get; set; }
    }
}
