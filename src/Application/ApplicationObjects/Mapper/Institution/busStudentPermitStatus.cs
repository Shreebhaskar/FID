using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busStudentPermitStatus
    {
        public void GetBus(entStudentPermitStatus aentStudentPermitStatus)
        {
            Mapper.GetBus(aentStudentPermitStatus, this.idoBase);

            this.ibusPermit = new busPermit();
            if (aentStudentPermitStatus.PentPermit != null)
            {
                this.ibusPermit.GetBus(aentStudentPermitStatus.PentPermit);
            }

            if (aentStudentPermitStatus.PlstentStudentPermitStatusHistory != null && aentStudentPermitStatus.PlstentStudentPermitStatusHistory.Count > 0)
            {
                foreach (var lentStudentPermitStatusHistory in aentStudentPermitStatus.PlstentStudentPermitStatusHistory)
                {
                    busStudentPermitStatusHistory lbusStudentPermitStatusHistory = new busStudentPermitStatusHistory();
                    lbusStudentPermitStatusHistory.GetBus(lentStudentPermitStatusHistory);
                    this.ilstbusStudentPermitStatusHistory.Add(lbusStudentPermitStatusHistory);
                }
            }

        }

        public entStudentPermitStatus GetProto()
        {
            entStudentPermitStatus lentStudentPermitStatus = new entStudentPermitStatus();
            Mapper.GetProto(this.idoBase, lentStudentPermitStatus);

            lentStudentPermitStatus.PentPermit = new entPermit();
            lentStudentPermitStatus.PentPermit = this?.ibusPermit?.GetProto();

            if (this.ilstbusStudentPermitStatusHistory != null && this.ilstbusStudentPermitStatusHistory.Count > 0)
            {
                foreach (busStudentPermitStatusHistory obj in this.ilstbusStudentPermitStatusHistory)
                {
                    lentStudentPermitStatus.PlstentStudentPermitStatusHistory.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentStudentPermitStatus);
            return lentStudentPermitStatus;
        }
    }
}
