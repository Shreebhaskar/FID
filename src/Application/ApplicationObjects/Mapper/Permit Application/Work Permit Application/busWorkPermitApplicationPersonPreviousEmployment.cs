using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
  
    public partial class busWorkPermitApplicationPersonPreviousEmployment
    {
        public void GetBus(entWorkPermitApplicationPersonPreviousEmployment aentWorkPermitApplicationPersonPreviousEmployment)
        {
            Mapper.GetBus(aentWorkPermitApplicationPersonPreviousEmployment, this.idoBase);
        }

        public entWorkPermitApplicationPersonPreviousEmployment GetProto()
        {
            entWorkPermitApplicationPersonPreviousEmployment lentWorkPermitApplicationPersonPreviousEmployment = new entWorkPermitApplicationPersonPreviousEmployment();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPersonPreviousEmployment);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPersonPreviousEmployment);
            return lentWorkPermitApplicationPersonPreviousEmployment;
        }

        public entWorkPermitApplicationPersonPreviousEmploymentList GetProto(List<busWorkPermitApplicationPersonPreviousEmployment> lstbusWorkPermitApplicationPersonPreviousEmployment)
        {
            entWorkPermitApplicationPersonPreviousEmploymentList lentWorkPermitApplicationPersonPreviousEmploymentList = new entWorkPermitApplicationPersonPreviousEmploymentList();
            foreach (busWorkPermitApplicationPersonPreviousEmployment lbusWorkPermitApplicationPersonPreviousEmployment in lstbusWorkPermitApplicationPersonPreviousEmployment)
            {
                lentWorkPermitApplicationPersonPreviousEmploymentList.PlstentWorkPermitApplicationPersonPreviousEmployment.Add(lbusWorkPermitApplicationPersonPreviousEmployment.GetProto());
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPersonPreviousEmploymentList);
            return lentWorkPermitApplicationPersonPreviousEmploymentList;
        }
    }
}
