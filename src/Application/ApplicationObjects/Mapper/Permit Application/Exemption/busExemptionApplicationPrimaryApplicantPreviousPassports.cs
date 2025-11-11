using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busExemptionApplicationPrimaryApplicantPreviousPassports
    {
        public void GetBus(entExemptionApplicationPrimaryApplicantPreviousPassports aentExemptionApplicationPrimaryApplicantPreviousPassports)
        {
            Mapper.GetBus(aentExemptionApplicationPrimaryApplicantPreviousPassports, this.idoBase);
        }
        public entExemptionApplicationPrimaryApplicantPreviousPassports GetProto()
        {
            entExemptionApplicationPrimaryApplicantPreviousPassports lentExemptionApplicationPrimaryApplicantPreviousPassports = new entExemptionApplicationPrimaryApplicantPreviousPassports();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationPrimaryApplicantPreviousPassports);
            CommonMapper.SetMessages(this, lentExemptionApplicationPrimaryApplicantPreviousPassports);
            return lentExemptionApplicationPrimaryApplicantPreviousPassports;
        }
    }
}
