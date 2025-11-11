using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
 
    public partial class busWorkPermitApplicationPersonEducationDetails
    {
        public void GetBus(entWorkPermitApplicationPersonEducationDetails aentWorkPermitApplicationPersonEducationDetails)
        {
            Mapper.GetBus(aentWorkPermitApplicationPersonEducationDetails, this.idoBase);
        }

        public entWorkPermitApplicationPersonEducationDetails GetProto()
        {
            entWorkPermitApplicationPersonEducationDetails lentWorkPermitApplicationPersonEducationDetails = new entWorkPermitApplicationPersonEducationDetails();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPersonEducationDetails);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPersonEducationDetails);
            return lentWorkPermitApplicationPersonEducationDetails;
        }

        public entWorkPermitApplicationPersonEducationDetailsList GetProto(List<busWorkPermitApplicationPersonEducationDetails> lstbusWorkPermitApplicationPersonEducationDetails)
        {
            entWorkPermitApplicationPersonEducationDetailsList lentWorkPermitApplicationPersonEducationDetailsList = new entWorkPermitApplicationPersonEducationDetailsList();
            foreach (busWorkPermitApplicationPersonEducationDetails lbusWorkPermitApplicationPersonEducationDetails in lstbusWorkPermitApplicationPersonEducationDetails)
            {
                lentWorkPermitApplicationPersonEducationDetailsList.PlstentWorkPermitApplicationPersonEducationDetails.Add(lbusWorkPermitApplicationPersonEducationDetails.GetProto());
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPersonEducationDetailsList);
            return lentWorkPermitApplicationPersonEducationDetailsList;
        }
    }
}
