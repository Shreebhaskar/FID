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
    public class blResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails(busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails abusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails) : base(abusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails)
        {
            ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = abusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails;
            iDLBase = new dlBase(ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails ibusResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails { get; private set; }
    }
}
