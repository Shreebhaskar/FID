using AdminUtility;
using ApplicationConstants;
using DocumentFormat.OpenXml.Office2016.Excel;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.SecurityServices;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Server.HttpSys;
using Microsoft.AspNetCore.WebUtilities;
using PayGalax.BusinessObjects;
using PaymentInterface.BusinessLogics.Extension;
using PaymentInterface.BusinessObjects;
using PaymentInterface.Entity;
using System;
using System.Data;
using System.Security.Policy;
using System.Text;
using System.Web;

namespace PaymentInterface.BusinessLogics
{
    public class blImmigrationPaymentTransaction : blBase
    {
        public blImmigrationPaymentTransaction(busImmigrationPaymentTransaction abusImmigrationPaymentTransaction) : base(abusImmigrationPaymentTransaction)
        {
            ibusImmigrationPaymentTransaction = abusImmigrationPaymentTransaction;
        }
        public busImmigrationPaymentTransaction ibusImmigrationPaymentTransaction { get; internal set; }
        object _lock = new object();

        #region Encrypt Request

        public static string CreateEncryptedPaymentTransactionRequest(busPaymentTransactionRequest abusPaymentTransactionRequest)
        {
            return Encryptor.CreateEncryptedPaymentTransactionRequest(abusPaymentTransactionRequest);
        }

        #endregion

        #region Initiate

        public override busBase BeforeSave()
        {
            return base.BeforeSave();
        }
        private protected void InternalSave()
        {
            try
            {
                if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        private void CreateNewImmiPaymentTransaction()
        {
            ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.PAY_INITIATED;
            ibusImmigrationPaymentTransaction.idoBase.transaction_status_value = PaymentInterfaceConstants.Payment_Transaction.TransactionStatus.TRANSACTION_STATUS_CREATED;
            ibusImmigrationPaymentTransaction.idoBase.transaction_start_time = DateTime.Now;
            ibusImmigrationPaymentTransaction.idoBase.transaction_consent = PaymentInterfaceConstants.Common.No;
            ibusImmigrationPaymentTransaction.idoBase.transaction_fees = 0;
        }
        private string GenerateImmiPaymentTransactionNo()
        {
            if (!string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no))
                return ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no;

            string transaction_no = string.Empty;
            try
            {
                lock (_lock)
                {
                    DataSet dataSet = dlBase.SelectSP("App_Pay_SP_GenerateImmiPaymentTransactionNo", new string[0] { }, new object[0] { });
                    if (dataSet != null && dataSet.Tables != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (!DBNull.Value.Equals(dataSet.Tables[0].Rows[0][0]))
                        {
                            transaction_no = dataSet.Tables[0].Rows[0][0].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
            }
            return transaction_no;
        }

        public void InitiatePayment(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                SetFailResponseCode();
                ibusImmigrationPaymentTransaction.idoBase.response_code_description = "Input data is mandatory.";
                return;
            }
            try
            {
                bool isValidData = GetPaymentTransactionRequestData(data, out busPaymentTransactionRequest lbusPaymentTransactionRequest);

                if (isValidData && !ValidatePaymentRequestData(lbusPaymentTransactionRequest))
                {
                    //if (ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id > 0)
                    //    InternalOpen();

                    CreateNewImmiPaymentTransaction();

                    ibusImmigrationPaymentTransaction.idoBase.source_ref_value = lbusPaymentTransactionRequest.source_ref_value;
                    ibusImmigrationPaymentTransaction.idoBase.source_primary_key = lbusPaymentTransactionRequest.source_primary_key;
                    ibusImmigrationPaymentTransaction.idoBase.source_ref_no = lbusPaymentTransactionRequest.SourceRefNo;
                    ibusImmigrationPaymentTransaction.idoBase.immi_return_url = lbusPaymentTransactionRequest.return_url;
                    decimal.TryParse(lbusPaymentTransactionRequest.PayAmount, out decimal payableAmount);
                    ibusImmigrationPaymentTransaction.idoBase.transaction_amount = Math.Round(payableAmount, 2, MidpointRounding.AwayFromZero);
                    ibusImmigrationPaymentTransaction.idoBase.client_code = lbusPaymentTransactionRequest.ClientCode;
                    ////////////////////////////////////// need to remove //////////////////////////////////
                    //ibusImmigrationPaymentTransaction.idoBase.transaction_amount = 1;
                    ////////////////////////////////////////////////////////////////////////////////////////

                    ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount =
                       Math.Round(ibusImmigrationPaymentTransaction.idoBase.transaction_amount + ibusImmigrationPaymentTransaction.idoBase.transaction_fees, 2, MidpointRounding.AwayFromZero);

                    ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no = GenerateImmiPaymentTransactionNo();
                    

                    Save();

                    ibusImmigrationPaymentTransaction.idoBase.token = PaymentInterfaceUtility.GenerateJWT();
                    LoadAllProviderDetails();
                    CalculateTransactionChargesForEachProvider();
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                throw e;
            }
        }

      

        private bool GetPaymentTransactionRequestData(string data, out busPaymentTransactionRequest abusPaymentTransactionRequest)
        {
            string data1 = string.Empty;
            abusPaymentTransactionRequest = new busPaymentTransactionRequest();
            try
            {
                string client_code=GetClientcodefromURL(data);
                string key = PaymentInterfaceUtility.GetPaymentKeyBasedOnClientCode(client_code);
                //string key = PaymentInterfaceUtility.GetPaymentKey();
                int index = data.IndexOf("?clientcode=");
                if (index >= 0)
                {
                     data1 = data.Substring(0, index);
                }
                abusPaymentTransactionRequest = Decryptor.DecryptPaymentTransactionRequest<busPaymentTransactionRequest>(data1, key);
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                ibusImmigrationPaymentTransaction.idoBase.response_code_description = "Invalid Input";
                return false;
            }
            return true;
        }

        public static string GetClientcodefromURL(string URL)
        {
            int queryIndex = URL.IndexOf('?');

            if (queryIndex == -1 || queryIndex == URL.Length - 1)
            {
                return "Client code not found.";
            }

            // 2. Extract the raw query string (e.g., "clientcode=FID").
            string queryString = URL.Substring(queryIndex);

            // 3. Use QueryHelpers.ParseQuery to get a dictionary of parameters.
            // This handles cases with multiple parameters (&) and encoding.
            Dictionary<string, Microsoft.Extensions.Primitives.StringValues> queryParams =
                QueryHelpers.ParseQuery(queryString);

            // 4. Retrieve the value for the 'clientcode' key.
            if (queryParams.TryGetValue("clientcode", out var clientCodeValue))
            {
                // StringValues can contain multiple values, we take the first one.
                return clientCodeValue.ToString();
            }
            return string.Empty;

        }

        private bool ValidatePaymentRequestData(busPaymentTransactionRequest abusPaymentTransactionRequest)
        {
            if (abusPaymentTransactionRequest is null)
                ibusImmigrationPaymentTransaction.idoBase.response_code_description = "Invalid Input.";

            bool inValidData = false;
            string inValidMessage = string.Empty;

            decimal.TryParse(abusPaymentTransactionRequest.PayAmount, out decimal payableAmount);

            if (string.IsNullOrWhiteSpace(abusPaymentTransactionRequest.source_ref_value))
            {
                inValidMessage = "Source ref value can't be empty.";
            }
            if (string.IsNullOrWhiteSpace(abusPaymentTransactionRequest.SourceRefNo))
            {
                inValidMessage = "Source ref No can't be empty.";
            }
            if (inValidMessage == string.Empty && string.IsNullOrWhiteSpace(abusPaymentTransactionRequest.return_url))
            {
                inValidMessage = "Return URL can't be empty.";
            }
            if (inValidMessage == string.Empty && abusPaymentTransactionRequest.source_primary_key <= 0)
            {
                inValidMessage = "Source primary key can't be zero.";
            }
            if (inValidMessage == string.Empty && payableAmount <= 0)
            {
                inValidMessage = "Amount can't be zero.";
            }

            if (inValidMessage == string.Empty)
            {
                inValidMessage = CheckGivenSourceValueIsValid(abusPaymentTransactionRequest.source_ref_value, abusPaymentTransactionRequest.source_primary_key);
            }

            if (inValidMessage is not "")
            {
                ibusImmigrationPaymentTransaction.idoBase.response_code_description = inValidMessage;
                inValidData = true;
            }

            return inValidData;
        }

        private string CheckGivenSourceValueIsValid(string source_ref_value, long source_primary_key)
        {
            cdoImmigrationPaymentTransaction lcdoImmigrationPaymentTransaction = GetImmigrationPaymentTransactionBySource(source_ref_value, source_primary_key);

            if (lcdoImmigrationPaymentTransaction == null ||
                lcdoImmigrationPaymentTransaction.payment_response_code_value == PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE ||
                lcdoImmigrationPaymentTransaction.payment_response_code_value == PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.PAY_INITIATED)
                return string.Empty;

            if (lcdoImmigrationPaymentTransaction.payment_response_code_value == PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.SUCCESS)
            {
                ibusImmigrationPaymentTransaction.idoBase = lcdoImmigrationPaymentTransaction;
                SetPaymentResultPageAsPerCondition();
                return "The transaction has already been completed. Please contact the finance team.";
            }

            if (lcdoImmigrationPaymentTransaction.payment_response_code_value == PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.IN_PROGRESS)
            {
                ibusImmigrationPaymentTransaction.idoBase = lcdoImmigrationPaymentTransaction;
                SetPaymentResultPageAsPerCondition();
                return "Transaction already in progress. Awaiting provider status update. \n Please try again in 60 minutes.";
            }

            return string.Empty;
        }

        #endregion

        #region Providers

        private protected void LoadAllProviderDetails()
        {
            List<busProviderMaster> ilstbusProviderMaster = blProviderMaster.LoadAllProviderDetails();
            if (ilstbusProviderMaster != null && ilstbusProviderMaster.Count > 0)
            {
                SplitProviderByCategory(ilstbusProviderMaster.Where(pro => pro.idoBase.status_value == PaymentInterfaceConstants.ProviderMaster.ProviderStatus.ACTIVE).ToList());
            }
        }
        private void SplitProviderByCategory(List<busProviderMaster> ilstbusProviderMaster)
        {
            if (ilstbusProviderMaster == null || ilstbusProviderMaster.Count <= 0)
                return;

            if (ibusImmigrationPaymentTransaction.ilstbusWalletProviderMaster == null)
                ibusImmigrationPaymentTransaction.ilstbusWalletProviderMaster = new List<busProviderMaster>();

            if (ibusImmigrationPaymentTransaction.ilstbusBankProviderMaster == null)
                ibusImmigrationPaymentTransaction.ilstbusBankProviderMaster = new List<busProviderMaster>();

            if (ibusImmigrationPaymentTransaction.ilstbusCardProviderMaster == null)
                ibusImmigrationPaymentTransaction.ilstbusCardProviderMaster = new List<busProviderMaster>();

            foreach (var obj in ilstbusProviderMaster)
            {
                if (obj == null || obj.idoBase == null || string.IsNullOrWhiteSpace(obj.idoBase.provider_category_value))
                    continue;

                if (obj.idoBase.provider_category_value == PaymentInterfaceConstants.ProviderMaster.ProviderCategory.CATEGORY_WALLET)
                    ibusImmigrationPaymentTransaction.ilstbusWalletProviderMaster.Add(obj);

                if (obj.idoBase.provider_category_value == PaymentInterfaceConstants.ProviderMaster.ProviderCategory.CATEGORY_BANK)
                    ibusImmigrationPaymentTransaction.ilstbusBankProviderMaster.Add(obj);

                if (obj.idoBase.provider_category_value == PaymentInterfaceConstants.ProviderMaster.ProviderCategory.CATEGORY_CARD)
                    ibusImmigrationPaymentTransaction.ilstbusCardProviderMaster.Add(obj);
            }
        }
        private protected void LoadProviderMaster(string provider_type_value)
        {
            if (ibusImmigrationPaymentTransaction.ibusProviderMaster == null)
                ibusImmigrationPaymentTransaction.ibusProviderMaster = new busProviderMaster();

            new blProviderMaster(ibusImmigrationPaymentTransaction.ibusProviderMaster).
                GetProviderMasterAndChildByType(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
        }

        #endregion

        private protected void InternalOpen()
        {
            if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null && ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id > 0)
            {
                Open();
            }
        }
        private protected cdoImmigrationPaymentTransaction GetImmiPaymentTranactionByNo(string payment_transaction_no)
        {
            if (string.IsNullOrWhiteSpace(payment_transaction_no))
                return null;

            return dlBaseExt.Select<cdoImmigrationPaymentTransaction>
                ("PAYMENT_TRANSACTION_NO", "=", payment_transaction_no).FirstOrDefault();
        }
        private static cdoImmigrationPaymentTransaction GetImmigrationPaymentTransactionBySource(string source_ref_value, long source_primary_key)
        {

            if (string.IsNullOrWhiteSpace(source_ref_value) || source_primary_key <= 0)
                return null;

            return dlBase.Select<cdoImmigrationPaymentTransaction>(new string[] { "source_ref_value", "source_primary_key" },
                new string[] { "=", "=" }, new object[] { source_ref_value, source_primary_key }).OrderByDescending(x=>x.payment_immigration_transaction_id).FirstOrDefault();
        }
        public void SetPaymentTransactionByPaymentTranNo(string paymentTransactionNo)
        {
            if (string.IsNullOrWhiteSpace(paymentTransactionNo))
                return;

            cdoImmigrationPaymentTransaction lcdoImmigrationPaymentTransaction =
                dlBaseExt.Select<cdoImmigrationPaymentTransaction>("PAYMENT_TRANSACTION_NO", "=", paymentTransactionNo).FirstOrDefault();
            if (lcdoImmigrationPaymentTransaction != null && lcdoImmigrationPaymentTransaction.payment_immigration_transaction_id > 0)
            {
                ibusImmigrationPaymentTransaction.idoBase = lcdoImmigrationPaymentTransaction;
            }
        }
        private protected void SetPaymentResultPageAsPerCondition()
        {
            if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null &&
                ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id > 0)
            {
                string key = PaymentInterfaceUtility.GetPaymentKeyBasedOnClientCode(ibusImmigrationPaymentTransaction.idoBase.client_code);
                //string key = PaymentInterfaceUtility.GetPaymentKey();
                string PaymentSuccessURL = ConfigurationManager.AppSettings["PaymentResponseUrl"];
                string strPaymentID = AESEncryption.AESEncrypt22(ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id.ToString(), key);
                string ByteString = Encryptor.ByteArrayToString(Encoding.UTF8.GetBytes(strPaymentID));
                string client_code = ibusImmigrationPaymentTransaction.idoBase.client_code;
                ibusImmigrationPaymentTransaction.idoBase.client_navigation_url = PaymentSuccessURL + "?id=" + ByteString + "?clientcode=" + client_code;
                ibusImmigrationPaymentTransaction.idoBase.receiptResponse = ByteString;
            }
        }
        private protected void CheckTransactionState()
        {
            try
            {
                if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null &&
                    ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id > 0)
                {
                    InternalOpen();
                    LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    // SetClientReturnUrl();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
            }
        }
        private protected bool CheckPaymentTransactionIdExistsOrNot(entImmigrationPaymentTransactionForPayment request)
        {
            if (request == null || request.PaymentImmigrationTransactionId <= 0)
            {
                ibusImmigrationPaymentTransaction.idoBase.response_code_description = "Payment transaction id is mandatory.";
                return false;
            }
            return true;
        }
        private protected bool CheckPaymentTransactionIdExistsOrNot(busImmigrationPaymentTransaction request)
        {
            if (request == null || request.idoBase == null || request.idoBase.payment_immigration_transaction_id <= 0)
            {
                ibusImmigrationPaymentTransaction.idoBase.response_code_description = "Payment transaction id is mandatory.";
                return false;
            }
            return true;

        }
        public void LoadImmiPaymentTranasction(long payment_immigration_transaction_id)
        {
            if (payment_immigration_transaction_id <= 0)
                return;

            ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id = payment_immigration_transaction_id;
            InternalOpen();
        }
        private protected void SetInternalErrorMessage()
        {
            ibusImmigrationPaymentTransaction.idoBase.response_code_description = "Internal error at payment system.";
        }
        private protected void SetFailResponseCode()
        {
            ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.FAILURE;
            SetPaymentResultPageAsPerCondition();
        }
        private protected void SetSuccessResponseCode()
        {
            ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.SUCCESS;
            SetClientReturnUrl();
        }


        #region Cancel Payment

        public void CancelImmiPaymentTransaction(long payment_immigration_transaction_id)
        {
            LoadImmiPaymentTranasction(payment_immigration_transaction_id);

            if (ibusImmigrationPaymentTransaction != null && ibusImmigrationPaymentTransaction.idoBase != null &&
                !string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no))
            {
                SetFailResponseCode();
                ibusImmigrationPaymentTransaction.idoBase.response_code_description = "Transaction cancelled.";
                ibusImmigrationPaymentTransaction.idoBase.transaction_status_value = PaymentInterfaceConstants.Payment_Transaction.TransactionStatus.TRANSACTION_STATUS_RESPONSE_RECEIVED;
                CalculateTotalPayableAmount();
                // SetClientReturnUrl();
                InternalSave();
            }
        }

        #endregion

        public void OpenPaymentTransactionByURL(entStringData request)
        {
            try
            {
                //string key = PaymentInterfaceUtility.GetPaymentKey();
                string client_code = GetClientcodefromURL(request.Data);
                string key = PaymentInterfaceUtility.GetPaymentKeyBasedOnClientCode(client_code);
                var Bytes = Decryptor.StringToByteArray(request.Data);
                string str_encdata = System.Text.Encoding.UTF8.GetString(Bytes);
                string decrypt_payment_id = AESEncryption.AESDecrypt22(str_encdata, key);
                if (!string.IsNullOrEmpty(decrypt_payment_id))
                {
                    ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id = Convert.ToInt64(decrypt_payment_id);
                    if (ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id > 0)
                    {
                        Open();
                        LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                        CalculateTotalPayableAmount();
                        SetClientReturnUrl();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        internal void CalculateTotalPayableAmount()
        {
            if (ibusImmigrationPaymentTransaction.idoBase.transaction_amount > 0)
            {
                ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount =
                    Math.Round(ibusImmigrationPaymentTransaction.idoBase.transaction_amount +
                    ibusImmigrationPaymentTransaction.idoBase.transaction_fees, 2, MidpointRounding.AwayFromZero);
            }
        }
        private string SetClientReturnUrl()
        {
            try
            {
                busImmiPaymentReturnData lbusImmiPaymentReturnData = new busImmiPaymentReturnData();

                lbusImmiPaymentReturnData.source_ref_value = ibusImmigrationPaymentTransaction.idoBase.source_ref_value;
                lbusImmiPaymentReturnData.source_primary_key = ibusImmigrationPaymentTransaction.idoBase.source_primary_key;
                lbusImmiPaymentReturnData.debitamount = ibusImmigrationPaymentTransaction.idoBase.TotalPayableAmount;
                lbusImmiPaymentReturnData.responsecode = ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value;
                lbusImmiPaymentReturnData.responsemessage = ibusImmigrationPaymentTransaction.idoBase.response_code_description??string.Empty;
                lbusImmiPaymentReturnData.bank_name = ibusImmigrationPaymentTransaction.ibusProviderMaster.idoBase.provider_display_name;
                lbusImmiPaymentReturnData.transaction_date = ibusImmigrationPaymentTransaction.idoBase.transaction_start_time.ToString();
                lbusImmiPaymentReturnData.transactionno = ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no;
                lbusImmiPaymentReturnData.narration = ibusImmigrationPaymentTransaction.idoBase.narration;
                lbusImmiPaymentReturnData.client_code = ibusImmigrationPaymentTransaction.idoBase.client_code;

                string ser_client_return_data = JsonUtility.SerializeObject(lbusImmiPaymentReturnData);
                if (!string.IsNullOrWhiteSpace(ser_client_return_data))
                {
                    //string security_key = PaymentInterfaceUtility.GetPaymentKey();
                    string security_key = PaymentInterfaceUtility.GetPaymentKeyBasedOnClientCode(ibusImmigrationPaymentTransaction.idoBase.client_code);
                    string enc_client_return_data = AESEncryption.AESEncrypt22(ser_client_return_data, security_key);
                    string ByteString = Encryptor.ByteArrayToString(System.Text.Encoding.UTF8.GetBytes(enc_client_return_data));
                    ibusImmigrationPaymentTransaction.idoBase.client_navigation_url = $"{ibusImmigrationPaymentTransaction.idoBase.immi_return_url}{"?id="}{ByteString}{"?clientcode="}{ibusImmigrationPaymentTransaction.idoBase.client_code}";
                    ibusImmigrationPaymentTransaction.idoBase.receiptResponse = ByteString;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return ibusImmigrationPaymentTransaction.idoBase.client_navigation_url;
        }

        private protected void SetFailExcetionResponse()
        {
            SetFailResponseCode();
            SetInternalErrorMessage();
            InternalSave();
        }
        private protected void CalculateTransactionChargesForEachCardType(List<busProviderMasterCardType> ilstbusProviderMasterCardType, decimal transaction_amount)
        {
            if (transaction_amount <= 0 || ilstbusProviderMasterCardType == null || ilstbusProviderMasterCardType.Count <= 0)
                return;

            foreach (busProviderMasterCardType cardtype in ilstbusProviderMasterCardType)
            {
                decimal transaction_charge_percentage = cardtype.ibusProviderCardTypeTransactionCharges.idoBase.provider_transaction_charge;
                decimal flat_online_transaction_charge = cardtype.ibusProviderCardTypeTransactionCharges.idoBase.flat_online_transaction_charge;
                if (transaction_charge_percentage > 0)
                {
                    cardtype.idoBase.provider_fees_amount = CalculatePaymentTransactionFees(transaction_amount, transaction_charge_percentage);
                }
                else if (flat_online_transaction_charge > 0)
                {
                    cardtype.idoBase.provider_fees_amount = flat_online_transaction_charge;
                }
                cardtype.idoBase.total_amount_to_pay = Math.Round(transaction_amount + cardtype.idoBase.provider_fees_amount, 2, MidpointRounding.AwayFromZero);
            }
        }
        private void CalculateTransactionChargesForEachProvider()
        {
            if (ibusImmigrationPaymentTransaction.ilstbusBankProviderMaster != null && ibusImmigrationPaymentTransaction.ilstbusBankProviderMaster.Count > 0)
                CalculateTransactionChargesForProvider(ibusImmigrationPaymentTransaction.ilstbusBankProviderMaster, ibusImmigrationPaymentTransaction.idoBase.transaction_amount);

            if (ibusImmigrationPaymentTransaction.ilstbusCardProviderMaster != null && ibusImmigrationPaymentTransaction.ilstbusCardProviderMaster.Count > 0)
                CalculateTransactionChargesForProvider(ibusImmigrationPaymentTransaction.ilstbusCardProviderMaster, ibusImmigrationPaymentTransaction.idoBase.transaction_amount);
            
            if (ibusImmigrationPaymentTransaction.ilstbusWalletProviderMaster != null && ibusImmigrationPaymentTransaction.ilstbusWalletProviderMaster.Count > 0)
                CalculateTransactionChargesForProvider(ibusImmigrationPaymentTransaction.ilstbusWalletProviderMaster, ibusImmigrationPaymentTransaction.idoBase.transaction_amount);

        }
        private void CalculateTransactionChargesForProvider(List<busProviderMaster> ilstProviderMaster,decimal transaction_amount)
        {
            if (ilstProviderMaster == null || ilstProviderMaster.Count == 0)
                return;

            foreach(busProviderMaster lbusProviderMaster in  ilstProviderMaster)
            {
                CalculateTransactionChargesForEachCardType(lbusProviderMaster.ilstbusProviderMasterCardType,transaction_amount);
            }
        }

        internal void SetNarration()
        {
            string text = string.Empty;
            if (!string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.source_ref_no))
            {
                text = ibusImmigrationPaymentTransaction.idoBase.source_ref_no;
            }
            else
            {
                text = Convert.ToString(ibusImmigrationPaymentTransaction.idoBase.source_primary_key);
            }
            ibusImmigrationPaymentTransaction.idoBase.narration = "0670-" + text;
        }

        internal decimal CalculatePaymentTransactionFees(decimal applicationFees, decimal feesPercentage)
        {
            if (feesPercentage <= 0)
                return 0;

            decimal actualPercentage = 100 - feesPercentage;
            decimal totalPayableAmount = Math.Round(((applicationFees * 100) / actualPercentage), 2, MidpointRounding.AwayFromZero);

            return totalPayableAmount - applicationFees;
        }

        public List<busImmigrationPaymentTransaction> GetInProgressPaymentTransaction()
        {
            List<busImmigrationPaymentTransaction> lstbusImmigrationPaymentTransaction = new List<busImmigrationPaymentTransaction>();
            try
            {
                lstbusImmigrationPaymentTransaction = dlBase.Select<busImmigrationPaymentTransaction>(
                    new string[] { "PAYMENT_RESPONSE_CODE_VALUE" }, new string[] { "=" }, new object[] { PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.IN_PROGRESS }).ToList();
                if (lstbusImmigrationPaymentTransaction != null && lstbusImmigrationPaymentTransaction.Count > 0)
                {
                    foreach (var obj in lstbusImmigrationPaymentTransaction)
                    {
                        if (obj != null && !string.IsNullOrEmpty(obj.idoBase.provider_type_value) && !string.IsNullOrWhiteSpace(obj.idoBase.provider_request_data))
                        {
                            if (obj.idoBase.provider_type_value == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_VISA ||
                                obj.idoBase.provider_type_value == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_BSP_DEB_CRD ||
                                obj.idoBase.provider_type_value == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_MASTER ||
                                obj.idoBase.provider_type_value == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_AME_EXP ||
                                obj.idoBase.provider_type_value == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_DIN_CLB
                                )
                            {
                                obj.idoBase.PaymentGatewayUrl = blProviderMaster.GetProviderUrl(obj.idoBase.provider_type_value);

                                obj.ibusBSPRequestMessage = (blBSPTransaction.GetBSPRequestDataForStatusCheck(obj.idoBase.provider_request_data,
                                    obj.idoBase.payment_immigration_transaction_id));
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return lstbusImmigrationPaymentTransaction;
        }
        internal string GetInternalErrorMessage()
        {
            return "An internal error occurred at the payment gateway. Please try again later. If the issue persists, contact support for assistance.";
        }

        public static void SetValueForBSPStatusCheck(busImmigrationPaymentTransactionSearchResultSet searchResultSet)
        {
            if (searchResultSet == null)
                return;

            if (!string.IsNullOrEmpty(searchResultSet.provider_type_value))
            {
                if (CheckProviderTypeIsBSP(searchResultSet.provider_type_value))
                {
                    searchResultSet.PaymentGatewayUrl = blProviderMaster.GetProviderUrl(searchResultSet.provider_type_value);

                    if (!string.IsNullOrWhiteSpace(searchResultSet.provider_request_data))
                    {
                        searchResultSet.ibusBSPRequestMessage = (blBSPTransaction.GetBSPRequestDataForStatusCheck(searchResultSet.provider_request_data,searchResultSet.payment_immigration_transaction_id));
                    }
                }
            }
        }

        internal static bool CheckProviderTypeIsBSP(string providerTypeValue)
        {
            if (string.IsNullOrEmpty(providerTypeValue))
                return false;

            if (providerTypeValue == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_VISA ||
                providerTypeValue == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_BSP_DEB_CRD ||
                providerTypeValue == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_MASTER ||
                providerTypeValue == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_AME_EXP ||
                providerTypeValue == PaymentInterfaceConstants.ProviderMaster.ProviderType.PRO_TYPE_DIN_CLB)
            {
                return true;
            }

            return false;
        }


        #region If Payment Success from provider but not in application
        public void InitiatePaymentReceiptIfPaymentSuccessFromProvider(entLongStringData request)
        {
            if (ibusImmigrationPaymentTransaction.errorMsgList == null)
                ibusImmigrationPaymentTransaction.errorMsgList = new List<uMessage>();

            try
            {
                if (ValidatePaymentReceiptIfPaymentSuccessFromProvider(request) && ibusImmigrationPaymentTransaction.errorMsgList != null &&
                    ibusImmigrationPaymentTransaction.errorMsgList.Count == 0)
                {
                    Open();
                    ibusImmigrationPaymentTransaction.idoBase.receiptURL = PaymentInterfaceUtility.GetAppSettingValue("PermitReceiptURL");
                    LoadProviderMaster(ibusImmigrationPaymentTransaction.idoBase.provider_type_value);
                    SetSuccessResponseCode();
                    ibusImmigrationPaymentTransaction.AddInfoMsg("Payment has been processed successfully.");
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private bool ValidatePaymentReceiptIfPaymentSuccessFromProvider(entLongStringData request)
        {
            if (ibusImmigrationPaymentTransaction.errorMsgList == null)
                ibusImmigrationPaymentTransaction.errorMsgList = new List<uMessage>();

            if(request.Data <= 0)
            {
                ibusImmigrationPaymentTransaction.AddErrorMsg("Source Ref Id should be mandatory.");
            }
            if (string.IsNullOrWhiteSpace( request.Data1))
            {
                ibusImmigrationPaymentTransaction.AddErrorMsg("Source Ref Value should be mandatory.");
            }

            if(request.Data > 0 && !string.IsNullOrWhiteSpace(request.Data1))
            {
                CheckPaymentTransactionSourceTypeAndId(request.Data1, request.Data);
                CheckLoggedUserIsValidForAlteringPayment();
            }

            if (ibusImmigrationPaymentTransaction.errorMsgList != null && ibusImmigrationPaymentTransaction.errorMsgList.Count == 0)
                return true;

            return false;
        }

        
        private bool CheckPaymentTransactionSourceTypeAndId(string source_type, long source_primary_key)
        {
            if (ibusImmigrationPaymentTransaction.errorMsgList == null)
                ibusImmigrationPaymentTransaction.errorMsgList = new List<uMessage>();

            cdoImmigrationPaymentTransaction lcdoImmigrationPaymentTransaction = GetImmigrationPaymentTransactionBySource(source_type, source_primary_key);

            if (lcdoImmigrationPaymentTransaction != null &&
                (lcdoImmigrationPaymentTransaction.payment_response_code_value == PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.SUCCESS ||
            lcdoImmigrationPaymentTransaction.payment_response_code_value == PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.IN_PROGRESS))
            {
                ibusImmigrationPaymentTransaction.idoBase.payment_immigration_transaction_id = lcdoImmigrationPaymentTransaction.payment_immigration_transaction_id;
            }
            else if (lcdoImmigrationPaymentTransaction == null)
            {
                ibusImmigrationPaymentTransaction.AddErrorMsg("Payment Transaction not exists for given application.");
            }
            else if (lcdoImmigrationPaymentTransaction.payment_response_code_value != PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.SUCCESS &&
            lcdoImmigrationPaymentTransaction.payment_response_code_value != PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.IN_PROGRESS)
            {
                ibusImmigrationPaymentTransaction.AddErrorMsg("Payment transaction status should be in In-Progress Or Success.");
            }

            if (ibusImmigrationPaymentTransaction.errorMsgList != null && ibusImmigrationPaymentTransaction.errorMsgList.Count == 0)
                return true;

            return false;
        }
        private void CheckLoggedUserIsValidForAlteringPayment()
        {
            if(! PaymentInterfaceUtility.CheckLoggedUserIsConfiguredInGroup(
                PaymentInterfaceConstants.Common.ConfiguredGroup.PaymentAlter_Config_ID,
                PaymentInterfaceConstants.Common.ConfiguredGroup.PaymentAlter_Config_Constatnt,
                PaymentInterfaceConstants.Common.ConfiguredGroup.PaymentAlter_Config_MetaData))
            {
                ibusImmigrationPaymentTransaction.AddErrorMsg("Logger user is not valid for alter payment.");
            }
        }

        public entStringData UpdateOnlinePaymentResponseCodeByManually(string responseCode)
        {
            if(ibusImmigrationPaymentTransaction.errorMsgList == null)
                ibusImmigrationPaymentTransaction.errorMsgList = new List<uMessage>();
            entStringData lentStringData = new entStringData() { Msg = new entIEMessage()};
            entIEMessage lentIEMessage = new entIEMessage();

            try
            {
                CheckLoggedUserIsValidForAlteringPayment();
                if (ibusImmigrationPaymentTransaction.errorMsgList != null && ibusImmigrationPaymentTransaction.errorMsgList.Count <= 0)
                {
                    Open();

                    if (!string.IsNullOrWhiteSpace(ibusImmigrationPaymentTransaction.idoBase.payment_transaction_no))
                    {
                        ibusImmigrationPaymentTransaction.idoBase.payment_response_code_value = responseCode;
                        ibusImmigrationPaymentTransaction.idoBase.transaction_end_time = DateTime.Now;
                        InternalSave();

                        if (PaymentInterfaceConstants.Payment_Transaction.PaymentResponseStatus.SUCCESS == responseCode)
                            SetSuccessResponseCode();
                        else
                            SetFailResponseCode();

                        lentStringData.Data = ibusImmigrationPaymentTransaction.idoBase.receiptResponse;
                    }
                    return lentStringData;
                }
                ibusImmigrationPaymentTransaction.ConvertBusErrorToEntError(ref lentIEMessage);
                lentStringData.Msg = lentIEMessage;
            }
            catch (Exception e)
            {
                throw;
            }
            return lentStringData;
        }


        #endregion
    }
}
