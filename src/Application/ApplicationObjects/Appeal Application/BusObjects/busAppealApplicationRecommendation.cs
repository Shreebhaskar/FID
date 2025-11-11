using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{ 
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busAppealApplicationRecommendation : busBase
    {
        public busAppealApplicationRecommendation()
        {
            idoBase = new cdoAppealApplicationRecommendation();

        }

        [DataMember]
        public cdoAppealApplicationRecommendation idoBase { get; set; }



    }
}
