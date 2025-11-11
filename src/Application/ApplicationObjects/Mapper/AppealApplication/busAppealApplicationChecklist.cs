using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busAppealApplicationCheckList
    {
        public void GetBus(entAppealApplicationCheckList aentAppealApplicationChecklist)
        {
            Mapper.GetBus(aentAppealApplicationChecklist, this.idoBase);
        }

        public entAppealApplicationCheckList GetProto()
        {
            entAppealApplicationCheckList lentAppealApplicationChecklist = new entAppealApplicationCheckList();
            Mapper.GetProto(this.idoBase, lentAppealApplicationChecklist);

            CommonMapper.SetMessages(this, lentAppealApplicationChecklist);
            return lentAppealApplicationChecklist;
        }
    }
}
