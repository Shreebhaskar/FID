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
    public class blAppealApplicationChecklist : blBase
    {
        public blAppealApplicationChecklist(busAppealApplicationCheckList abusAppealApplicationChecklist) : base(abusAppealApplicationChecklist)
        {
            ibusAppealApplicationChecklist = abusAppealApplicationChecklist;
            iDLBase = new dlBase(abusAppealApplicationChecklist.idoBase);
        }

        [DataMember]
        public busAppealApplicationCheckList ibusAppealApplicationChecklist { get; private set; }
    }
}
