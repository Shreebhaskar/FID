using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationDocuments
    {
        public void GetBus(entPiUpliftApplicationDocuments aentPiUpliftApplicationDocuments)
        {
            Mapper.GetBus(aentPiUpliftApplicationDocuments, this.idoBase);


            if (aentPiUpliftApplicationDocuments.PlstentPiUpliftApplicationDocumentDetail != null && aentPiUpliftApplicationDocuments.PlstentPiUpliftApplicationDocumentDetail.Count > 0)
            {
                foreach (var lPentCitizenshipApplicationDocumentDetail in aentPiUpliftApplicationDocuments.PlstentPiUpliftApplicationDocumentDetail)
                {
                    busPiUpliftApplicationDocumentDetail lbusPiUpliftApplicationDocumentDetail = new busPiUpliftApplicationDocumentDetail();
                    lbusPiUpliftApplicationDocumentDetail.GetBus(lPentCitizenshipApplicationDocumentDetail);
                    this.lstbusPiUpliftApplicationDocumentDetail.Add(lbusPiUpliftApplicationDocumentDetail);
                }
            }

            if (aentPiUpliftApplicationDocuments.IentDDLClass != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentPiUpliftApplicationDocuments.IentDDLClass;
            }

        }

        public entPiUpliftApplicationDocuments GetProto()
        {
            entPiUpliftApplicationDocuments lentPiUpliftApplicationDocuments = new entPiUpliftApplicationDocuments();
            Mapper.GetProto(this.idoBase, lentPiUpliftApplicationDocuments);

            if (this.lstbusPiUpliftApplicationDocumentDetail != null && this.lstbusPiUpliftApplicationDocumentDetail.Count > 0)
            {
                foreach (busPiUpliftApplicationDocumentDetail obj in this.lstbusPiUpliftApplicationDocumentDetail)
                {
                    lentPiUpliftApplicationDocuments.PlstentPiUpliftApplicationDocumentDetail.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentPiUpliftApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
                lentPiUpliftApplicationDocuments.IentDDLClass = this.ientDDLClass;
            }
            else
            {
                lentPiUpliftApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
            }


            CommonMapper.SetMessages(this, lentPiUpliftApplicationDocuments);

            return lentPiUpliftApplicationDocuments;
        }
    }
}
