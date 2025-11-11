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
    public partial class busEmployer
    {
        public void GetBus(entEmployer aentEmployer)
        {
            Mapper.GetBus(aentEmployer, this.idoBase);
            this.idoBase.photo_file_id = aentEmployer.PhotoFileId;

            if (aentEmployer.PlstentEmployerDocuments != null && aentEmployer.PlstentEmployerDocuments.Count > 0)
            {
                foreach (var lentEmployerDocuments in aentEmployer.PlstentEmployerDocuments)
                {
                    busEmployerDocuments lbusEmployerDocuments = new busEmployerDocuments();
                    lbusEmployerDocuments.GetBus(lentEmployerDocuments);
                    this.ilstbusEmployerDocuments.Add(lbusEmployerDocuments);
                }
            }

            if (aentEmployer.PlstentEmployerContacts != null && aentEmployer.PlstentEmployerContacts.Count > 0)
            {
                foreach (var lentEmployerContacts in aentEmployer.PlstentEmployerContacts)
                {
                    busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
                    lbusEmployerContacts.GetBus(lentEmployerContacts);
                    this.ilstbusEmployerContacts.Add(lbusEmployerContacts);
                }
            }

            if (aentEmployer.PlstentEmployerAgentLink != null && aentEmployer.PlstentEmployerAgentLink.Count > 0)
            {
                foreach (var lentEmployerAgentLink in aentEmployer.PlstentEmployerAgentLink)
                {
                    busEmployerAgentLink lbusEmployerAgentLink = new busEmployerAgentLink();
                    lbusEmployerAgentLink.GetBus(lentEmployerAgentLink);
                    this.ilstbusEmployerAgentLink.Add(lbusEmployerAgentLink);
                }
            }

            //this.ibusEmployerLogo = new busEmployerLogo();
            //if (aentEmployer.PentEmployerLogo != null)
            //{
            //    this.ibusEmployerLogo.GetBus(aentEmployer.PentEmployerLogo);
            //}

            this.ientAddress = new entAddress();
            if (aentEmployer.PentAddress != null)
            {
                this.ientAddress = aentEmployer.PentAddress;
            }

            this.ientPhotoFile = new entPhotoFile();
            if (aentEmployer.PentPhotoFile != null)
            {
                this.ientPhotoFile = aentEmployer.PentPhotoFile;
            } 
        }

        public entEmployer GetProto()
        {
            entEmployer lentEmployer = new entEmployer();
            Mapper.GetProto(this.idoBase, lentEmployer);
            lentEmployer.PhotoFileId = Convert.ToInt64(this.idoBase.photo_file_id);

            if (this.ilstbusEmployerDocuments != null && this.ilstbusEmployerDocuments.Count > 0)
            {
                foreach (busEmployerDocuments obj in this.ilstbusEmployerDocuments)
                {
                    lentEmployer.PlstentEmployerDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmployerContacts != null && this.ilstbusEmployerContacts.Count > 0)
            {
                foreach (busEmployerContacts obj in this.ilstbusEmployerContacts)
                {
                    lentEmployer.PlstentEmployerContacts.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmployerAgentLink != null && this.ilstbusEmployerAgentLink.Count > 0)
            {
                foreach (busEmployerAgentLink obj in this.ilstbusEmployerAgentLink)
                {
                    lentEmployer.PlstentEmployerAgentLink.Add(obj.GetProto());
                }
            }

            //lentEmployer.PentEmployerLogo = new entEmployerLogo();
            //lentEmployer.PentEmployerLogo = this?.ibusEmployerLogo?.GetProto();

            lentEmployer.PentAddress = new entAddress();
            lentEmployer.PentAddress = this?.ientAddress;

            lentEmployer.PentPhotoFile = new entPhotoFile();
            lentEmployer.PentPhotoFile = this?.ientPhotoFile;

            CommonMapper.SetMessages(this, lentEmployer);
            return lentEmployer;
        }
    }

    public partial class busEmployerSearch
    {
        public void GetBus(entEmployerSearch aentEmployerSearch)
        {
            Mapper.GetBus(aentEmployerSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentEmployerSearch.Isortorder;
            this.Ascending = aentEmployerSearch.Isortorder;
            this.isortcolumn = aentEmployerSearch.Isortcolumn;
        }

        private void SetSortByColumn(busEmployerSearch abusEmployerSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusEmployerSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusEmployerSearch.isortcolumn))
                {
                    switch (abusEmployerSearch.isortcolumn)
                    {
                        case "organizationName":
                            abusEmployerSearch.OrderByColumnName = "EMP.ORGANIZATION_NAME";
                            abusEmployerSearch.Ascending = abusEmployerSearch.isortorder;
                            break;

                        case "agentNo":
                            abusEmployerSearch.OrderByColumnName = "EMP.Agent_NO";
                            abusEmployerSearch.Ascending = abusEmployerSearch.isortorder;
                            break;

                        case "organizationTypeDescription":
                            abusEmployerSearch.OrderByColumnName = "EMP.ORGANIZATION_TYPE_VALUE";
                            abusEmployerSearch.Ascending = abusEmployerSearch.isortorder;
                            break;

                        case "emailId":
                            abusEmployerSearch.OrderByColumnName = "EMP.EMAIL_ID";
                            abusEmployerSearch.Ascending = abusEmployerSearch.isortorder;
                            break;

                        case "contactNumber":
                            abusEmployerSearch.OrderByColumnName = "EMP.CONTACT_NUMBER";
                            abusEmployerSearch.Ascending = abusEmployerSearch.isortorder;
                            break;

                        default:
                            abusEmployerSearch.OrderByColumnName = "EMP.EMPLOYER_ID";
                            abusEmployerSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entEmployerSearch GetProto()
        {
            entEmployerSearch lentEmployerSearch = new entEmployerSearch();
            Mapper.GetProto(this, lentEmployerSearch);
            return lentEmployerSearch;
        }
    }

    public partial class busEmployerSearchSet
    {
        public entEmployerSearchResultset GetProto()
        {
            entEmployerSearchResultset lentEmployerSearchResultset = new entEmployerSearchResultset();
            Mapper.GetProto(this, lentEmployerSearchResultset);
            return lentEmployerSearchResultset;
        }
    }
}
