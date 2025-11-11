using ApplicationEntity;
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
    public partial class busAgentDocuments
    {
        public void GetBus(entAgentDocuments aentAgentDocuments)
        {
            Mapper.GetBus(aentAgentDocuments, this.idoBase);

            this.ientDocumentFile = new entDocumentFile();
            if (aentAgentDocuments.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentAgentDocuments.PentDocumentFile;
            }
        }

        public entAgentDocuments GetProto()
        {
            entAgentDocuments lentAgentDocuments = new entAgentDocuments();
            Mapper.GetProto(this.idoBase, lentAgentDocuments);

            lentAgentDocuments.PentDocumentFile = new entDocumentFile();
            lentAgentDocuments.PentDocumentFile = this?.ientDocumentFile;
            CommonMapper.SetMessages(this, lentAgentDocuments);
            return lentAgentDocuments;
        }
    }
}
