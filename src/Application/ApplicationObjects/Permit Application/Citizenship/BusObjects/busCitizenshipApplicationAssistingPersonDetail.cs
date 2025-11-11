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
    public partial class busCitizenshipApplicationAssistingPersonDetail : busBase
    {
        public busCitizenshipApplicationAssistingPersonDetail()
        {
            idoBase = new cdoCitizenshipApplicationAssistingPersonDetail();
            ientbussinessAddress = new entAddress();
            ilstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
        }

        [DataMember]
        public cdoCitizenshipApplicationAssistingPersonDetail idoBase { get; set; }

        [DataMember]
        public entAddress ientbussinessAddress { get; set; }

        [DataMember]
        public List<busCitizenshipApplicationDocuments> ilstbusCitizenshipApplicationDocuments { get; set; }
    }
}
