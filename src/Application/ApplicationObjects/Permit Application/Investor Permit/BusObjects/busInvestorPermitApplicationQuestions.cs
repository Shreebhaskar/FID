using Galaxy.BaseObjects;
using Master.Entity;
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
    public partial class busInvestorPermitApplicationQuestions : busBase
    {
        public busInvestorPermitApplicationQuestions()
        {
            idoBase = new cdoWorkPermitApplicationQuestions();
         
        }
        [DataMember]
        public cdoWorkPermitApplicationQuestions idoBase { get; set; }
    }
}
