using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{
   
    public partial class busWorkPermitApplicationPrimaryApplicantOtherPassports
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantOtherPassports aentWorkPermitApplicationPrimaryApplicantOtherPassports)
        {
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantOtherPassports, this.idoBase);
        }

        public entWorkPermitApplicationPrimaryApplicantOtherPassports GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantOtherPassports lentWorkPermitApplicationPrimaryApplicantOtherPassports = new entWorkPermitApplicationPrimaryApplicantOtherPassports();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantOtherPassports);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantOtherPassports);
            return lentWorkPermitApplicationPrimaryApplicantOtherPassports;
        }
    }
}
