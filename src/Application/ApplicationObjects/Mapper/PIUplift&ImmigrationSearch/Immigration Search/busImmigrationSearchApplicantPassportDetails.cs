using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicantPassportDetails
    {
        public void GetBus(entImmigrationSearchApplicantPassportDetails aentImmigrationSearchApplicantPassportDetails)
        {
            Mapper.GetBus(aentImmigrationSearchApplicantPassportDetails, this.idoBase);
        }

        public entImmigrationSearchApplicantPassportDetails GetProto()
        {
            entImmigrationSearchApplicantPassportDetails lentImmigrationSearchApplicantPassportDetails = new entImmigrationSearchApplicantPassportDetails();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicantPassportDetails);
            CommonMapper.SetMessages(this, lentImmigrationSearchApplicantPassportDetails);

            return lentImmigrationSearchApplicantPassportDetails;
        }
    }
}
