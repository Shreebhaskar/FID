using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchApplicantExemptionbyDesentQualify : blBase
    {
        public blImmigrationSearchApplicantExemptionbyDesentQualify(busImmigrationSearchApplicantExemptionbyDesentQualify abusImmigrationSearchApplicantExemptionbyDesentQualify) : base(abusImmigrationSearchApplicantExemptionbyDesentQualify)
        {
            ibusImmigrationSearchApplicantExemptionbyDesentQualify = abusImmigrationSearchApplicantExemptionbyDesentQualify;
            iDLBase = new dlBase(abusImmigrationSearchApplicantExemptionbyDesentQualify.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicantExemptionbyDesentQualify ibusImmigrationSearchApplicantExemptionbyDesentQualify { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
    }
}
