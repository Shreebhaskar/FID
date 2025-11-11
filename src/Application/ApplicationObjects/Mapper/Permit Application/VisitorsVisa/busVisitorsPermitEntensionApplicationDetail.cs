using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsPermitEntensionApplicationDetail
    {
        public void GetBus(entVisitorsPermitEntensionApplicationDetail aentVisitorsPermitEntensionApplicationDetail)
        {
            Mapper.GetBus(aentVisitorsPermitEntensionApplicationDetail, this.idoBase);
        }

        public entVisitorsPermitEntensionApplicationDetail GetProto()
        {
            entVisitorsPermitEntensionApplicationDetail lentVisitorsPermitEntensionApplicationDetail = new entVisitorsPermitEntensionApplicationDetail();
            Mapper.GetProto(this.idoBase, lentVisitorsPermitEntensionApplicationDetail);

            CommonMapper.SetMessages(this, lentVisitorsPermitEntensionApplicationDetail);

            return lentVisitorsPermitEntensionApplicationDetail;
        }
    }
}
