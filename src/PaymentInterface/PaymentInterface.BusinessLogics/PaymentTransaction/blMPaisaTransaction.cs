using DocumentFormat.OpenXml.Office2016.Excel;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.SecurityServices;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using PaymentInterface.BusinessObjects;
using PaymentInterface.Entity;
using System.Security.Cryptography;
using System.Text;
using static System.TimeZoneInfo;

namespace PaymentInterface.BusinessLogics
{
    public class blMPaisaTransaction : blImmigrationPaymentTransaction, IPaymentProcessing
    {
        public busMPaisaTransaction ibusMPaisaTransaction { get; private set; }
        public blMPaisaTransaction(busMPaisaTransaction abusMPaisaTransaction) : base(abusMPaisaTransaction)
        {
            ibusMPaisaTransaction = abusMPaisaTransaction;
        }

        #region Calculate

        private void SetAccountDetails()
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
            ibusImmigrationPaymentTransaction.idoBase.merchant_id = AESEncryption.AESDecrypt22(lbusImmigrationProviderAccount.idoBase.merchant_id);
            ibusImmigrationPaymentTransaction.idoBase.secretKey = AESEncryption.AESDecrypt22(lbusImmigrationProviderAccount.idoBase.merchant_secret_key);
        }

        public busImmigrationPaymentTransaction CalculatePaymentTransactionFees(entImmigrationPaymentTransactionForPayment request)
        {
            if (!CheckPaymentTransactionIdExistsOrNot(request))
                return ibusImmigrationPaymentTransaction;

            try
            {
                LoadImmiPaymentTranasction(request.PaymentImmigrationTransactionId);
                if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null &&
                    !string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no))
                {
                    ibusImmigrationPaymentTransaction.idoBase.provider_type_value = request.ProviderTypeValue;
                    ibusImmigrationPaymentTransaction.idoBase.card_type = request.CardType;
                    request.IentProviderMaster.GetBus(ibusImmigrationPaymentTransaction.ibusProviderMaster);
                    CalculateMpaisaTransactionFees(request);
                    InternalSave();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.ToString());
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }
        private void CalculateMpaisaTransactionFees(entImmigrationPaymentTransactionForPayment request)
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
                    ibusImmigrationPaymentTransaction.idoBase.transaction_consent = request.TransactionConsent;
                    ibusImmigrationPaymentTransaction.idoBase.provider_return_url = ConfigurationManager.AppSettings["PaymentMPaisaReturnUrl"].ToString();
                    ibusMPaisaTransaction.idoBase.PaymentGatewayUrl = blProviderMaster.GetProviderUrl(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.IN_PROGRESS;

                    LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    SetAccountDetails();
                    if (!string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.merchant_id))
                    {
                        CalculateTotalPayableAmount();
                        CreateMpaisaTokenRequestData();
                        Save();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }
        private void CreateMpaisaTokenRequestData()
        {
            SetNarration();
            ibusImmigrationPaymentTransaction.idoBase.provider_request_data = CreateTokenRequestData();
            ibusImmigrationPaymentTransaction.idoBase.transaction_initiation_time = DateTime.Now;
        }
        public string CreateTokenRequestData()
        {
            string formcontentdata = $"" +
                    $"?url={ibusImmigrationPaymentTransaction.idoBase.provider_return_url}" +
                    $"&tID={ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no}" +
                    $"&amt={ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount}" +
                    $"&cID={ibusImmigrationPaymentTransaction.idoBase.merchant_id}" +
                    $"&iDet={ibusImmigrationPaymentTransaction.idoBase.narration}";
            return formcontentdata;
        }

        public busImmigrationPaymentTransaction CreateMPaisaPaymentTransactionRequestUrl(busImmigrationPaymentTransaction request)
        {
            if (!CheckPaymentTransactionIdExistsOrNot(request))
                return ibusImmigrationPaymentTransaction;
            try
            {
                LoadImmiPaymentTranasction(request.idoBase.payment_immigration_transaction_id);

                cdoMPaisaTransaction responsedata = null;
                ErrorLog.Instance.WriteErrorLog(request.idoBase.provider_response_data);
                responsedata = GetMpaisaResponse(request.idoBase.provider_response_data);
                responsedata.destinationurl = blProviderMaster.GetProviderUrl(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                responsedata.token = request.idoBase.token;

                if (responsedata != null && responsedata.requestID > 0 && !string.IsNullOrWhiteSpace(responsedata.destinationurl) &&
                    responsedata.response == 101)
                {
                    ibusImmigrationPaymentTransaction.idoBase.request_id = responsedata.requestID;
                    ibusImmigrationPaymentTransaction.idoBase.PaymentGatewayUrl = responsedata.destinationurl;
                    ibusImmigrationPaymentTransaction.idoBase.response_code = responsedata.response.ToString();
                    ibusMPaisaTransaction.mpaisaidoBase.destinationurl = responsedata.destinationurl;
                    ibusMPaisaTransaction.mpaisaidoBase.token = responsedata.token;
                    ibusImmigrationPaymentTransaction.idoBase.provider_response_data = request.idoBase.provider_response_data;
                    ibusMPaisaTransaction.mpaisaidoBase.authdigestv2 = responsedata.authdigestv2;

                    LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    SetAccountDetails();
                    CalculateTotalPayableAmount();

                    if (IsValidToken())
                    {
                        ibusImmigrationPaymentTransaction.idoBase.provider_request_data = CreateProviderUrl();
                        ErrorLog.Instance.WriteErrorLog(ibusImmigrationPaymentTransaction.idoBase.provider_request_data);
                        ibusMPaisaTransaction.idoBase.transaction_status_value = PaymentInterfaceConstants.Payment_Transaction.TransactionStatus.TRANSACTION_STATUS_REQUEST_INITIATED;
                    }
                    else
                    {
                        SetFailResponseCode();
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = "Token mismatch with the provider. Please contact finance team.";
                    }
                }
                else
                {
                    if (responsedata != null && responsedata.response > 0)
                    {
                        ibusImmigrationPaymentTransaction.idoBase.response_code = Convert.ToString(responsedata.response);
                        SetProviderResponseCodeDescriptionCode();
                    }

                    SetFailResponseCode();
                    if (string.IsNullOrEmpty(ibusImmigrationPaymentTransaction.idoBase.response_code_description))
                    {
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = "Token not generated successfully.";
                    }
                }
                InternalSave();
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }
        private string CreateProviderUrl()
        {
            string provider_url = string.Empty;
            if (!string.IsNullOrWhiteSpace(ibusMPaisaTransaction.mpaisaidoBase.destinationurl))
            {
                provider_url = $"{ibusMPaisaTransaction.mpaisaidoBase.destinationurl}" +
                        $"?url={ibusImmigrationPaymentTransaction.idoBase.provider_return_url}" +
                        $"&tID={ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no}" +
                        $"&amt={ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount}" +
                        $"&cID={ibusImmigrationPaymentTransaction.idoBase.merchant_id}" +
                        $"&iDet={ibusImmigrationPaymentTransaction.idoBase.narration}" +
                        $"&rID={ibusImmigrationPaymentTransaction.idoBase.request_id}";
            }
            return provider_url;
        }

        private bool IsValidToken()
        {
            string plainData = ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no+ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount+ibusImmigrationPaymentTransaction.idoBase.narration+ibusImmigrationPaymentTransaction.idoBase.secretKey+101;

            string generatedToken = GenerateTokenBasedOnSHA256(plainData).ToUpper();
            string receivedToken = ibusMPaisaTransaction.mpaisaidoBase.authdigestv2.ToUpper();

            if (generatedToken == receivedToken)
            {
                return true;
            }
            return false;
        }

        private string GenerateTokenBasedonMD5(string aInput)
        {
            if (!string.IsNullOrEmpty(aInput))
            {
                MD5 md5 = MD5.Create();

                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(aInput);
                byte[] hash = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    sb.Append(hash[i].ToString("X2"));
                }
                return sb.ToString();
            }
            return string.Empty;
        }

        private string GenerateTokenBasedOnSHA256(string input)
        {
            if (!string.IsNullOrEmpty(input))
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                    byte[] hashBytes = sha256.ComputeHash(inputBytes);

                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < hashBytes.Length; i++)
                    {
                        sb.Append(hashBytes[i].ToString("X2")); // Uppercase hex
                    }

                    return sb.ToString();
                }
            }
            return string.Empty;
        }

        #endregion

        #region Response

        public busImmigrationPaymentTransaction SavePaymentTransactionResponse(entImmigrationPaymentTransactionForPayment request)
        {
            try
            {
                cdoImmigrationPaymentTransaction lcdoImmigrationPaymentTransaction = GetImmiPaymentTranactionByNo(request.PaymentTransactionNo);

                if (lcdoImmigrationPaymentTransaction != null && lcdoImmigrationPaymentTransaction.payment_immigration_transaction_id > 0)
                {
                    ibusImmigrationPaymentTransaction.idoBase = lcdoImmigrationPaymentTransaction;
                    ibusImmigrationPaymentTransaction.userInfo = new UserInfo()
                    {
                        userLoginID = lcdoImmigrationPaymentTransaction.created_by,
                        UserName = lcdoImmigrationPaymentTransaction.created_by
                    };

                    ibusImmigrationPaymentTransaction.idoBase.response_code = request.ResponseCode;
                    ibusImmigrationPaymentTransaction.idoBase.request_id = request.RequestId;
                    ibusImmigrationPaymentTransaction.idoBase.payer_mobile_no = request.PayerMobileNo;
                    ibusImmigrationPaymentTransaction.idoBase.provider_response_data = request.ProviderResponseData;
                    CalculateTotalPayableAmount();
                    LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    SetProviderResponseCodeDescriptionCode();

                    ibusImmigrationPaymentTransaction.idoBase.transaction_end_time = DateTime.Now;
                    ibusImmigrationPaymentTransaction.idoBase.transaction_status_value = PaymentInterfaceConstants.Payment_Transaction.TransactionStatus.TRANSACTION_STATUS_RESPONSE_RECEIVED;

                    new blBase(ibusImmigrationPaymentTransaction).Save();
                }
                else
                {
                    ErrorLog.Instance.WriteErrorLog(request.ProviderResponseData);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                SetFailExcetionResponse();
            }
            SetPaymentResultPageAsPerCondition();
            return ibusImmigrationPaymentTransaction;
        }

        private cdoMPaisaTransaction GetMpaisaResponse(string responseData)
        {
            try
            {
                return JsonConvert.DeserializeObject<cdoMPaisaTransaction>(responseData);
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return null;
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

                if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null
                    && !string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no))
                {
                    string transactiontime = PaymentInterfaceUtility.GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant(PaymentInterfaceConstants.PaymentTransactionBatch.PAYMENT_BATCH_CONFIG_ID, PaymentInterfaceConstants.PaymentTransactionBatch.PAYMENT_BATCH_CONST,
                        PaymentInterfaceConstants.PaymentTransactionBatch.TRANSACTION_TIME_META);
                    double.TryParse(transactiontime, out double transactionInMin);
                    DateTime transactionInitiationTime = DateTime.MinValue;
                    transactionInitiationTime = Convert.ToDateTime(ibusImmigrationPaymentTransaction.idoBase.transaction_start_time);
                    DateTime expectedCompletionTime = transactionInitiationTime.AddMinutes(transactionInMin);

                    if (expectedCompletionTime < DateTime.Now)
                    {
                        if (ibusImmigrationPaymentTransaction.idoBase.request_id > 0)
                        {
                            LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                            SetAccountDetails();

                            ibusImmigrationPaymentTransaction.idoBase.PaymentGatewayUrl = ConfigurationManager.AppSettings["MPaisaRequestStatusUrl"].ToString();

                            ibusImmigrationPaymentTransaction.idoBase.provider_request_data =
                                $"?rID={ibusImmigrationPaymentTransaction.idoBase.request_id}" +
                                $"&tID={ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no}" +
                                $"&cID={ibusImmigrationPaymentTransaction.idoBase.merchant_id}";
                        }
                        else
                        {
                            SetFailResponseCode();
                        }
                    }
                    else
                    {
                        ibusImmigrationPaymentTransaction.idoBase.provider_type_value = "";
                        return ibusImmigrationPaymentTransaction;
                    }

                    InternalSave();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                SetFailExcetionResponse();
            }
            return ibusImmigrationPaymentTransaction;
        }
        public busImmigrationPaymentTransaction GetProviderTransactionStatusResponse(entImmigrationPaymentTransactionForPayment request)
        {
            if (!CheckPaymentTransactionIdExistsOrNot(request))
                return ibusImmigrationPaymentTransaction;

            try
            {
                LoadImmiPaymentTranasction(request.PaymentImmigrationTransactionId);

                cdoMPaisaTransaction responsedata = GetMpaisaResponse(request.ProviderResponseData);

                if (responsedata != null && !string.IsNullOrWhiteSpace(responsedata.rID) &&
                    !string.IsNullOrWhiteSpace(responsedata.responsecode))
                {
                    ibusImmigrationPaymentTransaction.idoBase.response_code = responsedata.responsecode;
                    ibusImmigrationPaymentTransaction.idoBase.response_code_description = responsedata.requestidstatus;

                    if (ibusImmigrationPaymentTransaction.idoBase.response_code == "101" ||
                        ibusImmigrationPaymentTransaction.idoBase.response_code == "112")
                    {
                        SetSuccessResponseCode();
                        SetProviderResponseCodeDescriptionCode();
                        ibusImmigrationPaymentTransaction.idoBase.receiptURL = PaymentInterfaceUtility.GetAppSettingValue("PermitReceiptURL");
                    }
                    else if(ibusImmigrationPaymentTransaction.idoBase.response_code == "100")
                    {
                        SetProviderResponseCodeDescriptionCode();
                    }
                    else
                    {
                        SetProviderResponseCodeDescriptionCode();
                        SetFailResponseCode();
                    }
                    InternalSave();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                SetFailExcetionResponse();
            }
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

        public void SetProviderResponseCodeDescriptionCode()
        {
            try
            {
                int responseCode = 0;
                responseCode = Convert.ToInt32(ibusImmigrationPaymentTransaction.idoBase.response_code);
                switch (responseCode)
                {
                    case 100:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.Pending;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.IN_PROGRESS;
                        break;
                    case 101:
                        //ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.Success;
                        SetSuccessResponseCode();
                        break;
                    case 102:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.AuthenticationFailed;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 103:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.NoAccountAssociated;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 104:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.TransactionNotFound;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 105:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.TransactionMismatch;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 106:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.OTP_AuthFailed;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 107:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.BusinessAccountNotExist;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 108:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.NotEnoughBalance;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 109:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.InvalidInput;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 110:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.RequestAlreadyExists;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 111:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.CancelledTransaction;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 112:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.TransactionCompleted;
                        break;
                    case 113:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.TransactionFailed;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 132:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.Recaptcha_Failed;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 155:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.TooManyFailedAttempts;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    case 202:
                        ibusImmigrationPaymentTransaction.idoBase.response_code_description = PaymentInterfaceConstants.Payment_Transaction.MPAISA.OrderIdInvalid;
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;
                    default:
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
                        break;

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
            }
        }

        public busImmigrationPaymentTransaction UpdateMPaisaProviderTransactionStatus(entImmigrationPaymentTransactionForPayment aentImmigrationPaymentTransactionForPayment)
        {
            try
            {
                return GetProviderTransactionStatusResponse(aentImmigrationPaymentTransactionForPayment);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
