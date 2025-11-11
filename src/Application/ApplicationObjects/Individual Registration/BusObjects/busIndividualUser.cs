using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busIndividualUser : busBase
    {
        public busIndividualUser()
        {
            idoBase = new cdoIndividualUser();
        }


        [DataMember]
        public cdoIndividualUser idoBase { get; set; }

        [DataMember]
        public entPhotoFile ientPhotoFile { get; set; }
    }
}
