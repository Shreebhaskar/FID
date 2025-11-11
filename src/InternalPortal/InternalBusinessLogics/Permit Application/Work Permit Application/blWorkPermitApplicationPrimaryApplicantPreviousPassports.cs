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
    public class blWorkPermitApplicationPrimaryApplicantPreviousPassports : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantPreviousPassports(busWorkPermitApplicationPrimaryApplicantPreviousPassports abusWorkPermitApplicationPrimaryApplicantPreviousPassports) : base(abusWorkPermitApplicationPrimaryApplicantPreviousPassports)
        {
            ibusWorkPermitApplicationPrimaryApplicantPreviousPassports = abusWorkPermitApplicationPrimaryApplicantPreviousPassports;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantPreviousPassports.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantPreviousPassports ibusWorkPermitApplicationPrimaryApplicantPreviousPassports { get; private set; }
    }
}
