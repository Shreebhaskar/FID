using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{

    public partial class busExemptionApplicationParentsDetailsInFiji
    {
        public void GetBus(entExemptionApplicationParentsDetailsInFiji aentExemptionApplicationParentsDetailsInFiji)
        {
            Mapper.GetBus(aentExemptionApplicationParentsDetailsInFiji, this.idoBase);

            if (aentExemptionApplicationParentsDetailsInFiji.PlstentExemptionApplicationParentDocuments != null && aentExemptionApplicationParentsDetailsInFiji.PlstentExemptionApplicationParentDocuments.Count > 0)
            {
                foreach (var lentExemptionApplicationParentsDetailsInFiji in aentExemptionApplicationParentsDetailsInFiji.PlstentExemptionApplicationParentDocuments)
                {
                    busExemptionApplicationDocuments lbusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
                    lbusExemptionApplicationDocuments.GetBus(lentExemptionApplicationParentsDetailsInFiji);
                    this.ilstbusExemptionApplicationDocuments.Add(lbusExemptionApplicationDocuments);
                }
            }
        }
        public entExemptionApplicationParentsDetailsInFiji GetProto()
        {
            entExemptionApplicationParentsDetailsInFiji lentExemptionApplicationParentsDetailsInFiji = new entExemptionApplicationParentsDetailsInFiji();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationParentsDetailsInFiji);
            if (this.ilstbusExemptionApplicationDocuments != null && this.ilstbusExemptionApplicationDocuments.Count > 0)
            {
                foreach (busExemptionApplicationDocuments obj in this.ilstbusExemptionApplicationDocuments)
                {
                    lentExemptionApplicationParentsDetailsInFiji.PlstentExemptionApplicationParentDocuments.Add(obj.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentExemptionApplicationParentsDetailsInFiji);
            return lentExemptionApplicationParentsDetailsInFiji;
        }
        public entExemptionApplicationParentsDetailsInFijiList GetProto(List<busExemptionApplicationParentsDetailsInFiji> lstbusExemptionApplicationParentsDetailsInFiji, busExemptionApplicationParentsDetailsInFiji abusExemptionApplicationParentsDetailsInFiji)
        {
            entExemptionApplicationParentsDetailsInFijiList lentExemptionApplicationParentsDetailsInFijiList = new entExemptionApplicationParentsDetailsInFijiList();
            foreach (busExemptionApplicationParentsDetailsInFiji lbusExemptionApplicationParentsDetailsInFiji in lstbusExemptionApplicationParentsDetailsInFiji)
            {
                lentExemptionApplicationParentsDetailsInFijiList.PstentExemptionApplicationParentsDetailsInFiji.Add(lbusExemptionApplicationParentsDetailsInFiji.GetProto());
            }

            CommonMapper.SetMessages(abusExemptionApplicationParentsDetailsInFiji, lentExemptionApplicationParentsDetailsInFijiList);
            return lentExemptionApplicationParentsDetailsInFijiList;
        }
    }
}
