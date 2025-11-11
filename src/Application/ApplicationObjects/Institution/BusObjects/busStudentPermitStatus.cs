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
    public partial class busStudentPermitStatus : busBase
    {
        public busStudentPermitStatus()
        {
            idoBase = new cdoStudentPermitStatus();
            ibusPermit = new busPermit();

            ilstbusStudentPermitStatusHistory = new List<busStudentPermitStatusHistory>();
        }

        [DataMember]
        public cdoStudentPermitStatus idoBase { get; set; }

        [DataMember]
        public busPermit ibusPermit { get; set; }

        [DataMember]
        public List<busStudentPermitStatusHistory> ilstbusStudentPermitStatusHistory { get; set; }
    }
}
