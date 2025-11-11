using Galaxy.Common;
using Galaxy.SecurityServices;
using Newtonsoft.Json;
using PayGalax.BusinessObjects;
using PaymentInterface.BusinessObjects;
using PaymentInterface.Entity;
using System.Security.Cryptography;
using System.Text;

namespace PaymentInterface.BusinessLogics
{
    public class blBSPTransaction : blImmigrationPaymentTransaction, IPaymentProcessing
    {
        public busBSPTransaction ibusBSPTransaction { get; set; }
        public blBSPTransaction(busBSPTransaction abusBSPTransaction) : base(abusBSPTransaction)
        {
            ibusBSPTransaction = abusBSPTransaction;
        }

        #region Calculate

        public busImmigrationPaymentTransaction CalculatePaymentTransactionFees(entImmigrationPaymentTransactionForPayment request)
        {
            try
            {
                if (request != null && request.PaymentImmigrationTransactionId > 0)
                {
                    ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id = request.PaymentImmigrationTransactionId;
                    Open();
                    ibusImmigrationPaymentTransaction.idoBase.provider_type_value = request.ProviderTypeValue;
                    ibusImmigrationPaymentTransaction.idoBase.card_type = request.CardType;
                    //LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    request.IentProviderMaster.GetBus(ibusImmigrationPaymentTransaction.ibusProviderMaster);
                    CalculateBSPTransactionFees(request);
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.ToString());
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }
        private void CalculateBSPTransactionFees(entImmigrationPaymentTransactionForPayment request)
        {
            decimal provider_transaction_charge = 0, flat_online_transaction_charge = 0;

            CalculateTransactionChargesForEachCardType(ibusImmigrationPaymentTransaction.ibusProviderMaster.ilstbusProviderMasterCardType,
                    ibusImmigrationPaymentTransaction.idoBase.transaction_amount);

            busProviderMasterCardType lbusProviderMasterCardType = ibusImmigrationPaymentTransaction?.ibusProviderMaster?.ibusProviderMasterCardType;

            if (lbusProviderMasterCardType != null && lbusProviderMasterCardType.ibusProviderCardTypeTransactionCharges != null &&
                lbusProviderMasterCardType.ibusProviderCardTypeTransactionCharges.idoBase != null)
            {
                provider_transaction_charge = lbusProviderMasterCardType.ibusProviderCardTypeTransactionCharges.idoBase.provider_transaction_charge;
                flat_online_transaction_charge = lbusProviderMasterCardType.ibusProviderCardTypeTransactionCharges.idoBase.flat_online_transaction_charge;
            }

            if (provider_transaction_charge > 0)
            {
                ibusImmigrationPaymentTransaction.idoBase.transaction_fees = CalculatePaymentTransactionFees(ibusImmigrationPaymentTransaction.idoBase.transaction_amount, provider_transaction_charge);
            }
            else if (flat_online_transaction_charge > 0)
            {
                ibusImmigrationPaymentTransaction.idoBase.transaction_fees = flat_online_transaction_charge;
            }

            CalculateTotalPayableAmount();
        }

        #endregion

        #region Create

        public busImmigrationPaymentTransaction CreatePaymentTransaction(entImmigrationPaymentTransactionForPayment request)
        {
            if (!CheckPaymentTransactionIdExistsOrNot(request))
                return ibusImmigrationPaymentTransaction;

            try
            {
                LoadImmiPaymentTranasction(request.PaymentImmigrationTransactionId);
                if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null &&
                   !string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no))
                {
                    ibusImmigrationPaymentTransaction.idoBase.card_type = request.CardType;
                    ibusImmigrationPaymentTransaction.idoBase.transaction_fees = Convert.ToDecimal(request.TransactionFees);
                    ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount = Convert.ToDecimal(request.TotalPayableAmount);
                    ibusImmigrationPaymentTransaction.idoBase.transaction_consent = request.TransactionConsent;
                    ibusImmigrationPaymentTransaction.idoBase.provider_return_url = ConfigurationManager.AppSettings["PaymentBSPReturnUrl"].ToString();
                    ibusImmigrationPaymentTransaction.idoBase.PaymentGatewayUrl = blProviderMaster.GetProviderUrl(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    ibusImmigrationPaymentTransaction.idoBase.transaction_initiation_time = DateTime.Now;
                    ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.IN_PROGRESS;

                    LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    SetClientAccountDetails();

                    if (!string.IsNullOrWhiteSpace(ibusBSPTransaction.bspidoBase.merchant_id))
                    {
                        SetNarration();
                        ibusImmigrationPaymentTransaction.ibusBSPRequestMessage = CreateBSP("AR");
                        ibusImmigrationPaymentTransaction.idoBase.provider_request_data = JsonUtility.SerializeObject(ibusImmigrationPaymentTransaction.ibusBSPRequestMessage);
                        ibusImmigrationPaymentTransaction.idoBase.transaction_status_value = PaymentInterfaceConstants.Payment_Transaction.TransactionStatus.TRANSACTION_STATUS_REQUEST_INITIATED;

                        InternalSave();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }
        private void SetClientAccountDetails()
        {
            busImmigrationProviderAccount lbusImmigrationProviderAccount = new busImmigrationProviderAccount();
            if (ibusImmigrationPaymentTransaction?.ibusProviderMaster?.ibusImmigrationProviderAccount?.idoBase?.immigration_provider_account_id > 0)
            {
                lbusImmigrationProviderAccount = ibusImmigrationPaymentTransaction.ibusProviderMaster.ibusImmigrationProviderAccount;
            }
            if (lbusImmigrationProviderAccount == null || lbusImmigrationProviderAccount.idoBase == null || string.IsNullOrWhiteSpace(lbusImmigrationProviderAccount.idoBase.merchant_id))
            {
                lbusImmigrationProviderAccount = blImmigrationProviderAccount.GetImmigrationPaymentTransactionAccount(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
            }
            ibusBSPTransaction.bspidoBase.merchant_id = AESEncryption.AESDecrypt22(lbusImmigrationProviderAccount.idoBase.merchant_id);
            ibusBSPTransaction.bspidoBase.merchant_secret_key = AESEncryption.AESDecrypt22(lbusImmigrationProviderAccount.idoBase.merchant_secret_key);
            ibusBSPTransaction.bspidoBase.mersecure_key = AESEncryption.AESDecrypt22(lbusImmigrationProviderAccount.idoBase.mersecure_key);
            ibusBSPTransaction.bspidoBase.transaction_id = AESEncryption.AESDecrypt22(lbusImmigrationProviderAccount.idoBase.transaction_id);
        }
        private busBSPRequestMessage CreateBSP(string transaction_type)
        {
            busBSPRequestMessage lbusBSPRequestMessage = new busBSPRequestMessage();
            try
            {
                lbusBSPRequestMessage.nar_msgType = transaction_type;
                lbusBSPRequestMessage.nar_merTxnTime = ibusImmigrationPaymentTransaction.idoBase.created_date.ToString("yyyyMMddHHMMss");
                lbusBSPRequestMessage.nar_orderNo = ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no;
                lbusBSPRequestMessage.nar_merId = $"{ibusBSPTransaction.bspidoBase.merchant_id}{ibusBSPTransaction.bspidoBase.merchant_secret_key}";
                lbusBSPRequestMessage.nar_merBankCode = "01";
                lbusBSPRequestMessage.nar_txnCurrency = "242";
                lbusBSPRequestMessage.nar_txnAmount = ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount.ToString();
                lbusBSPRequestMessage.nar_remitterEmail = "null";
                lbusBSPRequestMessage.nar_remitterMobile = "null";
                lbusBSPRequestMessage.nar_cardType = ibusImmigrationPaymentTransaction.idoBase.card_type;
                lbusBSPRequestMessage.nar_paymentDesc = ibusImmigrationPaymentTransaction.idoBase.narration;
                lbusBSPRequestMessage.nar_version = "1.0";
                lbusBSPRequestMessage.nar_returnUrl = ibusImmigrationPaymentTransaction.idoBase.provider_return_url + ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id;
                lbusBSPRequestMessage.nar_Secure = "MERSECURE";
                lbusBSPRequestMessage.nar_checkSum = CalculateCheckSum(lbusBSPRequestMessage, ibusBSPTransaction.bspidoBase.mersecure_key);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbusBSPRequestMessage;
        }
        private string CalculateCheckSum(busBSPRequestMessage lbusBSPRequestMessage, string mersecure_key)
        {
            string CheckSum = string.Empty, finalCheckSum = string.Empty;
            try
            {
                if (lbusBSPRequestMessage != null)
                {
                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_cardType))
                    {
                        CheckSum = CheckSum + lbusBSPRequestMessage.nar_cardType;
                    }
                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_merBankCode))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_merBankCode;
                    }
                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_merId))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_merId;
                    }
                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_merTxnTime))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_merTxnTime;
                    }
                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_msgType))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_msgType;
                    }
                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_orderNo))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_orderNo;
                    }
                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_paymentDesc))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_paymentDesc;
                    }

                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_remitterEmail))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_remitterEmail;
                    }
                    else
                    {
                        CheckSum = CheckSum + "|";
                    }

                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_remitterMobile))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_remitterMobile;
                    }
                    else
                    {
                        CheckSum = CheckSum + "|";
                    }

                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_txnAmount))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_txnAmount;
                    }
                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_txnCurrency))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_txnCurrency;
                    }
                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_version))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_version;
                    }
                    if (!string.IsNullOrEmpty(lbusBSPRequestMessage.nar_returnUrl))
                    {
                        CheckSum = CheckSum + "|" + lbusBSPRequestMessage.nar_returnUrl;
                    }
                }

                if (!string.IsNullOrEmpty(CheckSum))
                {
                    finalCheckSum = SignData(CheckSum, mersecure_key);
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return finalCheckSum;
        }
        private string SignData(string message, string mersecure_key)
        {
            try
            {
                var encoding = new UTF8Encoding();
                var keyBytes = encoding.GetBytes(mersecure_key);
                var messageBytes = encoding.GetBytes(message);
                using (HMACSHA256 lHMACSHA256 = new HMACSHA256(keyBytes))
                {
                    var hashMessage = lHMACSHA256.ComputeHash(messageBytes);
                    return ToHex(hashMessage, false);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private string ToHex(byte[] bytes, bool upperCase)
        {
            StringBuilder result = new StringBuilder(bytes.Length * 2);
            for (int i = 0; i < bytes.Length; i++)
                result.Append(bytes[i].ToString(upperCase ? "X2" : "x2"));
            return result.ToString();
        }

        #endregion

        #region Response
        public busImmigrationPaymentTransaction SavePaymentTransactionResponse(entImmigrationPaymentTransactionForPayment request)
        {
            try
            {
                busBSPResponceMessage lbusBSPResponceMessage = new busBSPResponceMessage();
                if (!string.IsNullOrEmpty(request.ProviderResponseData))
                {
                    lbusBSPResponceMessage = GetBSPResponse(request.ProviderResponseData);
                }
                if (request.PaymentImmigrationTransactionId > 0)
                {
                    ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id = request.PaymentImmigrationTransactionId;
                    Open();
                }
                else if (lbusBSPResponceMessage != null && !string.IsNullOrWhiteSpace(lbusBSPResponceMessage.nar_orderNo))
                {
                    cdoImmigrationPaymentTransaction lcdoImmigrationPaymentTransaction = GetImmiPaymentTranactionByNo(lbusBSPResponceMessage.nar_orderNo);
                    if (lcdoImmigrationPaymentTransaction != null && lcdoImmigrationPaymentTransaction.payment_immigration_transaction_id > 0)
                    {
                        ibusImmigrationPaymentTransaction.idoBase = lcdoImmigrationPaymentTransaction;
                    }
                }

                ibusImmigrationPaymentTransaction.userInfo = new UserInfo() { userLoginID = ibusImmigrationPaymentTransaction.idoBase.created_by, UserName = ibusImmigrationPaymentTransaction.idoBase.created_by };
                ibusImmigrationPaymentTransaction.idoBase.response_code = lbusBSPResponceMessage.nar_debitAuthCode;
                ibusImmigrationPaymentTransaction.idoBase.response_code_description = lbusBSPResponceMessage.nar_remarks;
                ibusImmigrationPaymentTransaction.idoBase.payment_id = lbusBSPResponceMessage.nar_paymentId;
                ibusImmigrationPaymentTransaction.idoBase.transaction_id = lbusBSPResponceMessage.nar_narTxnId;
                ibusImmigrationPaymentTransaction.idoBase.provider_response_data = JsonUtility.SerializeObject(lbusBSPResponceMessage);
                ibusImmigrationPaymentTransaction.idoBase.transaction_status_value = PaymentInterfaceConstants.Payment_Transaction.TransactionStatus.TRANSACTION_STATUS_RESPONSE_RECEIVED;
                ibusImmigrationPaymentTransaction.idoBase.transaction_end_time = DateTime.Now;
                if (ibusImmigrationPaymentTransaction.idoBase.response_code == "00")
                {
                    ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.SUCCESS;
                }
                else
                {
                    ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                }
                InternalSave();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                SetFailExcetionResponse();
            }
            SetPaymentResultPageAsPerCondition();
            return ibusImmigrationPaymentTransaction;
        }
        #endregion

        #region Status
        public busImmigrationPaymentTransaction CheckProviderTransactionStatus(entImmigrationPaymentTransactionForPayment request)
        {
            if (!CheckPaymentTransactionIdExistsOrNot(request))
                return ibusImmigrationPaymentTransaction;

            try
            {
                LoadImmiPaymentTranasction(request.PaymentImmigrationTransactionId);
                if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null &&
                   !string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no))
                {
                    ibusImmigrationPaymentTransaction.idoBase.provider_return_url = ConfigurationManager.AppSettings["PaymentBSPReturnUrl"].ToString();
                    ibusImmigrationPaymentTransaction.idoBase.PaymentGatewayUrl = blProviderMaster.GetProviderUrl(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);

                    LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    SetClientAccountDetails();

                    if (!string.IsNullOrWhiteSpace(ibusBSPTransaction.bspidoBase.merchant_id))
                    {
                        ibusImmigrationPaymentTransaction.ibusBSPRequestMessage = CreateBSP("AS");
                        ibusImmigrationPaymentTransaction.idoBase.provider_request_data = JsonUtility.SerializeObject(ibusImmigrationPaymentTransaction.ibusBSPRequestMessage);
                        ibusImmigrationPaymentTransaction.idoBase.transaction_status_value = PaymentInterfaceConstants.Payment_Transaction.TransactionStatus.TRANSACTION_STATUS_REQUEST_INITIATED;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }
        public busImmigrationPaymentTransaction GetProviderTransactionStatusResponse(entImmigrationPaymentTransactionForPayment request)
        {

            return ibusImmigrationPaymentTransaction;
        }
        #endregion

        #region Cancel

        public busImmigrationPaymentTransaction CancelPaymentTransaction(long payment_immigration_transaction_id)
        {
            if (payment_immigration_transaction_id < 0)
                return ibusImmigrationPaymentTransaction;
            try
            {
                CancelImmiPaymentTransaction(payment_immigration_transaction_id);
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return new busImmigrationPaymentTransaction() { idoBase = new cdoImmigrationPaymentTransaction() { client_navigation_url = ibusImmigrationPaymentTransaction.idoBase.client_navigation_url } };
        }

        #endregion


        private busBSPResponceMessage GetBSPResponse(string responseData)
        {
            try
            {
                return JsonConvert.DeserializeObject<busBSPResponceMessage>(responseData);
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return new busBSPResponceMessage();
        }
        public static busBSPRequestMessage GetBSPRequestData(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
                return new busBSPRequestMessage();

            return PaymentInterfaceUtility.DeserializeJson<busBSPRequestMessage>(data, out string msg);
        }

        public static busBSPRequestMessage GetBSPRequestDataForStatusCheck(string data, long paymentTransactionId = 0)
        {
            if (string.IsNullOrWhiteSpace(data))
                return new busBSPRequestMessage();

            busBSPRequestMessage lbusBSPRequestMessage = blBSPTransaction.GetBSPRequestData(data);
            lbusBSPRequestMessage.nar_msgType = "AS";
            lbusBSPRequestMessage.nar_returnUrl = ConfigurationManager.AppSettings["BSPStatusCheckReturnUrl"].ToString() + paymentTransactionId;
            return lbusBSPRequestMessage;
        }
    }
}
