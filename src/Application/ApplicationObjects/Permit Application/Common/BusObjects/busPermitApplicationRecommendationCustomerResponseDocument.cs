using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busPermitApplicationRecommendationCustomerResponseDocument : busBase
    {
        public busPermitApplicationRecommendationCustomerResponseDocument()
        {
            idoBase = new cdoPermitApplicationRecommendationCustomerResponseDocument();

            lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();
        }

        [DataMember]
        public cdoPermitApplicationRecommendationCustomerResponseDocument idoBase { get; set; }


        [DataMember]
        public List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail { get; set; }
    }
} 
