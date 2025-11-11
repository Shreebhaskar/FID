using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationDocuments
    {
        public void GetBus(entImmigrationSearchApplicationDocuments aentImmigrationSearchApplicationDocuments)
        {
            Mapper.GetBus(aentImmigrationSearchApplicationDocuments, this.idoBase);

            if (aentImmigrationSearchApplicationDocuments.PlstentImmigrationSearchApplicationDocumentDetail != null && aentImmigrationSearchApplicationDocuments.PlstentImmigrationSearchApplicationDocumentDetail.Count > 0)
            {
                foreach (var lPentCitizenshipApplicationDocumentDetail in aentImmigrationSearchApplicationDocuments.PlstentImmigrationSearchApplicationDocumentDetail)
                {
                    busImmigrationSearchApplicationDocumentDetail lbusImmigrationSearchApplicationDocumentDetail = new busImmigrationSearchApplicationDocumentDetail();
                    lbusImmigrationSearchApplicationDocumentDetail.GetBus(lPentCitizenshipApplicationDocumentDetail);
                    this.ilstbusImmigrationSearchApplicationDocumentDetail.Add(lbusImmigrationSearchApplicationDocumentDetail);
                }
            }

            if (aentImmigrationSearchApplicationDocuments.IentDDLClass != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentImmigrationSearchApplicationDocuments.IentDDLClass;
            }

        }

        public entImmigrationSearchApplicationDocuments GetProto()
        {
            entImmigrationSearchApplicationDocuments lentImmigrationSearchApplicationDocuments = new entImmigrationSearchApplicationDocuments();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicationDocuments);

            if (this.ilstbusImmigrationSearchApplicationDocumentDetail != null && this.ilstbusImmigrationSearchApplicationDocumentDetail.Count > 0)
            {
                foreach (busImmigrationSearchApplicationDocumentDetail obj in this.ilstbusImmigrationSearchApplicationDocumentDetail)
                {
                    lentImmigrationSearchApplicationDocuments.PlstentImmigrationSearchApplicationDocumentDetail.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentImmigrationSearchApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
                lentImmigrationSearchApplicationDocuments.IentDDLClass = this.ientDDLClass;
            }
            else
            {
                lentImmigrationSearchApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
            }


            CommonMapper.SetMessages(this, lentImmigrationSearchApplicationDocuments);

            return lentImmigrationSearchApplicationDocuments;
        }
    }
}
