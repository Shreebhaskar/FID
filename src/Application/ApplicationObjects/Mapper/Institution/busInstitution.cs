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
    public partial class busInstitution
    {
        public void GetBus(entInstitution aentInstitution)
        {
            Mapper.GetBus(aentInstitution, this.idoBase);
            this.idoBase.photo_file_id = aentInstitution.PhotoFileId;

            if (aentInstitution.PlstentInstitutionDocuments != null && aentInstitution.PlstentInstitutionDocuments.Count > 0)
            {
                foreach (var lentInstitutionDocuments in aentInstitution.PlstentInstitutionDocuments)
                {
                    busInstitutionDocuments lbusInstitutionDocuments = new busInstitutionDocuments();
                    lbusInstitutionDocuments.GetBus(lentInstitutionDocuments);
                    this.ilstbusInstitutionDocuments.Add(lbusInstitutionDocuments);
                }
            }

            if (aentInstitution.PlstentInstitutionContacts != null && aentInstitution.PlstentInstitutionContacts.Count > 0)
            {
                foreach (var lentInstitutionContacts in aentInstitution.PlstentInstitutionContacts)
                {
                    busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
                    lbusInstitutionContacts.GetBus(lentInstitutionContacts);
                    this.ilstbusInstitutionContacts.Add(lbusInstitutionContacts);
                }
            }

            //this.ibusInstitutionLogo = new busInstitutionLogo();
            //if (aentInstitution.PentInstitutionLogo != null)
            //{
            //    this.ibusInstitutionLogo.GetBus(aentInstitution.PentInstitutionLogo);
            //}

            this.ientAddress = new entAddress();
            if (aentInstitution.PentAddress != null)
            {
                this.ientAddress = aentInstitution.PentAddress;
            }

            this.ientPhotoFile = new entPhotoFile();
            if (aentInstitution.PentPhotoFile != null)
            {
                this.ientPhotoFile = aentInstitution.PentPhotoFile;
            } 
        }

        public entInstitution GetProto()
        {
            entInstitution lentInstitution = new entInstitution();
            Mapper.GetProto(this.idoBase, lentInstitution);
            lentInstitution.PhotoFileId = Convert.ToInt64(this.idoBase.photo_file_id);

            if (this.ilstbusInstitutionDocuments != null && this.ilstbusInstitutionDocuments.Count > 0)
            {
                foreach (busInstitutionDocuments obj in this.ilstbusInstitutionDocuments)
                {
                    lentInstitution.PlstentInstitutionDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInstitutionContacts != null && this.ilstbusInstitutionContacts.Count > 0)
            {
                foreach (busInstitutionContacts obj in this.ilstbusInstitutionContacts)
                {
                    lentInstitution.PlstentInstitutionContacts.Add(obj.GetProto());
                }
            }

            //lentInstitution.PentInstitutionLogo = new entInstitutionLogo();
            //lentInstitution.PentInstitutionLogo = this?.ibusInstitutionLogo?.GetProto();

            lentInstitution.PentAddress = new entAddress();
            lentInstitution.PentAddress = this?.ientAddress;

            lentInstitution.PentPhotoFile = new entPhotoFile();
            lentInstitution.PentPhotoFile = this?.ientPhotoFile;

            CommonMapper.SetMessages(this, lentInstitution);
            return lentInstitution;
        }
    }

    public partial class busInstitutionSearch
    {
        public void GetBus(entInstitutionSearch aentInstitutionSearch)
        {
            Mapper.GetBus(aentInstitutionSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentInstitutionSearch.Isortorder;
            this.Ascending = aentInstitutionSearch.Isortorder;
            this.isortcolumn = aentInstitutionSearch.Isortcolumn;
        }

        private void SetSortByColumn(busInstitutionSearch abusInstitutionSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusInstitutionSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusInstitutionSearch.isortcolumn))
                {
                    switch (abusInstitutionSearch.isortcolumn)
                    {
                        case "organizationName":
                            abusInstitutionSearch.OrderByColumnName = "INS.ORGANIZATION_NAME";
                            abusInstitutionSearch.Ascending = abusInstitutionSearch.isortorder;
                            break;

                        case "agentNo":
                            abusInstitutionSearch.OrderByColumnName = "INS.INSTITUTION_NO";
                            abusInstitutionSearch.Ascending = abusInstitutionSearch.isortorder;
                            break;

                        case "organizationTypeDescription":
                            abusInstitutionSearch.OrderByColumnName = "INS.ORGANIZATION_TYPE_VALUE";
                            abusInstitutionSearch.Ascending = abusInstitutionSearch.isortorder;
                            break;

                        case "emailId":
                            abusInstitutionSearch.OrderByColumnName = "INS.EMAIL_ID";
                            abusInstitutionSearch.Ascending = abusInstitutionSearch.isortorder;
                            break;

                        case "contactNumber":
                            abusInstitutionSearch.OrderByColumnName = "INS.CONTACT_NUMBER";
                            abusInstitutionSearch.Ascending = abusInstitutionSearch.isortorder;
                            break;

                        default:
                            abusInstitutionSearch.OrderByColumnName = "INS.INSTITUTION_ID";
                            abusInstitutionSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entInstitutionSearch GetProto()
        {
            entInstitutionSearch lentInstitutionSearch = new entInstitutionSearch();
            Mapper.GetProto(this, lentInstitutionSearch);
            return lentInstitutionSearch;
        }
    }

    public partial class busInstitutionSearchSet
    {
        public entInstitutionSearchResultset GetProto()
        {
            entInstitutionSearchResultset lentInstitutionSearchResultset = new entInstitutionSearchResultset();
            Mapper.GetProto(this, lentInstitutionSearchResultset);
            return lentInstitutionSearchResultset;
        }
    }
}
