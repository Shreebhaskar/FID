using Galaxy.BaseObjects;
using Galaxy.Common;
using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Master.Entity;

namespace ApplicationObjects
{
    public partial class busEmbassy
    {
        public void GetBus(entEmbassy aentEmbassy)
        {
            Mapper.GetBus(aentEmbassy, this.idoBase);
            this.idoBase.photo_file_id = aentEmbassy.PhotoFileId;

            if (aentEmbassy.PlstentEmbassyDocuments != null && aentEmbassy.PlstentEmbassyDocuments.Count > 0)
            {
                foreach (var lentEmbassyDocuments in aentEmbassy.PlstentEmbassyDocuments)
                {
                    busEmbassyDocuments lbusEmbassyDocuments = new busEmbassyDocuments();
                    lbusEmbassyDocuments.GetBus(lentEmbassyDocuments);
                    this.ilstbusEmbassyDocuments.Add(lbusEmbassyDocuments);
                }
            }

            if (aentEmbassy.PlstentEmbassyContacts != null && aentEmbassy.PlstentEmbassyContacts.Count > 0)
            {
                foreach (var lentEmbassyContacts in aentEmbassy.PlstentEmbassyContacts)
                {
                    busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
                    lbusEmbassyContacts.GetBus(lentEmbassyContacts);
                    this.ilstbusEmbassyContacts.Add(lbusEmbassyContacts);
                }
            }

            //this.ibusEmbassyLogo = new busEmbassyLogo();
            //if (aentEmbassy.PentEmbassyLogo != null)
            //{
            //    this.ibusEmbassyLogo.GetBus(aentEmbassy.PentEmbassyLogo);
            //}

            this.ientAddress = new entAddress();
            if (aentEmbassy.PentAddress != null)
            {
                this.ientAddress = aentEmbassy.PentAddress;
            }

            this.ientPhotoFile = new entPhotoFile();
            if (aentEmbassy.PentPhotoFile != null)
            {
                this.ientPhotoFile = aentEmbassy.PentPhotoFile;
            } 
        }

        public entEmbassy GetProto()
        {
            entEmbassy lentEmbassy = new entEmbassy();
            Mapper.GetProto(this.idoBase, lentEmbassy);
            lentEmbassy.PhotoFileId = Convert.ToInt64(this.idoBase.photo_file_id);

            if (this.ilstbusEmbassyDocuments != null && this.ilstbusEmbassyDocuments.Count > 0)
            {
                foreach (busEmbassyDocuments obj in this.ilstbusEmbassyDocuments)
                {
                    lentEmbassy.PlstentEmbassyDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmbassyContacts != null && this.ilstbusEmbassyContacts.Count > 0)
            {
                foreach (busEmbassyContacts obj in this.ilstbusEmbassyContacts)
                {
                    lentEmbassy.PlstentEmbassyContacts.Add(obj.GetProto());
                }
            }

            //lentEmbassy.PentEmbassyLogo = new entEmbassyLogo();
            //lentEmbassy.PentEmbassyLogo = this?.ibusEmbassyLogo?.GetProto();

            lentEmbassy.PentAddress = new entAddress();
            lentEmbassy.PentAddress = this?.ientAddress;

            lentEmbassy.PentPhotoFile = new entPhotoFile();
            lentEmbassy.PentPhotoFile = this?.ientPhotoFile;

            CommonMapper.SetMessages(this, lentEmbassy);
            return lentEmbassy;
        }
    }

    public partial class busEmbassySearch
    {
        public void GetBus(entEmbassySearch aentEmbassySearch)
        {
            Mapper.GetBus(aentEmbassySearch, this);

            SetSortByColumn(this);

            this.isortorder = aentEmbassySearch.Isortorder;
            this.Ascending = aentEmbassySearch.Isortorder;
            this.isortcolumn = aentEmbassySearch.Isortcolumn;
        }

        private void SetSortByColumn(busEmbassySearch abusEmbassySearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusEmbassySearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusEmbassySearch.isortcolumn))
                {
                    switch (abusEmbassySearch.isortcolumn)
                    {
                        case "organizationName":
                            abusEmbassySearch.OrderByColumnName = "EMB.ORGANIZATION_NAME";
                            abusEmbassySearch.Ascending = abusEmbassySearch.isortorder;
                            break;

                        case "agentNo":
                            abusEmbassySearch.OrderByColumnName = "EMB.EMBASSY_NO";
                            abusEmbassySearch.Ascending = abusEmbassySearch.isortorder;
                            break;

                        case "organizationTypeDescription":
                            abusEmbassySearch.OrderByColumnName = "EMB.ORGANIZATION_TYPE_VALUE";
                            abusEmbassySearch.Ascending = abusEmbassySearch.isortorder;
                            break;

                        case "emailId":
                            abusEmbassySearch.OrderByColumnName = "EMB.EMAIL_ID";
                            abusEmbassySearch.Ascending = abusEmbassySearch.isortorder;
                            break;

                        case "contactNumber":
                            abusEmbassySearch.OrderByColumnName = "EMB.CONTACT_NUMBER";
                            abusEmbassySearch.Ascending = abusEmbassySearch.isortorder;
                            break;

                        default:
                            abusEmbassySearch.OrderByColumnName = "EMB.EMBASSY_ID";
                            abusEmbassySearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entEmbassySearch GetProto()
        {
            entEmbassySearch lentEmbassySearch = new entEmbassySearch();
            Mapper.GetProto(this, lentEmbassySearch);
            return lentEmbassySearch;
        }
    }

    public partial class busEmbassySearchSet
    {
        public entEmbassySearchResultset GetProto()
        {
            entEmbassySearchResultset lentEmbassySearchResultset = new entEmbassySearchResultset();
            Mapper.GetProto(this, lentEmbassySearchResultset);
            return lentEmbassySearchResultset;
        }
    }
}
