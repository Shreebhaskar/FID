using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationDocuments
    {
        public void GetBus(entCitizenshipApplicationDocuments aentCitizenshipApplicationDocuments)
        {
            Mapper.GetBus(aentCitizenshipApplicationDocuments, this.idoBase);

            if (aentCitizenshipApplicationDocuments.PlstentCitizenshipApplicationDocumentDetail != null && aentCitizenshipApplicationDocuments.PlstentCitizenshipApplicationDocumentDetail.Count > 0)
            {
                foreach (var lPentCitizenshipApplicationDocumentDetail in aentCitizenshipApplicationDocuments.PlstentCitizenshipApplicationDocumentDetail)
                {
                    busCitizenshipApplicationDocumentDetail lbusCitizenshipApplicationDocumentDetail = new busCitizenshipApplicationDocumentDetail();
                    lbusCitizenshipApplicationDocumentDetail.GetBus(lPentCitizenshipApplicationDocumentDetail);
                    this.ilstbusCitizenshipApplicationDocumentDetail.Add(lbusCitizenshipApplicationDocumentDetail);
                }
            }

            if (aentCitizenshipApplicationDocuments.IentDDLClass != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentCitizenshipApplicationDocuments.IentDDLClass;
            }
        }

        public entCitizenshipApplicationDocuments GetProto()
        {
            entCitizenshipApplicationDocuments lentCitizenshipApplicationDocuments = new entCitizenshipApplicationDocuments();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationDocuments);

            if (this.ilstbusCitizenshipApplicationDocumentDetail != null && this.ilstbusCitizenshipApplicationDocumentDetail.Count > 0)
            {
                foreach (busCitizenshipApplicationDocumentDetail obj in this.ilstbusCitizenshipApplicationDocumentDetail)
                {
                    lentCitizenshipApplicationDocuments.PlstentCitizenshipApplicationDocumentDetail.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentCitizenshipApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
                lentCitizenshipApplicationDocuments.IentDDLClass = this.ientDDLClass;
            }
            else
            {
                lentCitizenshipApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
            }


            CommonMapper.SetMessages(this, lentCitizenshipApplicationDocuments);

            return lentCitizenshipApplicationDocuments;
        }
    }
}
