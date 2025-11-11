using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{

    [DataContract]
    [Serializable]
    public class blResidentPermitApplicationPrimaryApplicantOtherPassports : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantOtherPassports(busResidentPermitApplicationPrimaryApplicantOtherPassports abusResidentPermitApplicationPrimaryApplicantOtherPassports) : base(abusResidentPermitApplicationPrimaryApplicantOtherPassports)
        {
            ibusResidentPermitApplicationPrimaryApplicantOtherPassports = abusResidentPermitApplicationPrimaryApplicantOtherPassports;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantOtherPassports.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantOtherPassports ibusResidentPermitApplicationPrimaryApplicantOtherPassports { get; private set; }
        public void SaveResidentPermitApplicationPrimaryApplicantOtherPassports()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantOtherPassports != null && ibusResidentPermitApplicationPrimaryApplicantOtherPassports.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception EX)
            {
                ErrorLog.Instance.WriteErrorLog(EX.ToString());
                throw;
            }
        }

    }
}
