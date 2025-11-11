using System.Runtime.Serialization;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicantPassportDetails : busBase
    {
        public busImmigrationSearchApplicantPassportDetails()
        {
            idoBase = new cdoImmigrationSearchApplicantPassportDetails();
        }

        [DataMember]
        public cdoImmigrationSearchApplicantPassportDetails idoBase { get; set; }
    }
}
