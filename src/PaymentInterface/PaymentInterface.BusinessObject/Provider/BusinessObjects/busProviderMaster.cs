using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace PaymentInterface.BusinessObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busProviderMaster : busBase
    {
        public busProviderMaster()
        {
            idoBase = new cdoProviderMaster();
            ibusProviderMasterLogo = new busProviderMasterLogo();
            ibusProviderMasterCardType = new busProviderMasterCardType();
            ibusImmigrationProviderAccount = new busImmigrationProviderAccount();
            ilstbusProviderMasterCardType = new List<busProviderMasterCardType>();
        }

        [DataMember]
        public cdoProviderMaster idoBase { get; set; }

        [DataMember]
        public busProviderMasterLogo ibusProviderMasterLogo { get; set; }

        [DataMember]
        public busProviderMasterCardType ibusProviderMasterCardType { get; set; }

        [DataMember]
        public busImmigrationProviderAccount ibusImmigrationProviderAccount { get; set; }

        [DataMember]
        public List<busProviderMasterCardType> ilstbusProviderMasterCardType { get; set; }

    }
}