using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
    public partial class busPermitChangeRequestRemark
    {
        public void GetBus(entPermitChangeRequestRemark aentPermitChangeRequestRemark)
        {
            Mapper.GetBus(aentPermitChangeRequestRemark, this.idoBase);
        }

        public entPermitChangeRequestRemark GetProto()
        {
            entPermitChangeRequestRemark lentPermitChangeRequestRemark = new entPermitChangeRequestRemark();
            Mapper.GetProto(this.idoBase, lentPermitChangeRequestRemark);


            CommonMapper.SetMessages(this, lentPermitChangeRequestRemark);
            return lentPermitChangeRequestRemark;
        }
    }
} 
