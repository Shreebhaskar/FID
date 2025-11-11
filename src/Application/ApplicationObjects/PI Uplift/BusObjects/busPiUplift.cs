using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busPiUplift : busBase
    {
        public busPiUplift()
        {
            idoBase = new cdoPiUplift();
        }

        [DataMember]
        public cdoPiUplift idoBase {  get; set; }
    }
}
