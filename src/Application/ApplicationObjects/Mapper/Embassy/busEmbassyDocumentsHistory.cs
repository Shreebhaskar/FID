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
        public partial class busEmbassyDocumentsHistory
        {
            public void GetBus(entEmbassyDocumentsHistory aentEmbassyDocumentsHistory)
            {
                Mapper.GetBus(aentEmbassyDocumentsHistory, this.idoBase);
              
            }

            public entEmbassyDocumentsHistory GetProto()
            {
                entEmbassyDocumentsHistory lentEmbassyDocumentsHistory = new entEmbassyDocumentsHistory();
                Mapper.GetProto(this.idoBase, lentEmbassyDocumentsHistory);

                CommonMapper.SetMessages(this, lentEmbassyDocumentsHistory);
                return lentEmbassyDocumentsHistory;
            }
        }
    }
