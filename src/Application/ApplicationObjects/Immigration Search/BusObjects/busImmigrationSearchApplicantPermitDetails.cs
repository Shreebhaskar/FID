using System.Runtime.Serialization;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicantPermitDetails : busBase
    {
        public busImmigrationSearchApplicantPermitDetails()
        {
            idoBase = new cdoImmigrationSearchApplicantPermitDetails();
        }

        [DataMember]
        public cdoImmigrationSearchApplicantPermitDetails idoBase { get; set; }
    }
}
