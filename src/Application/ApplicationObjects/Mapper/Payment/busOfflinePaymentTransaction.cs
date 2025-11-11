using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using PaymentEntityService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busOfflinePaymentTransaction
    {
        public void GetBus(entOfflinePaymentTransaction aentOfflinePaymentTransaction)
        {
            Mapper.GetBus(aentOfflinePaymentTransaction, this.idoBase);

            if (aentOfflinePaymentTransaction.PentDocumentFile != null)
            {
                this.pentDocumentFile = new entDocumentFile();
                Mapper.GetProto(aentOfflinePaymentTransaction.PentDocumentFile, this.pentDocumentFile);
            }
        }

        public entOfflinePaymentTransaction GetProto()
        {
            entOfflinePaymentTransaction lentOfflinePaymentTransaction = new entOfflinePaymentTransaction(); 
            Mapper.GetProto(this.idoBase, lentOfflinePaymentTransaction);

            if (this.pentDocumentFile != null)
            {
                lentOfflinePaymentTransaction.PentDocumentFile = new entDocumentFile();
                Mapper.GetProto(this.pentDocumentFile, lentOfflinePaymentTransaction.PentDocumentFile);
            }

            if(this.ibusReceipt != null)
            {
                lentOfflinePaymentTransaction.PentReceipt = new entReceipt();
                lentOfflinePaymentTransaction.PentReceipt= this?.ibusReceipt?.GetProto();

            }

            CommonMapper.SetMessages(this, lentOfflinePaymentTransaction);

            return lentOfflinePaymentTransaction;

            
        }



    }


}
