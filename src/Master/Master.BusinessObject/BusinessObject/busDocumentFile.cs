using Galaxy.BaseObjects;
using System;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busDocumentFile : busBase
    {
        public busDocumentFile()
        {
            idoBase = new cdoDocumentFile();
            ibusDocumentFileLink = new busDocumentFileLink();
        }

        [DataMember]
        public cdoDocumentFile idoBase { get; set; }


        [DataMember]
        public busDocumentFileLink ibusDocumentFileLink { get; set; }

        
    }
}
