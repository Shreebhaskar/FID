
using Galaxy.Common;
using System.Runtime.Serialization;

namespace PaymentInterface.BusinessObjects
{
    public class cdoImmigrationProviderAccount : doImmigrationProviderAccount
    {
        public cdoImmigrationProviderAccount()
        {
            provider_type_id = PaymentInterfaceConstants.ProviderMaster.ProviderType.PROVIDER_TYPE_ID;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string provider_type_description { get; set; }
    }
}
