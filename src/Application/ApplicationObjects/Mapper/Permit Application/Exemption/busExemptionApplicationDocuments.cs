using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busExemptionApplicationDocuments
    {
        public void GetBus(entExemptionApplicationDocuments aentExemptionApplicationDocuments)
        {
            Mapper.GetBus(aentExemptionApplicationDocuments, this.idoBase);
            if (aentExemptionApplicationDocuments.PlstentExemptionApplicationDocumentDetail != null && aentExemptionApplicationDocuments.PlstentExemptionApplicationDocumentDetail.Count > 0)
            {
                foreach (var lPentExemptionApplicationEmployeeDeclaration in aentExemptionApplicationDocuments.PlstentExemptionApplicationDocumentDetail)
                {
                    busExemptionApplicationDocumentDetail lbusExemptionApplicationDocumentsDetail = new busExemptionApplicationDocumentDetail();
                    lbusExemptionApplicationDocumentsDetail.GetBus(lPentExemptionApplicationEmployeeDeclaration);
                    this.ilstbusExemptionApplicationDocumentDetail.Add(lbusExemptionApplicationDocumentsDetail);
                }
            }


            if (aentExemptionApplicationDocuments.PentDDLData != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentExemptionApplicationDocuments.PentDDLData;
            }
        }
        public entExemptionApplicationDocuments GetProto()
        {
            entExemptionApplicationDocuments lentExemptionApplicationDocuments = new entExemptionApplicationDocuments();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationDocuments);

            if (this.ilstbusExemptionApplicationDocumentDetail != null && this.ilstbusExemptionApplicationDocumentDetail.Count > 0)
            {
                foreach (busExemptionApplicationDocumentDetail obj in this.ilstbusExemptionApplicationDocumentDetail)
                {
                    lentExemptionApplicationDocuments.PlstentExemptionApplicationDocumentDetail.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentExemptionApplicationDocuments.PentDDLData = new ITGCommonServiceContract.entDDLClass();
                lentExemptionApplicationDocuments.PentDDLData = this.ientDDLClass;
            }
            else
            {
                lentExemptionApplicationDocuments.PentDDLData = new ITGCommonServiceContract.entDDLClass();
            }

            CommonMapper.SetMessages(this, lentExemptionApplicationDocuments);
            return lentExemptionApplicationDocuments;
        }
    }
}
