using Galaxy.BaseObjects;
using System.Runtime.Serialization;


namespace PaymentInterface.BusinessObjects
{
    [Serializable]
    [DataContract]
    public partial class busBSPResponceMessage : busBase
    {
        [DataMember]
        public string nar_msgType { get; set; }

        [DataMember]
        public string nar_narTxnId { get; set; }

        [DataMember]
        public string nar_narTxnTime { get; set; }

        [DataMember]
        public string nar_merTxnTime { get; set; }

        [DataMember]
        public string nar_orderNo { get; set; }

        [DataMember]
        public string nar_merId { get; set; }

        [DataMember]
        public string nar_txnCurrency { get; set; }

        [DataMember]
        public string nar_txnAmount { get; set; }

        [DataMember]
        public string nar_checkSum { get; set; }

        [DataMember]
        public string nar_remitterName { get; set; }

        [DataMember]
        public string nar_remitterBankId { get; set; }

        [DataMember]
        public string nar_debitAuthCode { get; set; }

        [DataMember]
        public string nar_debitAuthNo { get; set; }

        [DataMember]
        public string nar_cardType { get; set; }

        [DataMember]
        public string nar_cardNo { get; set; }

        [DataMember]
        public string nar_remarks { get; set; }

        [DataMember]
        public string nar_returnUrl { get; set; }

        [DataMember]
        public string nar_paymentId { get; set; }
    }
}
