using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{
  
    public partial class busEmployerPersonEmployedPositionDetails
    {
        public void GetBus(entEmployerPersonEmployedPositionDetail aentEmployerPersonEmployedPositionDetail)
        {
            Mapper.GetBus(aentEmployerPersonEmployedPositionDetail, this.idoBase);           
        }

        public entEmployerPersonEmployedPositionDetail GetProto()
        {
            entEmployerPersonEmployedPositionDetail lentEmployerPersonEmployedPositionDetail = new entEmployerPersonEmployedPositionDetail();
            Mapper.GetProto(this.idoBase, lentEmployerPersonEmployedPositionDetail);

            CommonMapper.SetMessages(this, lentEmployerPersonEmployedPositionDetail);
            return lentEmployerPersonEmployedPositionDetail;
        }

        public entEmployerPersonEmployedPositionDetailList GetProto(List<busEmployerPersonEmployedPositionDetails> lstbusEmployerPersonEmployedPositionDetails)
        {
            entEmployerPersonEmployedPositionDetailList lentEmployerPersonEmployedPositionDetailList = new entEmployerPersonEmployedPositionDetailList();
            foreach (busEmployerPersonEmployedPositionDetails lbusEmployerPersonEmployedPositionDetails in lstbusEmployerPersonEmployedPositionDetails)
            {
                lentEmployerPersonEmployedPositionDetailList.PlstentEmployerPersonEmployedPositionDetailList.Add(lbusEmployerPersonEmployedPositionDetails.GetProto());
            }

            CommonMapper.SetMessages(this, lentEmployerPersonEmployedPositionDetailList);
            return lentEmployerPersonEmployedPositionDetailList;
        }
    }
}
