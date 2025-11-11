using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationPrimaryApplicantOtherPassports : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantOtherPassports(busWorkPermitApplicationPrimaryApplicantOtherPassports abusWorkPermitApplicationPrimaryApplicantOtherPassports) : base(abusWorkPermitApplicationPrimaryApplicantOtherPassports)
        {
            ibusWorkPermitApplicationPrimaryApplicantOtherPassports = abusWorkPermitApplicationPrimaryApplicantOtherPassports;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantOtherPassports.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantOtherPassports ibusWorkPermitApplicationPrimaryApplicantOtherPassports { get; private set; }
    }
}
