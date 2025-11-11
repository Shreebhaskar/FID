using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.SecurityServices;
using PaymentInterface.BusinessObjects;

namespace ExternalBusinessLogics
{
    public static class Encryptor
    {
        public static string CreateEncryptedPaymentTransactionRequest(string data,string ClientCode ="")
        {
            if (string.IsNullOrWhiteSpace(data))
                return string.Empty;

            string clientcode =ValidatePaymentClientCode(ClientCode);
            if (string.IsNullOrWhiteSpace(clientcode))
                return string.Empty;

            string eny_data = GetEncryptedPaymentRequest(data);
            string fidPaymentGatewayUrl = ConfigurationManager.AppSettings["ImmiPaymentGatewayUrl"];
            return $"{fidPaymentGatewayUrl}?id={eny_data}?clientcode={ClientCode}";
        }

        public static string GetEncryptedPaymentRequest(string data)
        {
            if (string.IsNullOrEmpty(data))
                return string.Empty;

            try
            {
                string key = Galaxy.Common.ConfigurationManager.AppSettings["ImmiPaymentGatewayKey"];
                string encrypted_data = AESEncryption.AESEncrypt22(data, key);
                return ByteArrayToString(System.Text.Encoding.UTF8.GetBytes(encrypted_data));
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return string.Empty;
        }
        public static string ByteArrayToString(byte[] ba)
        {
            return BitConverter.ToString(ba).Replace("-", "");
        }

        public static string ValidatePaymentClientCode(string data)
        {
            cdoClient lcdoClient = new cdoClient();

            if (string.IsNullOrEmpty(data))
                return string.Empty;

            try
            {
                lcdoClient= dlBase.Select<cdoClient>(new string[] { "CLIENT_CODE" }, new string[] { "=" }, new object[] { data }).FirstOrDefault();
                if(lcdoClient != null)
                {
                    return lcdoClient.client_code;
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
            return string.Empty;
        }
    }
}
