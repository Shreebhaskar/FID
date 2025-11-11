using Galaxy.BaseObjects;
using System;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busPhotoFile : busBase
    {
        public busPhotoFile()
        {
            idoBase = new cdoPhotoFile();
            ibusPhotoFileLink = new busPhotoFileLink();
        }

        [DataMember]
        public cdoPhotoFile idoBase { get; set; }

        [DataMember]
        public busPhotoFileLink ibusPhotoFileLink { get; set; }

    }
}
