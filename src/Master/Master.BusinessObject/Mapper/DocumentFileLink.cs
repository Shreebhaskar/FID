using ApplicationUtility;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    public partial class busDocumentFileLink
    {
        public void GetBus(entDocumentFileLink aentDocumentFileLink)
        {
            Mapper.GetBus(aentDocumentFileLink, this.idoBase);
        }

        public entDocumentFileLink GetProto()
        {
            entDocumentFileLink lentDocumentFileLink = new entDocumentFileLink();
            Mapper.GetProto(this.idoBase, lentDocumentFileLink);
            ApplicationWrapper.Messages.SetMessages(this, lentDocumentFileLink);
            return lentDocumentFileLink;
        }
    }
}
