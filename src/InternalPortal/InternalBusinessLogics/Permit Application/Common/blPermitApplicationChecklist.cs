using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationChecklist : blBase
    {
        public blPermitApplicationChecklist(busPermitApplicationChecklist abusPermitApplicationChecklist) : base(abusPermitApplicationChecklist)
        {
            ibusPermitApplicationChecklist = abusPermitApplicationChecklist;
            iDLBase = new dlBase(abusPermitApplicationChecklist.idoBase);
        }

        [DataMember]
        public busPermitApplicationChecklist ibusPermitApplicationChecklist { get; private set; }
    }
}
