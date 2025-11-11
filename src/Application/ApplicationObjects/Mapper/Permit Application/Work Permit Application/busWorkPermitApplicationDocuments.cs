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
   
    public partial class busWorkPermitApplicationDocuments
    {
        public void GetBus(entWorkPermitApplicationDocuments aentWorkPermitApplicationDocuments)
        {
            Mapper.GetBus(aentWorkPermitApplicationDocuments, this.idoBase);

            if (aentWorkPermitApplicationDocuments.PlstentWorkPermitApplicationDocumentsDetail != null && aentWorkPermitApplicationDocuments.PlstentWorkPermitApplicationDocumentsDetail.Count > 0)
            {
                foreach (var lPentWorkPermitApplicationEmployeeDeclaration in aentWorkPermitApplicationDocuments.PlstentWorkPermitApplicationDocumentsDetail)
                {
                    busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail();
                    lbusWorkPermitApplicationDocumentsDetail.GetBus(lPentWorkPermitApplicationEmployeeDeclaration);
                    this.ilstbusWorkPermitApplicationDocumentsDetail.Add(lbusWorkPermitApplicationDocumentsDetail);
                }
            }


            if (aentWorkPermitApplicationDocuments.PentDDLData != null )
            {
                if(this.ientDDLClass==null)
                    this.ientDDLClass=new ITGCommonServiceContract.entDDLClass();

                this.ientDDLClass = aentWorkPermitApplicationDocuments.PentDDLData;
            }
        }

        public entWorkPermitApplicationDocuments GetProto()
        {
            entWorkPermitApplicationDocuments lentWorkPermitApplicationDocuments = new entWorkPermitApplicationDocuments();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationDocuments);

            if (this.ilstbusWorkPermitApplicationDocumentsDetail != null && this.ilstbusWorkPermitApplicationDocumentsDetail.Count > 0)
            {
                foreach (busWorkPermitApplicationDocumentsDetail obj in this.ilstbusWorkPermitApplicationDocumentsDetail)
                {
                    lentWorkPermitApplicationDocuments.PlstentWorkPermitApplicationDocumentsDetail.Add(obj.GetProto());
                }
            }

            if (this.ientDDLClass != null)
            {
                lentWorkPermitApplicationDocuments.PentDDLData = new ITGCommonServiceContract.entDDLClass();
                lentWorkPermitApplicationDocuments.PentDDLData = this.ientDDLClass;
            }
            else
            {
                lentWorkPermitApplicationDocuments.PentDDLData = new ITGCommonServiceContract.entDDLClass();
            }

            CommonMapper.SetMessages(this, lentWorkPermitApplicationDocuments);
            return lentWorkPermitApplicationDocuments;
        }
    }
}
