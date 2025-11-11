using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationFees
    {
        public void GetBus(entVisitorsVisaApplicationFees aentVisitorsVisaApplicationFees)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationFees, this.idoBase);
        }


        public entVisitorsVisaApplicationFees GetProto()
        {
            entVisitorsVisaApplicationFees lentVisitorsVisaApplicationFees = new entVisitorsVisaApplicationFees();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationFees);

            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationFees);

            return lentVisitorsVisaApplicationFees;
        }
    }
}
