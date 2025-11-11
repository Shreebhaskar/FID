using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    public partial class busDocumentFile : busBase
    {
        public busDocumentFile()
        {
            idoBase = new cdoDocumentFile();
        }


        [DataMember]
        public cdoDocumentFile idoBase { get; set; }
    }
}
