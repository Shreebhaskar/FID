using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryCitizenshipCollectionDetails : busBase
    {
        public busCitizenshipApplicationPrimaryCitizenshipCollectionDetails()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryCitizenshipCollectionDetails();
        }

        [DataMember]
        public cdoCitizenshipApplicationPrimaryCitizenshipCollectionDetails idoBase { get; set; }


        [DataMember]
        public List<busCitizenshipApplicationDocuments> ilstbusCitizenshipApplicationDocuments { get; set; }

    }
}
