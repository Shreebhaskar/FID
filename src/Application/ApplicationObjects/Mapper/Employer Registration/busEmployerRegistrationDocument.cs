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
    public partial class busEmployerRegistrationDocument
    {
        public void GetBus(entEmployerRegistrationDocument aentEmployerRegistrationDocument)
        {
            Mapper.GetBus(aentEmployerRegistrationDocument, this.idoBase);
            if (aentEmployerRegistrationDocument.IentDocumentFile != null)
            {
                this.ientDocumentFile = new Master.Entity.entDocumentFile();
                this.ientDocumentFile = aentEmployerRegistrationDocument.IentDocumentFile;
            }
            if (aentEmployerRegistrationDocument.PlstentEmployerRegistrationDocumentRejectionReason != null && aentEmployerRegistrationDocument.PlstentEmployerRegistrationDocumentRejectionReason.Count > 0)
            {
                foreach (var lentEmployerRegistrationDocumentRejectionReason in aentEmployerRegistrationDocument.PlstentEmployerRegistrationDocumentRejectionReason)
                {
                    busEmployerRegistrationDocumentRejectionReason lbusEmployerRegistrationDocumentRejectionReason = new busEmployerRegistrationDocumentRejectionReason();
                    lbusEmployerRegistrationDocumentRejectionReason.GetBus(lentEmployerRegistrationDocumentRejectionReason);
                    this.ilstbusEmployerRegistrationDocumentRejectionReason.Add(lbusEmployerRegistrationDocumentRejectionReason);
                }
            }

            if (aentEmployerRegistrationDocument.PentDDLData != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentEmployerRegistrationDocument.PentDDLData;
            }
        }

        public entEmployerRegistrationDocument GetProto()
        {
            entEmployerRegistrationDocument lentEmployerRegistrationDocument = new entEmployerRegistrationDocument();
            Mapper.GetProto(this.idoBase, lentEmployerRegistrationDocument);
            if (this.ientDocumentFile != null)
            {
                lentEmployerRegistrationDocument.IentDocumentFile = new Master.Entity.entDocumentFile();
                lentEmployerRegistrationDocument.IentDocumentFile = this.ientDocumentFile;
            }
            else
            {
                lentEmployerRegistrationDocument.IentDocumentFile = new Master.Entity.entDocumentFile();
            }
            if (this.ilstbusEmployerRegistrationDocumentRejectionReason != null && this.ilstbusEmployerRegistrationDocumentRejectionReason.Count > 0)
            {
                foreach (busEmployerRegistrationDocumentRejectionReason obj in this.ilstbusEmployerRegistrationDocumentRejectionReason)
                {
                    lentEmployerRegistrationDocument.PlstentEmployerRegistrationDocumentRejectionReason.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentEmployerRegistrationDocument.PentDDLData = new ITGCommonServiceContract.entDDLClass();
                lentEmployerRegistrationDocument.PentDDLData = this.ientDDLClass;
            }
            else
            {
                lentEmployerRegistrationDocument.PentDDLData = new ITGCommonServiceContract.entDDLClass();
            }
            CommonMapper.SetMessages(this, lentEmployerRegistrationDocument);
            return lentEmployerRegistrationDocument;
        }

        public entEmployerRegistrationDocumentList GetProto(List<busEmployerRegistrationDocument> alstbusEmployerRegistrationDocument)
        {
            entEmployerRegistrationDocumentList lentEmployerRegistrationDocumentList = new entEmployerRegistrationDocumentList();

            if (alstbusEmployerRegistrationDocument != null && alstbusEmployerRegistrationDocument.Count > 0)
            {
                foreach (var item in alstbusEmployerRegistrationDocument)
                {
                    lentEmployerRegistrationDocumentList.PlstentEmployerRegistrationDocument.Add(item.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentEmployerRegistrationDocumentList);
            return lentEmployerRegistrationDocumentList;
        }
    }
}
