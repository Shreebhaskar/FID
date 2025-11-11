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
    public partial class busInstitutionDocuments
    {
        public void GetBus(entInstitutionDocuments aentInstitutionDocuments)
        {
            Mapper.GetBus(aentInstitutionDocuments, this.idoBase);

            this.idoBase.isforForigner = aentInstitutionDocuments.IsforForigner;
            this.ientDocumentFile = new entDocumentFile();
            if (aentInstitutionDocuments.PentDocumentFile != null)
            {
                this.ientDocumentFile = aentInstitutionDocuments.PentDocumentFile;
            }
        }

        public entInstitutionDocuments GetProto()
        {
            entInstitutionDocuments lentInstitutionDocuments = new entInstitutionDocuments();
            Mapper.GetProto(this.idoBase, lentInstitutionDocuments);
            lentInstitutionDocuments.IsforForigner = this.idoBase.isforForigner;
            if (this.ientDocumentFile != null)
            {
                lentInstitutionDocuments.PentDocumentFile = new Master.Entity.entDocumentFile();
                lentInstitutionDocuments.PentDocumentFile = this.ientDocumentFile;
            }
            else
            {
                lentInstitutionDocuments.PentDocumentFile = new Master.Entity.entDocumentFile();
            }
            CommonMapper.SetMessages(this, lentInstitutionDocuments);
            return lentInstitutionDocuments;
        }
    }
}
