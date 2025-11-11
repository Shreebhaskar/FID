using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearch : busBase
    {
        public busImmigrationSearch()
        {
            idoBase = new cdoImmigrationSearch();
        }

        [DataMember]
        public cdoImmigrationSearch idoBase { get; set; }
    }
}
