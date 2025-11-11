using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using ITGCommonServiceContract;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationDocuments : busBase
    {
        public busPiUpliftApplicationDocuments()
        {
            idoBase = new cdoPiUpliftApplicationDocuments();
            lstbusPiUpliftApplicationDocumentDetail = new List<busPiUpliftApplicationDocumentDetail>();
        }
        [DataMember]

        public cdoPiUpliftApplicationDocuments idoBase { get; set; }


        [DataMember]
        public List<busPiUpliftApplicationDocumentDetail> lstbusPiUpliftApplicationDocumentDetail { get; set; }

        [DataMember]
        public entDDLClass ientDDLClass { get; set; }
    }
}
