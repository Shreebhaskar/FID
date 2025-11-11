using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryCitizenshipCollectionDetails
    {
        public void GetBus(entCitizenshipApplicationPrimaryCitizenshipCollectionDetails aentCitizenshipApplicationPrimaryCitizenshipCollectionDetails)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryCitizenshipCollectionDetails, this.idoBase);

            if (aentCitizenshipApplicationPrimaryCitizenshipCollectionDetails.PlstentCitizenshipGuardianDocuments != null && aentCitizenshipApplicationPrimaryCitizenshipCollectionDetails.PlstentCitizenshipGuardianDocuments.Count > 0)
            {
                foreach (var obj in aentCitizenshipApplicationPrimaryCitizenshipCollectionDetails.PlstentCitizenshipGuardianDocuments)
                {
                    busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
                    lbusCitizenshipApplicationDocuments.GetBus(obj);
                    if(this.ilstbusCitizenshipApplicationDocuments == null)
                    {
                        this.ilstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
                    }
                    this.ilstbusCitizenshipApplicationDocuments.Add(lbusCitizenshipApplicationDocuments);
                }
            }
        }

        public entCitizenshipApplicationPrimaryCitizenshipCollectionDetails GetProto()
        {
            entCitizenshipApplicationPrimaryCitizenshipCollectionDetails lentCitizenshipApplicationPrimaryCitizenshipCollectionDetails = new entCitizenshipApplicationPrimaryCitizenshipCollectionDetails();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryCitizenshipCollectionDetails);


            if (this.ilstbusCitizenshipApplicationDocuments != null && this.ilstbusCitizenshipApplicationDocuments.Count > 0)
            {
                foreach (busCitizenshipApplicationDocuments obj in this.ilstbusCitizenshipApplicationDocuments)
                {
                    lentCitizenshipApplicationPrimaryCitizenshipCollectionDetails.PlstentCitizenshipGuardianDocuments.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryCitizenshipCollectionDetails);

            return lentCitizenshipApplicationPrimaryCitizenshipCollectionDetails;
        }
    }
}
