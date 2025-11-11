using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics.Permit_Application.Work_Permit_Application
{
  
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationChecklist : blBase
    {
        public blWorkPermitApplicationChecklist(busWorkPermitApplicationChecklist abusWorkPermitApplicationChecklist) : base(abusWorkPermitApplicationChecklist)
        {
            ibusWorkPermitApplicationChecklist = abusWorkPermitApplicationChecklist;
            iDLBase = new dlBase(abusWorkPermitApplicationChecklist.idoBase);
        }
        [DataMember]
        public busWorkPermitApplicationChecklist ibusWorkPermitApplicationChecklist { get; private set; }

    }
}
