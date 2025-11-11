using Galaxy.BaseObjects;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationDocuments : busBase
    {
        public busCitizenshipApplicationDocuments() 
        {
            idoBase = new cdoCitizenshipApplicationDocuments();
            ilstbusCitizenshipApplicationDocumentDetail = new List<busCitizenshipApplicationDocumentDetail>();
        }
        [DataMember]
        public cdoCitizenshipApplicationDocuments idoBase { get; set; }


        [DataMember]
        public List<busCitizenshipApplicationDocumentDetail> ilstbusCitizenshipApplicationDocumentDetail { get; set; }

        [DataMember]
        public entDDLClass ientDDLClass { get; set; }
    }
}
