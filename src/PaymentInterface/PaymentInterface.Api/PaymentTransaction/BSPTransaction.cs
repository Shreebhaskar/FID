using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace PaymentInterface.Api
{
   
    public class BSPTransaction
    {
    }
    public class BSPResponceMessage
    {
        [FromForm(Name = "nar_msgType")]
        public string? nar_msgType { get; set; }

        [FromForm(Name = "nar_narTxnId")]
        public string? nar_narTxnId { get; set; }

        [FromForm(Name = "nar_narTxnTime")]
        public string? nar_narTxnTime { get; set; }

        [FromForm(Name = "nar_merTxnTime")]
        public string? nar_merTxnTime { get; set; }

        [FromForm(Name = "nar_orderNo")]
        public string? nar_orderNo { get; set; }

        [FromForm(Name = "nar_merId")]
        public string? nar_merId { get; set; }

        [FromForm(Name = "nar_txnCurrency")]
        public string? nar_txnCurrency { get; set; }

        [FromForm(Name = "nar_txnAmount")]
        public string? nar_txnAmount { get; set; }

        [FromForm(Name = "nar_checkSum")]
        public string? nar_checkSum { get; set; }

        [FromForm(Name = "nar_remitterName")]
        public string? nar_remitterName { get; set; }

        [FromForm(Name = "nar_remitterBankId")]
        public string? nar_remitterBankId { get; set; }

        [FromForm(Name = "nar_debitAuthCode")]
        public string? nar_debitAuthCode { get; set; }

        [FromForm(Name = "nar_debitAuthNo")]
        public string? nar_debitAuthNo { get; set; }

        [FromForm(Name = "nar_cardType")]
        public string? nar_cardType { get; set; }

        [FromForm(Name = "nar_cardNo")]
        public string? nar_cardNo { get; set; }

        [FromForm(Name = "nar_remarks")]
        public string? nar_remarks { get; set; }

        [FromForm(Name = "nar_returnUrl")]
        public string? nar_returnUrl { get; set; }


    }
}
