using System.Runtime.Serialization;


namespace PaymentInterface.BusinessObjects
{
    [DataContract]
    [Serializable]
    public class cdoProviderMasterLogo : doProviderMasterLogo
    {
        public cdoProviderMasterLogo()
        {

        }

        [DataMember]
        public string strimage { get; set; }

        
    }
}
