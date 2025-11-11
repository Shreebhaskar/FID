using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Galaxy.Common;
using Master.Entity;

namespace ApplicationObjects
{
   
    public partial class busStudyPermitApplicationDocuments
    {
        public void GetBus(entStudyPermitApplicationDocuments aentStudyPermitApplicationDocuments)
        {
            Mapper.GetBus(aentStudyPermitApplicationDocuments, this.idoBase);

            if (aentStudyPermitApplicationDocuments.PlstentStudyPermitApplicationDocumentDetail != null && aentStudyPermitApplicationDocuments.PlstentStudyPermitApplicationDocumentDetail.Count > 0)
            {
                foreach (var lPentStudyPermitApplicationEmployeeDeclaration in aentStudyPermitApplicationDocuments.PlstentStudyPermitApplicationDocumentDetail)
                {
                    busStudyPermitApplicationDocumentsDetail lbusStudyPermitApplicationDocumentsDetail = new busStudyPermitApplicationDocumentsDetail();
                    lbusStudyPermitApplicationDocumentsDetail.GetBus(lPentStudyPermitApplicationEmployeeDeclaration);
                    this.ilstbusStudyPermitApplicationDocumentsDetail.Add(lbusStudyPermitApplicationDocumentsDetail);
                }
            }

            if(aentStudyPermitApplicationDocuments.IentDDLClass != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentStudyPermitApplicationDocuments.IentDDLClass;
            }
        }

        public entStudyPermitApplicationDocuments GetProto()
        {
            entStudyPermitApplicationDocuments lentStudyPermitApplicationDocuments = new entStudyPermitApplicationDocuments();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationDocuments);

            if (this.ilstbusStudyPermitApplicationDocumentsDetail != null && this.ilstbusStudyPermitApplicationDocumentsDetail.Count > 0)
            {
                foreach (busStudyPermitApplicationDocumentsDetail obj in this.ilstbusStudyPermitApplicationDocumentsDetail)
                {
                    lentStudyPermitApplicationDocuments.PlstentStudyPermitApplicationDocumentDetail.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentStudyPermitApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
                lentStudyPermitApplicationDocuments.IentDDLClass = this.ientDDLClass;
            }
            else
            {
                lentStudyPermitApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
            }

            CommonMapper.SetMessages(this, lentStudyPermitApplicationDocuments);
            return lentStudyPermitApplicationDocuments;
        }
    }
}
