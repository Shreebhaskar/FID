using Galaxy.BaseObjects;
using Galaxy.Common;
using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busEmployerDocuments
    {
        public void GetBus(entEmployerDocuments aentEmployerDocuments)
        {
            Mapper.GetBus(aentEmployerDocuments, this.idoBase);

            this.idoBase.isforForigner = aentEmployerDocuments.IsforForigner;
            this.ientDocumentFile = new entDocumentFile();
            if (aentEmployerDocuments.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentEmployerDocuments.PentDocumentFile;
            }
        }

        public entEmployerDocuments GetProto()
        {
            entEmployerDocuments lentEmployerDocuments = new entEmployerDocuments();
            Mapper.GetProto(this.idoBase, lentEmployerDocuments);
            lentEmployerDocuments.IsforForigner = this.idoBase.isforForigner;
            if (this.ientDocumentFile != null)
            {
                lentEmployerDocuments.PentDocumentFile = new Master.Entity.entDocumentFile();
                lentEmployerDocuments.PentDocumentFile = this.ientDocumentFile;
            }
            else
            {
                lentEmployerDocuments.PentDocumentFile = new Master.Entity.entDocumentFile();
            }
            CommonMapper.SetMessages(this, lentEmployerDocuments);
            return lentEmployerDocuments;
        }
    }
}
