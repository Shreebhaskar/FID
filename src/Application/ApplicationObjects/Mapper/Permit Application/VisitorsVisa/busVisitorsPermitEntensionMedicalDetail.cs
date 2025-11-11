using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{ 
    public partial class busVisitorsPermitEntensionMedicalDetail
    {
        public void GetBus(entVisitorsPermitEntensionMedicalDetail aentVisitorsPermitEntensionMedicalDetail)
        {
            Mapper.GetBus(aentVisitorsPermitEntensionMedicalDetail, this.idoBase);

            this.ihospitalAdress = new entAddress();
            if (aentVisitorsPermitEntensionMedicalDetail.IhospitalAddress != null)
            {
                this.ihospitalAdress = aentVisitorsPermitEntensionMedicalDetail.IhospitalAddress;
            }
        }

        public entVisitorsPermitEntensionMedicalDetail GetProto()
        {
            entVisitorsPermitEntensionMedicalDetail lentVisitorsPermitEntensionMedicalDetail = new entVisitorsPermitEntensionMedicalDetail();
            Mapper.GetProto(this.idoBase, lentVisitorsPermitEntensionMedicalDetail);


            lentVisitorsPermitEntensionMedicalDetail.IhospitalAddress = new entAddress();
            if (this.ihospitalAdress != null)
            {
                lentVisitorsPermitEntensionMedicalDetail.IhospitalAddress = this.ihospitalAdress;
            }

            CommonMapper.SetMessages(this, lentVisitorsPermitEntensionMedicalDetail);

            return lentVisitorsPermitEntensionMedicalDetail;
        }
    }
}
