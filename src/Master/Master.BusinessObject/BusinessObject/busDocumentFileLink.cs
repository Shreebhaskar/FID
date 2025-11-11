using Galaxy.BaseObjects;
using System;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busDocumentFileLink : busBase
    {
        public busDocumentFileLink()
        {
            idoBase = new cdoDocumentFileLink();
        }

        [DataMember]
        public cdoDocumentFileLink idoBase { get; set; }

    }
}
