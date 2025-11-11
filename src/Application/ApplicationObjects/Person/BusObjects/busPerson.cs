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
    public class busPerson : busBase
    {

        public busPerson()
        {
            idoBase = new cdoPerson();
        }

        [DataMember]
        public cdoPerson idoBase { get; set; }         

    }
}
