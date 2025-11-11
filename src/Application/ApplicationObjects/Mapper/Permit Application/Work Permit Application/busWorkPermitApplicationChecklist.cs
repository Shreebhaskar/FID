using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{ 
 
    public partial class busWorkPermitApplicationChecklist
    {
        public void GetBus(entWorkPermitApplicationChecklist aentWorkPermitApplicationChecklist)
        {
            Mapper.GetBus(aentWorkPermitApplicationChecklist, this.idoBase);
        }
        public entWorkPermitApplicationChecklist GetProto()
        {
            entWorkPermitApplicationChecklist lentWorkPermitApplicationChecklist = new entWorkPermitApplicationChecklist();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationChecklist);
            CommonMapper.SetMessages(this, lentWorkPermitApplicationChecklist);
            return lentWorkPermitApplicationChecklist;
        }
    }
}
