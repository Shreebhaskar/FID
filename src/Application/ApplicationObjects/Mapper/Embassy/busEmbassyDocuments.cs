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
    public partial class busEmbassyDocuments
    {
        public void GetBus(entEmbassyDocuments aentEmbassyDocuments)
        {
            Mapper.GetBus(aentEmbassyDocuments, this.idoBase);

            this.idoBase.isforForigner = aentEmbassyDocuments.IsforForigner;
            this.ientDocumentFile = new entDocumentFile();
            if (aentEmbassyDocuments.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentEmbassyDocuments.PentDocumentFile;
            }
        }

        public entEmbassyDocuments GetProto()
        {
            entEmbassyDocuments lentEmbassyDocuments = new entEmbassyDocuments();
            Mapper.GetProto(this.idoBase, lentEmbassyDocuments);
            lentEmbassyDocuments.IsforForigner = this.idoBase.isforForigner;
            if (this.ientDocumentFile != null)
            {
                lentEmbassyDocuments.PentDocumentFile = new Master.Entity.entDocumentFile();
                lentEmbassyDocuments.PentDocumentFile = this.ientDocumentFile;
            }
            else
            {
                lentEmbassyDocuments.PentDocumentFile = new Master.Entity.entDocumentFile();
            }
            CommonMapper.SetMessages(this, lentEmbassyDocuments);
            return lentEmbassyDocuments;
        }
    }
}
