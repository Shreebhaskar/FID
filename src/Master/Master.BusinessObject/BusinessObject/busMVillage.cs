using Galaxy.BaseObjects;
using Master.BusinessObject;
using Master.BusinessObject.CustomDataObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Master.BusinessObject
{
    public partial class busMVillage : busBase
    {
        public busMVillage()
        {
            idoBase = new cdoMVillage();
        }
        [DataMember]
        public cdoMVillage idoBase { get; set; }
    }
}
