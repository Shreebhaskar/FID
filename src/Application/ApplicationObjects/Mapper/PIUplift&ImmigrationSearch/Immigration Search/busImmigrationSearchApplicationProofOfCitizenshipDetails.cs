using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationProofOfCitizenshipDetails 
    {
        public void GetBus(entImmigrationSearchApplicationProofOfCitizenshipDetails aentImmigrationSearchApplicationProofOfCitizenshipDetails)
        {
            Mapper.GetBus(aentImmigrationSearchApplicationProofOfCitizenshipDetails, this.idoBase);
        }

        public entImmigrationSearchApplicationProofOfCitizenshipDetails GetProto()
        {
            entImmigrationSearchApplicationProofOfCitizenshipDetails lentImmigrationSearchApplicationProofOfCitizenshipDetails = new entImmigrationSearchApplicationProofOfCitizenshipDetails();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicationProofOfCitizenshipDetails);
            CommonMapper.SetMessages(this, lentImmigrationSearchApplicationProofOfCitizenshipDetails);

            return lentImmigrationSearchApplicationProofOfCitizenshipDetails;
        }

        public entImmigrationSearchApplicationProofOfCitizenshipDetailsList GetProto(List<busImmigrationSearchApplicationProofOfCitizenshipDetails> lstbusImmigrationSearchApplicationProofOfCitizenshipDetails, busImmigrationSearchApplicationProofOfCitizenshipDetails abusImmigrationSearchApplicationProofOfCitizenshipDetails)
        {
            entImmigrationSearchApplicationProofOfCitizenshipDetailsList lentImmigrationSearchApplicationProofOfCitizenshipDetailsList = new entImmigrationSearchApplicationProofOfCitizenshipDetailsList();
            foreach (busImmigrationSearchApplicationProofOfCitizenshipDetails lbusImmigrationSearchApplicationProofOfCitizenshipDetails in lstbusImmigrationSearchApplicationProofOfCitizenshipDetails)
            {
                lentImmigrationSearchApplicationProofOfCitizenshipDetailsList.PlstentImmigrationSearchApplicationProofOfCitizenshipDetails.Add(lbusImmigrationSearchApplicationProofOfCitizenshipDetails.GetProto());
            }

            CommonMapper.SetMessages(abusImmigrationSearchApplicationProofOfCitizenshipDetails, lentImmigrationSearchApplicationProofOfCitizenshipDetailsList);
            return lentImmigrationSearchApplicationProofOfCitizenshipDetailsList;
        }
    }
}
