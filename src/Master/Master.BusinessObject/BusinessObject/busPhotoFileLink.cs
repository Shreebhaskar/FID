using Galaxy.BaseObjects;
using System;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busPhotoFileLink : busBase
    {
        public busPhotoFileLink()
        {
            idoBase = new cdoPhotoFileLink();
        }

        [DataMember]
        public cdoPhotoFileLink idoBase { get; set; }

    }
}
