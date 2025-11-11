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
        public partial class busEmployerDocumentsHistory
        {
            public void GetBus(entEmployerDocumentsHistory aentEmployerDocumentsHistory)
            {
                Mapper.GetBus(aentEmployerDocumentsHistory, this.idoBase);
              
            }

            public entEmployerDocumentsHistory GetProto()
            {
                entEmployerDocumentsHistory lentEmployerDocumentsHistory = new entEmployerDocumentsHistory();
                Mapper.GetProto(this.idoBase, lentEmployerDocumentsHistory);

                CommonMapper.SetMessages(this, lentEmployerDocumentsHistory);
                return lentEmployerDocumentsHistory;
            }
        }
    }
