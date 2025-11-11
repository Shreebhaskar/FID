using Galaxy.BaseObjects;
using System.Runtime.Serialization;


namespace PaymentInterface.BusinessObjects
{
    [Serializable]
    [DataContract]
    public partial class busBSPRequestMessage : busBase
    {
        [DataMember]
        public string nar_msgType { get; set; }

        [DataMember]
        public string nar_merTxnTime { get; set; }

        [DataMember]
        public string nar_merBankCode { get; set; }

        [DataMember]
        public string nar_orderNo { get; set; }

        [DataMember]
        public string nar_merId { get; set; }

        [DataMember]
        public string nar_txnCurrency { get; set; }

        [DataMember]
        public string nar_txnAmount { get; set; }

        [DataMember]
        public string nar_remitterEmail { get; set; }

        [DataMember]
        public string nar_remitterMobile { get; set; }

        [DataMember]
        public string nar_cardType { get; set; }

        [DataMember]
        public string nar_checkSum { get; set; }

        [DataMember]
        public string nar_paymentDesc { get; set; }

        [DataMember]
        public string nar_version { get; set; }

        [DataMember]
        public string nar_returnUrl { get; set; }

        [DataMember]
        public string nar_Secure { get; set; }
    }
}
