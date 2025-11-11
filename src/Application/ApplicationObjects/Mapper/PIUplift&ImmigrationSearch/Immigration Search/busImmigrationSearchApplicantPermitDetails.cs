using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicantPermitDetails
    {
        public void GetBus(entImmigrationSearchApplicantPermitDetails aentImmigrationSearchApplicantPermitDetails)
        {
            Mapper.GetBus(aentImmigrationSearchApplicantPermitDetails, this.idoBase);
        }

        public entImmigrationSearchApplicantPermitDetails GetProto()
        {
            entImmigrationSearchApplicantPermitDetails lentImmigrationSearchApplicantPermitDetails = new entImmigrationSearchApplicantPermitDetails();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicantPermitDetails);
            CommonMapper.SetMessages(this, lentImmigrationSearchApplicantPermitDetails);

            return lentImmigrationSearchApplicantPermitDetails;
        }
    }
}
