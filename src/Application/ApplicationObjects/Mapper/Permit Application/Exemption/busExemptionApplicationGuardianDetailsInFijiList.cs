using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{

    public partial class busExemptionApplicationGuardianDetailsInFiji
    {
        public void GetBus(entExemptionApplicationGuardianDetailsInFiji aentExemptionApplicationGuardianDetailsInFiji)
        {
            Mapper.GetBus(aentExemptionApplicationGuardianDetailsInFiji, this.idoBase);

            if (aentExemptionApplicationGuardianDetailsInFiji.PlstbusExemptionApplicationGuardianDocuments != null && aentExemptionApplicationGuardianDetailsInFiji.PlstbusExemptionApplicationGuardianDocuments.Count > 0)
            {
                foreach (var lentExemptionApplicationGuardianDetailsInFiji in aentExemptionApplicationGuardianDetailsInFiji.PlstbusExemptionApplicationGuardianDocuments)
                {
                    busExemptionApplicationDocuments lbusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
                    lbusExemptionApplicationDocuments.GetBus(lentExemptionApplicationGuardianDetailsInFiji);
                    this.ilstbusExemptionApplicationGuardianDocuments.Add(lbusExemptionApplicationDocuments);
                }
            }
            this.ientResidentialAddress = new entAddress();
            if (aentExemptionApplicationGuardianDetailsInFiji.PentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentExemptionApplicationGuardianDetailsInFiji.PentResidentialAddress;
            }
        }
        public entExemptionApplicationGuardianDetailsInFiji GetProto()
        {
            entExemptionApplicationGuardianDetailsInFiji laentExemptionApplicationGuardianDetailsInFiji = new entExemptionApplicationGuardianDetailsInFiji();
            Mapper.GetProto(this.idoBase, laentExemptionApplicationGuardianDetailsInFiji);

            if (this.ilstbusExemptionApplicationGuardianDocuments != null && this.ilstbusExemptionApplicationGuardianDocuments.Count > 0)
            {
                foreach (busExemptionApplicationDocuments obj in this.ilstbusExemptionApplicationGuardianDocuments)
                {
                    laentExemptionApplicationGuardianDetailsInFiji.PlstbusExemptionApplicationGuardianDocuments.Add(obj.GetProto());
                }
            }

            laentExemptionApplicationGuardianDetailsInFiji.PentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                laentExemptionApplicationGuardianDetailsInFiji.PentResidentialAddress = this.ientResidentialAddress;
            }
            CommonMapper.SetMessages(this, laentExemptionApplicationGuardianDetailsInFiji);
            return laentExemptionApplicationGuardianDetailsInFiji;
        }
        public entExemptionApplicationGuardianDetailsInFijiList GetProto(List<busExemptionApplicationGuardianDetailsInFiji> lstbusExemptionApplicationGuardianDetailsInFiji, busExemptionApplicationGuardianDetailsInFiji abusExemptionApplicationGuardianDetailsInFiji)
        {
            entExemptionApplicationGuardianDetailsInFijiList lentExemptionApplicationGuardianDetailsInFijiList = new entExemptionApplicationGuardianDetailsInFijiList();
            foreach (busExemptionApplicationGuardianDetailsInFiji lbusExemptionApplicationGuardianDetailsInFiji in lstbusExemptionApplicationGuardianDetailsInFiji)
            {
                lentExemptionApplicationGuardianDetailsInFijiList.PstentExemptionApplicationGuardianDetailsInFiji.Add(lbusExemptionApplicationGuardianDetailsInFiji.GetProto());
            }

            CommonMapper.SetMessages(abusExemptionApplicationGuardianDetailsInFiji, lentExemptionApplicationGuardianDetailsInFijiList);
            return lentExemptionApplicationGuardianDetailsInFijiList;
        }
    }
}
