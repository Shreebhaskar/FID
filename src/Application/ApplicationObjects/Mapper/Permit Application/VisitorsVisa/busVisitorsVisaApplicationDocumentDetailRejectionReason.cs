using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationDocumentDetailRejectionReason
    {
        public void GetBus(entVisitorsVisaApplicationDocumentDetailRejectionReason aentVisitorsVisaApplicationDocumentDetailRejectionReason)
        {

            Mapper.GetBus(aentVisitorsVisaApplicationDocumentDetailRejectionReason, this.idoBase);
        }

        public entVisitorsVisaApplicationDocumentDetailRejectionReason GetProto()
        {
            entVisitorsVisaApplicationDocumentDetailRejectionReason lentVisitorsVisaApplicationDocumentDetailRejectionReason = new entVisitorsVisaApplicationDocumentDetailRejectionReason();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationDocumentDetailRejectionReason);

            //CommonMapper.SetMessages(this, lentVisitorsVisaApplicationDocumentDetailRejectionReason);

            return lentVisitorsVisaApplicationDocumentDetailRejectionReason;
        }
    }
}
