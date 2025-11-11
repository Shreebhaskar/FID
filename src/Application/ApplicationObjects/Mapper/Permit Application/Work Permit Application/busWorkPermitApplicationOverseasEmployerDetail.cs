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
  
    public partial class busWorkPermitApplicationOverseasEmployerDetail
    {
        public void GetBus(entWorkPermitApplicationOverseasEmployerDetail aentWorkPermitApplicationOverseasEmployerDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationOverseasEmployerDetail, this.idoBase);
           
            this.ientAddress = new entAddress();
            if (aentWorkPermitApplicationOverseasEmployerDetail.PentAddress != null)
            {
                this.ientAddress = aentWorkPermitApplicationOverseasEmployerDetail.PentAddress;
            }           
        }

        public entWorkPermitApplicationOverseasEmployerDetail GetProto()
        {
            entWorkPermitApplicationOverseasEmployerDetail lentWorkPermitApplicationOverseasEmployerDetail = new entWorkPermitApplicationOverseasEmployerDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationOverseasEmployerDetail);           

            lentWorkPermitApplicationOverseasEmployerDetail.PentAddress = new entAddress();
            if (this.ientAddress != null)
            {
                lentWorkPermitApplicationOverseasEmployerDetail.PentAddress = this.ientAddress;
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationOverseasEmployerDetail);
            return lentWorkPermitApplicationOverseasEmployerDetail;
        }
    }
}
