using Galaxy.BaseObjects;
using PayGalax.BusinessObjects;
using System.Runtime.Serialization;

namespace PaymentInterface.BusinessObjects
{
    [DataContract]
    [Serializable]
    public class busImmigrationPaymentTransaction : busBase
    {
        public busImmigrationPaymentTransaction()
        {
            idoBase = new cdoImmigrationPaymentTransaction();
            ibusProviderMaster = new busProviderMaster();
            ilstbusWalletProviderMaster = new List<busProviderMaster>();
            ilstbusBankProviderMaster = new List<busProviderMaster>();
            ilstbusCardProviderMaster = new List<busProviderMaster>();
        }
        [DataMember]
        public cdoImmigrationPaymentTransaction idoBase { get; set; }

        [DataMember]
        public busProviderMaster ibusProviderMaster { get; set; }
        [DataMember]
        public List<busProviderMaster> ilstbusWalletProviderMaster { get; set; }
        [DataMember]
        public List<busProviderMaster> ilstbusBankProviderMaster { get; set; }
        [DataMember]
        public List<busProviderMaster> ilstbusCardProviderMaster { get; set; }

        [DataMember]
        public busBSPRequestMessage ibusBSPRequestMessage { get; set; }
        [DataMember]
        public busBSPResponceMessage ibusBSPResponceMessage { get; set; }
    }
}
