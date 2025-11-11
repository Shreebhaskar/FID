using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;

namespace ApplicationObjects
{   
    public partial class busWorkPermitApplicationPrimaryApplicantPreviousPassports
    {
        public void GetBus(entWorkPermitApplicationPrimaryApplicantPreviousPassports aentWorkPermitApplicationPrimaryApplicantPreviousPassports)
        {
            Mapper.GetBus(aentWorkPermitApplicationPrimaryApplicantPreviousPassports, this.idoBase);
        }

        public entWorkPermitApplicationPrimaryApplicantPreviousPassports GetProto()
        {
            entWorkPermitApplicationPrimaryApplicantPreviousPassports lentWorkPermitApplicationPrimaryApplicantPreviousPassports = new entWorkPermitApplicationPrimaryApplicantPreviousPassports();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationPrimaryApplicantPreviousPassports);

            CommonMapper.SetMessages(this, lentWorkPermitApplicationPrimaryApplicantPreviousPassports);
            return lentWorkPermitApplicationPrimaryApplicantPreviousPassports;
        }
    }
}
