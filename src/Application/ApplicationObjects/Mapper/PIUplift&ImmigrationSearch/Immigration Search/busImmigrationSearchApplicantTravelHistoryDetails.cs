using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicantTravelHistoryDetails
    {
        public void GetBus(entImmigrationSearchApplicantTravelHistoryDetails aentImmigrationSearchApplicantTravelHistoryDetails)
        {
            Mapper.GetBus(aentImmigrationSearchApplicantTravelHistoryDetails, this.idoBase);
        }

        public entImmigrationSearchApplicantTravelHistoryDetails GetProto()
        {
            entImmigrationSearchApplicantTravelHistoryDetails lentImmigrationSearchApplicantTravelHistoryDetails = new entImmigrationSearchApplicantTravelHistoryDetails();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicantTravelHistoryDetails);
            CommonMapper.SetMessages(this, lentImmigrationSearchApplicantTravelHistoryDetails);

            return lentImmigrationSearchApplicantTravelHistoryDetails;
        }
    }
}
