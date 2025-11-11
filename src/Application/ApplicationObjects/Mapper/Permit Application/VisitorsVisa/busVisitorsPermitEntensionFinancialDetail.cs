using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsPermitEntensionFinancialDetail
    {
        public void GetBus(entVisitorsPermitEntensionFinancialDetail aentVisitorsPermitEntensionFinancialDetail)
        {
            Mapper.GetBus(aentVisitorsPermitEntensionFinancialDetail, this.idoBase);
        }

        public entVisitorsPermitEntensionFinancialDetail GetProto()
        {
            entVisitorsPermitEntensionFinancialDetail lentVisitorsPermitEntensionFinancialDetail = new entVisitorsPermitEntensionFinancialDetail();
            Mapper.GetProto(this.idoBase, lentVisitorsPermitEntensionFinancialDetail);

            CommonMapper.SetMessages(this, lentVisitorsPermitEntensionFinancialDetail);

            return lentVisitorsPermitEntensionFinancialDetail;
        }
    }
}
