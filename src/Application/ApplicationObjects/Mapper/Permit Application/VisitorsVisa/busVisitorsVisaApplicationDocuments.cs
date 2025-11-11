using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationDocuments
    {
        public void GetBus(entVisitorsVisaApplicationDocuments aentVisitorsVisaApplicationDocuments)
        {
            Mapper.GetBus(aentVisitorsVisaApplicationDocuments, this.idoBase);

            if (aentVisitorsVisaApplicationDocuments.PlstentVisitorsVisaApplicationDocumentDetail != null && aentVisitorsVisaApplicationDocuments.PlstentVisitorsVisaApplicationDocumentDetail.Count > 0)
            {
                foreach (var LentVisitorsVisaApplicationDocumentDetail in aentVisitorsVisaApplicationDocuments.PlstentVisitorsVisaApplicationDocumentDetail)
                {
                    busVisitorsVisaApplicationDocumentDetail lbusVisitorsVisaApplicationDocumentDetail = new busVisitorsVisaApplicationDocumentDetail();
                    lbusVisitorsVisaApplicationDocumentDetail.GetBus(LentVisitorsVisaApplicationDocumentDetail);
                    this.ilstbusVisitorsVisaApplicationDocumentDetails.Add(lbusVisitorsVisaApplicationDocumentDetail);
                }
            }

            if (aentVisitorsVisaApplicationDocuments.IentDDLClass != null)
            {
                if (this.ientDDLClass == null)
                    this.ientDDLClass = new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentVisitorsVisaApplicationDocuments.IentDDLClass;
            }
        }


        public entVisitorsVisaApplicationDocuments GetProto()
        {
            entVisitorsVisaApplicationDocuments lentVisitorsVisaApplicationDocuments = new entVisitorsVisaApplicationDocuments();
            Mapper.GetProto(this.idoBase, lentVisitorsVisaApplicationDocuments);

            if (this.ilstbusVisitorsVisaApplicationDocumentDetails != null && this.ilstbusVisitorsVisaApplicationDocumentDetails.Count > 0)
            {
                foreach (busVisitorsVisaApplicationDocumentDetail obj in this.ilstbusVisitorsVisaApplicationDocumentDetails)
                {
                    lentVisitorsVisaApplicationDocuments.PlstentVisitorsVisaApplicationDocumentDetail.Add(obj.GetProto());
                }
            }
            if (this.ientDDLClass != null)
            {
                lentVisitorsVisaApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
                lentVisitorsVisaApplicationDocuments.IentDDLClass = this.ientDDLClass;
            }
            else
            {
                lentVisitorsVisaApplicationDocuments.IentDDLClass = new ITGCommonServiceContract.entDDLClass();
            }


            CommonMapper.SetMessages(this, lentVisitorsVisaApplicationDocuments);

            return lentVisitorsVisaApplicationDocuments;
        }
    }
}
