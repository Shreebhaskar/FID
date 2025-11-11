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
        public partial class busStudentPermitStatusHistory
    {
            public void GetBus(entStudentPermitStatusHistory aentStudentPermitStatusHistory)
            {
                Mapper.GetBus(aentStudentPermitStatusHistory, this.idoBase);
              
            }

            public entStudentPermitStatusHistory GetProto()
            {
                entStudentPermitStatusHistory lentStudentPermitStatusHistory = new entStudentPermitStatusHistory();
                Mapper.GetProto(this.idoBase, lentStudentPermitStatusHistory);

                CommonMapper.SetMessages(this, lentStudentPermitStatusHistory);
                return lentStudentPermitStatusHistory;
            }
        }
    }
