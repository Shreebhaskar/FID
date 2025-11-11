using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationDocuments
    {
        public void GetBus(entResidentPermitApplicationDocuments aentResidentPermitApplicationDocuments)
        {
            Mapper.GetBus(aentResidentPermitApplicationDocuments, this.idoBase);
            if (aentResidentPermitApplicationDocuments.PlstentResidentPermitApplicationDocumentsDetail != null && aentResidentPermitApplicationDocuments.PlstentResidentPermitApplicationDocumentsDetail.Count > 0)
            {
                foreach (var lPentResidentPermitApplicationEmployeeDeclaration in aentResidentPermitApplicationDocuments.PlstentResidentPermitApplicationDocumentsDetail)
                {
                    busResidentPermitApplicationDocumentDetail lbusResidentPermitApplicationDocumentsDetail = new busResidentPermitApplicationDocumentDetail();
                    lbusResidentPermitApplicationDocumentsDetail.GetBus(lPentResidentPermitApplicationEmployeeDeclaration);
                    this.ilstbusResidentPermitApplicationDocumentDetail.Add(lbusResidentPermitApplicationDocumentsDetail);
                }
            }

            if (aentResidentPermitApplicationDocuments.IentDDLClass != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentResidentPermitApplicationDocuments.IentDDLClass;
            }
        }

        public entResidentPermitApplicationDocuments GetProto()
        {
            entResidentPermitApplicationDocuments lentResidentPermitApplicationDocuments = new entResidentPermitApplicationDocuments();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationDocuments);
            if (this.ilstbusResidentPermitApplicationDocumentDetail != null && this.ilstbusResidentPermitApplicationDocumentDetail.Count > 0)
            {
                foreach (busResidentPermitApplicationDocumentDetail obj in this.ilstbusResidentPermitApplicationDocumentDetail)
                {
                    lentResidentPermitApplicationDocuments.PlstentResidentPermitApplicationDocumentsDetail.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentResidentPermitApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
                lentResidentPermitApplicationDocuments.IentDDLClass = this.ientDDLClass;
            }
            else
            {
                lentResidentPermitApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
            }


            CommonMapper.SetMessages(this, lentResidentPermitApplicationDocuments);
            return lentResidentPermitApplicationDocuments;
        }
    }
}

