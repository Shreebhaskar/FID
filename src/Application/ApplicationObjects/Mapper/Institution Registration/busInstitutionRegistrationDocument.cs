using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInstitutionRegistrationDocument
    {
        public void GetBus(entInstitutionRegistrationDocument aentInstitutionRegistrationDocument)
        {
            Mapper.GetBus(aentInstitutionRegistrationDocument, this.idoBase);
            if (aentInstitutionRegistrationDocument.IentDocumentFile != null)
            {
                this.ientDocumentFile = new Master.Entity.entDocumentFile();
                this.ientDocumentFile = aentInstitutionRegistrationDocument.IentDocumentFile;
            }
            if (aentInstitutionRegistrationDocument.PlstentInstitutionRegistrationDocumentRejectionReason != null && aentInstitutionRegistrationDocument.PlstentInstitutionRegistrationDocumentRejectionReason.Count > 0)
            {
                foreach (var lentInstitutionRegistrationDocumentRejectionReason in aentInstitutionRegistrationDocument.PlstentInstitutionRegistrationDocumentRejectionReason)
                {
                    busInstitutionRegistrationDocumentRejectionReason lbusInstitutionRegistrationDocumentRejectionReason = new busInstitutionRegistrationDocumentRejectionReason();
                    lbusInstitutionRegistrationDocumentRejectionReason.GetBus(lentInstitutionRegistrationDocumentRejectionReason);
                    this.ilstbusInstitutionRegistrationDocumentRejectionReason.Add(lbusInstitutionRegistrationDocumentRejectionReason);
                }
            }

            if (aentInstitutionRegistrationDocument.PentDDLData != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentInstitutionRegistrationDocument.PentDDLData;
            }
        }

        public entInstitutionRegistrationDocument GetProto()
        {
            entInstitutionRegistrationDocument lentInstitutionRegistrationDocument = new entInstitutionRegistrationDocument();
            Mapper.GetProto(this.idoBase, lentInstitutionRegistrationDocument);
            if (this.ientDocumentFile != null)
            {
                lentInstitutionRegistrationDocument.IentDocumentFile = new Master.Entity.entDocumentFile();
                lentInstitutionRegistrationDocument.IentDocumentFile = this.ientDocumentFile;
            }
            else
            {
                lentInstitutionRegistrationDocument.IentDocumentFile = new Master.Entity.entDocumentFile();
            }
            if (this.ilstbusInstitutionRegistrationDocumentRejectionReason != null && this.ilstbusInstitutionRegistrationDocumentRejectionReason.Count > 0)
            {
                foreach (busInstitutionRegistrationDocumentRejectionReason obj in this.ilstbusInstitutionRegistrationDocumentRejectionReason)
                {
                    lentInstitutionRegistrationDocument.PlstentInstitutionRegistrationDocumentRejectionReason.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentInstitutionRegistrationDocument.PentDDLData = new ITGCommonServiceContract.entDDLClass();
                lentInstitutionRegistrationDocument.PentDDLData = this.ientDDLClass;
            }
            else
            {
                lentInstitutionRegistrationDocument.PentDDLData = new ITGCommonServiceContract.entDDLClass();
            }
            CommonMapper.SetMessages(this, lentInstitutionRegistrationDocument);
            return lentInstitutionRegistrationDocument;
        }

        public entInstitutionRegistrationDocumentList GetProto(List<busInstitutionRegistrationDocument> alstbusInstitutionRegistrationDocument)
        {
            entInstitutionRegistrationDocumentList lentInstitutionRegistrationDocumentList = new entInstitutionRegistrationDocumentList();

            if (alstbusInstitutionRegistrationDocument != null && alstbusInstitutionRegistrationDocument.Count > 0)
            {
                foreach (var item in alstbusInstitutionRegistrationDocument)
                {
                    lentInstitutionRegistrationDocumentList.PlstentInstitutionRegistrationDocument.Add(item.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentInstitutionRegistrationDocumentList);
            return lentInstitutionRegistrationDocumentList;
        }
    }
}
