
using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busWorkPermitApplicationAuthorisedRecipientDetail
    {
        public void GetBus(entWorkPermitApplicationAuthorisedRecipientDetail aentWorkPermitApplicationAuthorisedRecipientDetail)
        {
            Mapper.GetBus(aentWorkPermitApplicationAuthorisedRecipientDetail, this.idoBase);
        }

        public entWorkPermitApplicationAuthorisedRecipientDetail GetProto()
        {
            entWorkPermitApplicationAuthorisedRecipientDetail lentWorkPermitApplicationAuthorisedRecipientDetail = new entWorkPermitApplicationAuthorisedRecipientDetail();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationAuthorisedRecipientDetail);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationAuthorisedRecipientDetail);
            return lentWorkPermitApplicationAuthorisedRecipientDetail;
        }

    }
}
