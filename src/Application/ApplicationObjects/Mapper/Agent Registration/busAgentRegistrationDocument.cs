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
    public partial class busAgentRegistrationDocument
    {
        public void GetBus(entAgentRegistrationDocument aentAgentRegistrationDocument)
        {
            Mapper.GetBus(aentAgentRegistrationDocument, this.idoBase);

            if (aentAgentRegistrationDocument.IentDocumentFile != null)
            {
                this.ientDocumentFile = new Master.Entity.entDocumentFile();
                this.ientDocumentFile = aentAgentRegistrationDocument.IentDocumentFile;
            }
            if (aentAgentRegistrationDocument.PlstentAgentRegistrationDocumentRejectionReason != null && aentAgentRegistrationDocument.PlstentAgentRegistrationDocumentRejectionReason.Count > 0)
            {
                foreach (var lentAgentRegistrationAssignedOfficerHistory in aentAgentRegistrationDocument.PlstentAgentRegistrationDocumentRejectionReason)
                {
                    busAgentRegistrationDocumentRejectionReason lbusAgentRegistrationDocumentRejectionReason = new busAgentRegistrationDocumentRejectionReason();
                    lbusAgentRegistrationDocumentRejectionReason.GetBus(lentAgentRegistrationAssignedOfficerHistory);
                    this.ilstbusAgentRegistrationDocumentRejectionReason.Add(lbusAgentRegistrationDocumentRejectionReason);
                }
            }

            if (aentAgentRegistrationDocument.PentDDLData != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentAgentRegistrationDocument.PentDDLData;
            }
        }

        public entAgentRegistrationDocument GetProto()
        {
            entAgentRegistrationDocument lentAgentRegistrationDocument = new entAgentRegistrationDocument();
            Mapper.GetProto(this.idoBase, lentAgentRegistrationDocument);

            if (this.ientDocumentFile != null)
            {
                lentAgentRegistrationDocument.IentDocumentFile = new Master.Entity.entDocumentFile();
                lentAgentRegistrationDocument.IentDocumentFile = this.ientDocumentFile;
            }
            else
            {
                lentAgentRegistrationDocument.IentDocumentFile = new Master.Entity.entDocumentFile();
            }
            if (this.ilstbusAgentRegistrationDocumentRejectionReason != null && this.ilstbusAgentRegistrationDocumentRejectionReason.Count > 0)
            {
                foreach (busAgentRegistrationDocumentRejectionReason obj in this.ilstbusAgentRegistrationDocumentRejectionReason)
                {
                    lentAgentRegistrationDocument.PlstentAgentRegistrationDocumentRejectionReason.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentAgentRegistrationDocument.PentDDLData = new ITGCommonServiceContract.entDDLClass();
                lentAgentRegistrationDocument.PentDDLData = this.ientDDLClass;
            }
            else
            {
                lentAgentRegistrationDocument.PentDDLData = new ITGCommonServiceContract.entDDLClass();
            }

            CommonMapper.SetMessages(this, lentAgentRegistrationDocument);
            return lentAgentRegistrationDocument;
        }

        public entAgentRegistrationDocumentList GetProto(List<busAgentRegistrationDocument> alstbusAgentRegistrationDocument)
        {
            entAgentRegistrationDocumentList lentAgentRegistrationDocumentList = new entAgentRegistrationDocumentList();

            if (alstbusAgentRegistrationDocument != null && alstbusAgentRegistrationDocument.Count > 0)
            {
                foreach(var item in alstbusAgentRegistrationDocument)
                {
                    lentAgentRegistrationDocumentList.PlstentAgentRegistrationDocument.Add(item.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentAgentRegistrationDocumentList);
            return lentAgentRegistrationDocumentList;
        }
    }
}
