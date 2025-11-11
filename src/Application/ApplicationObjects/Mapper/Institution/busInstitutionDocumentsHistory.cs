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
        public partial class busInstitutionDocumentsHistory
        {
            public void GetBus(entInstitutionDocumentsHistory aentInstitutionDocumentsHistory)
            {
                Mapper.GetBus(aentInstitutionDocumentsHistory, this.idoBase);
              
            }

            public entInstitutionDocumentsHistory GetProto()
            {
                entInstitutionDocumentsHistory lentInstitutionDocumentsHistory = new entInstitutionDocumentsHistory();
                Mapper.GetProto(this.idoBase, lentInstitutionDocumentsHistory);

                CommonMapper.SetMessages(this, lentInstitutionDocumentsHistory);
                return lentInstitutionDocumentsHistory;
            }
        }
    }
