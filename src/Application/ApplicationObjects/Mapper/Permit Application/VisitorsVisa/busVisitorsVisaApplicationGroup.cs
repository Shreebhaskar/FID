using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationGroup
    {
        public void GetBus(entVisitorsVisaApplicationGroup aentVisitorsVisaApplicationGroup)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationGroup, this.idoBase);
        }

        public entVisitorsVisaApplicationGroup GetProto()
        {
            entVisitorsVisaApplicationGroup lentVisitorsVisaApplicationGroup = new entVisitorsVisaApplicationGroup();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationGroup);

           CommonMapper.SetMessages(this, lentVisitorsVisaApplicationGroup);

            return lentVisitorsVisaApplicationGroup;
        }
    }
}
