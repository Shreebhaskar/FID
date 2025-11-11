using ApplicationUtility;
using Galaxy.Common;
using Master.Entity;

namespace Master.BusinessObject
{
    public partial class busPhotoFile
    {
        public void GetBus(entPhotoFile aentPhotoFile)
        {
            Mapper.GetBus(aentPhotoFile, this.idoBase);

            if (aentPhotoFile.PentPhotoFileLink != null)
            {
                this.ibusPhotoFileLink = new busPhotoFileLink();
                this.ibusPhotoFileLink.GetBus(aentPhotoFile.PentPhotoFileLink);
            }
        }

        public entPhotoFile GetProto()
        {
            entPhotoFile lentPhotoFile = new entPhotoFile();

            Mapper.GetProto(this.idoBase, lentPhotoFile);
            lentPhotoFile.GetActualFileType = this.idoBase?.get_actual_file_type ?? string.Empty;


            lentPhotoFile.PentPhotoFileLink = new entPhotoFileLink();
            if (this.ibusPhotoFileLink != null)
                lentPhotoFile.PentPhotoFileLink = this.ibusPhotoFileLink.GetProto();

            ApplicationWrapper.Messages.SetMessages(this, lentPhotoFile);
            return lentPhotoFile;

        }
      
    }
}