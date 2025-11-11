using Galaxy.BaseObjectLogics;
using PaymentInterface.BusinessObjects;
using System.Data;

namespace PaymentInterface.BusinessLogics
{
    public class blImmigrationProviderAccount : blBase
    {
        public blImmigrationProviderAccount(busImmigrationProviderAccount abusImmigrationProviderAccount) : base(abusImmigrationProviderAccount)
        {
            ibusImmigrationProviderAccount = abusImmigrationProviderAccount;
        }
        public busImmigrationProviderAccount ibusImmigrationProviderAccount;

        internal static busImmigrationProviderAccount GetImmigrationPaymentTransactionAccount(string provider_type_value)
        {
            if (string.IsNullOrWhiteSpace(provider_type_value))
                return null;

            return dlBase.Select<busImmigrationProviderAccount>(@"SELECT TOP 1 IPA.* FROM APP_IMMIGRATION_PROVIDER_ACCOUNT IPA WITH(NOLOCK) 
            LEFT JOIN APP_PROVIDER_MASTER PM WITH(NOLOCK) ON PM.PROVIDER_MASTER_ID = IPA.PROVIDER_MASTER_ID
            WHERE PM.PROVIDER_TYPE_VALUE =  @PROVIDER_TYPE_VALUE;",
            new string[] { "@PROVIDER_TYPE_VALUE" },new string[] { provider_type_value }).FirstOrDefault();

        }
    }
}
