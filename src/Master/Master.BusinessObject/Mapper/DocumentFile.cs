using ApplicationUtility;
using Galaxy.Common;
using Google.Protobuf;
using ITGCommonServiceContract;
using Master.Entity;
using System;

namespace Master.BusinessObject
{
    public partial class busDocumentFile
    {
        public void GetBus(entDocumentFile aentDocumentFile)
        {
            Mapper.GetBus(aentDocumentFile, this.idoBase);

            //if (aentDocumentFile.PentDocumentFileLink != null)
            //{
            //    this.ibusDocumentFileLink = new busDocumentFileLink();
            //    this.ibusDocumentFileLink.GetBus(aentDocumentFile.PentDocumentFileLink);
            //}
        }
        public entDocumentFile GetProto()
        {
            entDocumentFile lentDocumentFile = new entDocumentFile();

            Mapper.GetProto(this.idoBase, lentDocumentFile);
            //lentDocumentFile.GetActualFileType = this.idoBase?.get_actual_file_type ?? string.Empty;


           

            //lentDocumentFile.PentDocumentFileLink = new entDocumentFileLink();
            //if (this.ibusDocumentFileLink != null)
            //    lentDocumentFile.PentDocumentFileLink = this.ibusDocumentFileLink.GetProto();

            ApplicationWrapper.Messages.SetMessages(this, lentDocumentFile);
            return lentDocumentFile;
        }


        public entDocumentFileList GetentDocumentFileList(List<busDocumentFile> alstDocuments)
        {
            entDocumentFileList lentDocumentFileList = new entDocumentFileList();
            if (alstDocuments?.Count > 0)
            {
                foreach (busDocumentFile lbusDocumentFile in alstDocuments)
                    lentDocumentFileList.PlstentDocumentFile.Add(lbusDocumentFile.GetProto());
            }
            return lentDocumentFileList;
        }
    }
    public partial class busDocumentFile
    {
        public void GetBus(entInternalDocumentFile aentDocumentFile)
        {
            Mapper.GetBus(aentDocumentFile, this.idoBase);
        }
        public entInternalDocumentFile GetInternalProto()
        {
            entInternalDocumentFile lentDocumentFile = new entInternalDocumentFile();

            Mapper.GetProto(this.idoBase, lentDocumentFile);

            ApplicationWrapper.Messages.SetMessages(this, lentDocumentFile);
            return lentDocumentFile;
        }
    }
}