using ApplicationUtility;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    public partial class busPhotoFileLink
    {
        public void GetBus(entPhotoFileLink aentPhotoFileLink)
        {
            Mapper.GetBus(aentPhotoFileLink, this.idoBase);
        }

        public entPhotoFileLink GetProto()
        {
            entPhotoFileLink lentPhotoFileLink = new entPhotoFileLink();
            Mapper.GetProto(this.idoBase, lentPhotoFileLink);
            ApplicationWrapper.Messages.SetMessages(this, lentPhotoFileLink);
            return lentPhotoFileLink;
        }
    }
}
