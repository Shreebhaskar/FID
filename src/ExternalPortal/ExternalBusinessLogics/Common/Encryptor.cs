using Galaxy.Common;
using Galaxy.SecurityServices;

namespace ExternalBusinessLogics
{
    public static class Encryptor
    {
        public static string CreateEncryptedPaymentTransactionRequest(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
                return string.Empty;

            string eny_data = GetEncryptedPaymentRequest(data);
            string fidPaymentGatewayUrl = ConfigurationManager.AppSettings["ImmiPaymentGatewayUrl"];
            return $"{fidPaymentGatewayUrl}?id={eny_data}";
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
    }
}
