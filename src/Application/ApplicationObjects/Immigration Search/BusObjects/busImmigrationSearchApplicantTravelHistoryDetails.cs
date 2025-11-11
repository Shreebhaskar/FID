using System.Runtime.Serialization;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicantTravelHistoryDetails : busBase
    {
        public busImmigrationSearchApplicantTravelHistoryDetails()
        {
            idoBase = new cdoImmigrationSearchApplicantTravelHistoryDetails();
        }

        [DataMember]
        public cdoImmigrationSearchApplicantTravelHistoryDetails idoBase { get; set; }
    }
}
