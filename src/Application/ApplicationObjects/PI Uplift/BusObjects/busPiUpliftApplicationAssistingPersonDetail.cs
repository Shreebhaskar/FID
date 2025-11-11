using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationAssistingPersonDetail : busBase
    {
        public busPiUpliftApplicationAssistingPersonDetail()
        {
            idoBase = new cdoPiUpliftApplicationAssistingPersonDetail();
            ientbussinessAddress = new entAddress();
            ilstbusPiUpliftApplicationDocuments = new List<busPiUpliftApplicationDocuments>();
        }
        [DataMember]

        public cdoPiUpliftApplicationAssistingPersonDetail idoBase { get; set; }

        [DataMember]
        public entAddress ientbussinessAddress { get; set; }

        [DataMember]
        public List<busPiUpliftApplicationDocuments> ilstbusPiUpliftApplicationDocuments { get; set; }
    }
}
