using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace PaymentInterface.BusinessObjects
{
    public partial class busProviderMasterLogo : busBase
    {
        public busProviderMasterLogo()
        {
            idoBase = new cdoProviderMasterLogo();
        }

        [DataMember]
        public cdoProviderMasterLogo idoBase { get; set; }
        
    }
}
