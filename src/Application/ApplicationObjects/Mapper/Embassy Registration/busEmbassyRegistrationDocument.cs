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
    public partial class busEmbassyRegistrationDocument
    {
        public void GetBus(entEmbassyRegistrationDocument aentEmbassyRegistrationDocument)
        {
            Mapper.GetBus(aentEmbassyRegistrationDocument, this.idoBase);
            if (aentEmbassyRegistrationDocument.IentDocumentFile != null)
            {
                this.ientDocumentFile = new Master.Entity.entDocumentFile();
                this.ientDocumentFile = aentEmbassyRegistrationDocument.IentDocumentFile;
            }
            if (aentEmbassyRegistrationDocument.PlstentEmbassyRegistrationDocumentRejectionReason != null && aentEmbassyRegistrationDocument.PlstentEmbassyRegistrationDocumentRejectionReason.Count > 0)
            {
                foreach (var lentEmbassyRegistrationDocumentRejectionReason in aentEmbassyRegistrationDocument.PlstentEmbassyRegistrationDocumentRejectionReason)
                {
                    busEmbassyRegistrationDocumentRejectionReason lbusEmbassyRegistrationDocumentRejectionReason = new busEmbassyRegistrationDocumentRejectionReason();
                    lbusEmbassyRegistrationDocumentRejectionReason.GetBus(lentEmbassyRegistrationDocumentRejectionReason);
                    this.ilstbusEmbassyRegistrationDocumentRejectionReason.Add(lbusEmbassyRegistrationDocumentRejectionReason);
                }
            }

            if (aentEmbassyRegistrationDocument.PentDDLData != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentEmbassyRegistrationDocument.PentDDLData;
            }
        }

        public entEmbassyRegistrationDocument GetProto()
        {
            entEmbassyRegistrationDocument lentEmbassyRegistrationDocument = new entEmbassyRegistrationDocument();
            Mapper.GetProto(this.idoBase, lentEmbassyRegistrationDocument);
            if (this.ientDocumentFile != null)
            {
                lentEmbassyRegistrationDocument.IentDocumentFile = new Master.Entity.entDocumentFile();
                lentEmbassyRegistrationDocument.IentDocumentFile = this.ientDocumentFile;
            }
            else
            {
                lentEmbassyRegistrationDocument.IentDocumentFile = new Master.Entity.entDocumentFile();
            }
            if (this.ilstbusEmbassyRegistrationDocumentRejectionReason != null && this.ilstbusEmbassyRegistrationDocumentRejectionReason.Count > 0)
            {
                foreach (busEmbassyRegistrationDocumentRejectionReason obj in this.ilstbusEmbassyRegistrationDocumentRejectionReason)
                {
                    lentEmbassyRegistrationDocument.PlstentEmbassyRegistrationDocumentRejectionReason.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentEmbassyRegistrationDocument.PentDDLData = new ITGCommonServiceContract.entDDLClass();
                lentEmbassyRegistrationDocument.PentDDLData = this.ientDDLClass;
            }
            else
            {
                lentEmbassyRegistrationDocument.PentDDLData = new ITGCommonServiceContract.entDDLClass();
            }
            CommonMapper.SetMessages(this, lentEmbassyRegistrationDocument);
            return lentEmbassyRegistrationDocument;
        }

        public entEmbassyRegistrationDocumentList GetProto(List<busEmbassyRegistrationDocument> alstbusEmbassyRegistrationDocument)
        {
            entEmbassyRegistrationDocumentList lentEmbassyRegistrationDocumentList = new entEmbassyRegistrationDocumentList();

            if (alstbusEmbassyRegistrationDocument != null && alstbusEmbassyRegistrationDocument.Count > 0)
            {
                foreach (var item in alstbusEmbassyRegistrationDocument)
                {
                    lentEmbassyRegistrationDocumentList.PlstentEmbassyRegistrationDocument.Add(item.GetProto());
                }
            }
            CommonMapper.SetMessages(this, lentEmbassyRegistrationDocumentList);
            return lentEmbassyRegistrationDocumentList;
        }
    }
}
