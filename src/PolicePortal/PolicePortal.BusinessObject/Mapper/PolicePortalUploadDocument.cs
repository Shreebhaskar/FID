using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjects;
using Galaxy.Common;
using PolicePortal.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace PolicePortal.BusinessObject
{
    public partial class busPolicePortalUploadDocument
    {
        public void GetBus(entPolicePortalUploadDocument aentPolicePortalUploadDocument)
        {
            Mapper.GetBus(aentPolicePortalUploadDocument, this.idoBase);

            if (aentPolicePortalUploadDocument.PlstentPolicePortalUploadHistory != null && aentPolicePortalUploadDocument.PlstentPolicePortalUploadHistory.Count > 0)
            {
                foreach (var lentPolicePortalUploadHistory in aentPolicePortalUploadDocument.PlstentPolicePortalUploadHistory)
                {
                    busPolicePortalUploadHistory lbusPolicePortalUploadHistory = new busPolicePortalUploadHistory();
                    lbusPolicePortalUploadHistory.GetBus(lentPolicePortalUploadHistory);
                    this.ilstbusPolicePortalUploadHistory.Add(lbusPolicePortalUploadHistory);
                }
            }

            if (aentPolicePortalUploadDocument.IentDocumentFile != null)
            {
                this.ientDocumentFile = new Master.Entity.entDocumentFile();
                this.ientDocumentFile = aentPolicePortalUploadDocument.IentDocumentFile;
            }
        }

        public entPolicePortalUploadDocument GetProto()
        {
            entPolicePortalUploadDocument lentPolicePortalUploadDocument = new entPolicePortalUploadDocument();
            Mapper.GetProto(this.idoBase, lentPolicePortalUploadDocument);

            if (this.ilstbusPolicePortalUploadHistory != null && this.ilstbusPolicePortalUploadHistory.Count > 0)
            {
                foreach (busPolicePortalUploadHistory obj in this.ilstbusPolicePortalUploadHistory)
                {
                    lentPolicePortalUploadDocument.PlstentPolicePortalUploadHistory.Add(obj.GetProto());
                }
            }

            if (this.ientDocumentFile != null)
            {
                lentPolicePortalUploadDocument.IentDocumentFile = new Master.Entity.entDocumentFile();
                lentPolicePortalUploadDocument.IentDocumentFile = this.ientDocumentFile;
            }
            else
            {
                lentPolicePortalUploadDocument.IentDocumentFile = new Master.Entity.entDocumentFile();
            }

            ApplicationWrapper.Messages.SetMessages(this, lentPolicePortalUploadDocument);
            return lentPolicePortalUploadDocument;
        }
    }

    public partial class busPolicePortalSearch
    {
        public void GetBus(entPolicePortalSearch aentPolicePortalSearch)
        {
            Mapper.GetBus(aentPolicePortalSearch, this);

            this.isortorder = aentPolicePortalSearch.Isortorder;
            this.Ascending = aentPolicePortalSearch.Isortorder;
            this.isortcolumn = aentPolicePortalSearch.Isortcolumn;

            SetSortByColumn(this);
        }


        public entPolicePortalSearch GetProto()
        {
            entPolicePortalSearch lentPolicePortalSearch = new entPolicePortalSearch();
            Mapper.GetProto(this, lentPolicePortalSearch);
            return lentPolicePortalSearch;
        }

        private void SetSortByColumn(busPolicePortalSearch abusPolicePortalSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusPolicePortalSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusPolicePortalSearch.isortcolumn))
                {
                    switch (abusPolicePortalSearch.isortcolumn)
                    {
                        case PolicePortalConstants.Policeportalsearch.APPLICANT_NAME:
                            abusPolicePortalSearch.OrderByColumnName = "PPUD.APPLICANT_NAME";
                            abusPolicePortalSearch.Ascending = abusPolicePortalSearch.isortorder;
                            break;

                        case PolicePortalConstants.Policeportalsearch.APPLICANT_PASSPORT_NO:
                            abusPolicePortalSearch.OrderByColumnName = "PPUD.APPLICANT_PASSPORT_NO";
                            abusPolicePortalSearch.Ascending = abusPolicePortalSearch.isortorder;
                            break;

                        case PolicePortalConstants.Policeportalsearch.APPLICANT_DATE_OF_BIRTH:
                            abusPolicePortalSearch.OrderByColumnName = "PPUD.APPLICANT_DATE_OF_BIRTH";
                            abusPolicePortalSearch.Ascending = abusPolicePortalSearch.isortorder;
                            break;

                        case PolicePortalConstants.Policeportalsearch.NATIONALITY_VALUE:
                            abusPolicePortalSearch.OrderByColumnName = "PPUD.NATIONALITY_VALUE";
                            abusPolicePortalSearch.Ascending = abusPolicePortalSearch.isortorder;
                            break;

                        case PolicePortalConstants.Policeportalsearch.UPLOADED_DOCUMENT_STATUS_VALUE:
                            abusPolicePortalSearch.OrderByColumnName = "PPUD.UPLOADED_DOCUMENT_STATUS_VALUE";
                            abusPolicePortalSearch.Ascending = abusPolicePortalSearch.isortorder;
                            break;

                        default:
                            abusPolicePortalSearch.OrderByColumnName = "PPUD.POLICE_PORTAL_UPLOAD_DOCUMENT_ID";
                            abusPolicePortalSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

    

    public partial class busPolicePortalSearchSet
    {
        public entPolicePortalSearchResultSet GetProto()
        {
            entPolicePortalSearchResultSet lentPolicePortalSearchResultSet = new entPolicePortalSearchResultSet();
            Mapper.GetProto(this, lentPolicePortalSearchResultSet);
            return lentPolicePortalSearchResultSet;
        }
    }
}