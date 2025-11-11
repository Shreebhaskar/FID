using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
  
    [DataContract]
    [Serializable]
    public partial class busUserMessage : busBase
    {
        public busUserMessage()
        {
            idoBase = new cdoUserMessage();

        }

        [DataMember]
        public cdoUserMessage idoBase { get; set; }
        [DataMember]
        public List<busUserMessage> ilstTodaysMessages { get; set; }

        [DataMember]
        public List<busUserMessage> ilstYesterdayMessages { get; set; }

        [DataMember]
        public List<busUserMessage> ilstOlderMessages { get; set; }
        //[DataMember]
        //public List<busConfigValue> ilstCategory { get; set; }

        //[DataMember]
        //public List<busConfigValue> ilstTransaction { get; set; }

        //[DataMember]
        //public List<busConfigValue> ilstReason { get; set; }
      




    }
}
