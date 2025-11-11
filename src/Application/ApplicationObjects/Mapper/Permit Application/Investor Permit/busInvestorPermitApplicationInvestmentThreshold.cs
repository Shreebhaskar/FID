using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInvestorPermitApplicationInvestmentThreshold
    {

        public void GetBus(entInvestorPermitApplicationInvestmentThreshold aentInvestorPermitApplicationInvestmentThreshold)
        {
            Mapper.GetBus(aentInvestorPermitApplicationInvestmentThreshold, this.idoBase);
        }

        public entInvestorPermitApplicationInvestmentThreshold GetProto()
        {
            entInvestorPermitApplicationInvestmentThreshold lentInvestorPermitApplicationInvestmentThreshold = new entInvestorPermitApplicationInvestmentThreshold();
            Mapper.GetProto(this.idoBase, lentInvestorPermitApplicationInvestmentThreshold);

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationInvestmentThreshold);
            return lentInvestorPermitApplicationInvestmentThreshold;
        }

        public entInvestorPermitApplicationInvestmentThresholdList GetProto(List<busInvestorPermitApplicationInvestmentThreshold> lstbusInvestorPermitApplicationInvestmentThreshold)
        {
            entInvestorPermitApplicationInvestmentThresholdList lentInvestorPermitApplicationInvestmentThresholdList = new entInvestorPermitApplicationInvestmentThresholdList();
            foreach (busInvestorPermitApplicationInvestmentThreshold lbusInvestorPermitApplicationInvestmentThreshold in lstbusInvestorPermitApplicationInvestmentThreshold)
            {
                lentInvestorPermitApplicationInvestmentThresholdList.PlstentInvestorPermitApplicationInvestmentThreshold.Add(lbusInvestorPermitApplicationInvestmentThreshold.GetProto());
            }

            CommonMapper.SetMessages(this, lentInvestorPermitApplicationInvestmentThresholdList);
            return lentInvestorPermitApplicationInvestmentThresholdList;
        }
    }
}
