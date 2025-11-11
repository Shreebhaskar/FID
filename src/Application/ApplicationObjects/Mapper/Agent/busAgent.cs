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
    public partial class busAgent
    {
        public void GetBus(entAgent aentAgent)
        {
            Mapper.GetBus(aentAgent, this.idoBase);
            this.idoBase.photo_file_id = aentAgent.PhotoFileId;

            if (aentAgent.PlstentAgentDocuments != null && aentAgent.PlstentAgentDocuments.Count > 0)
            {
                foreach (var lentAgentDocuments in aentAgent.PlstentAgentDocuments)
                {
                    busAgentDocuments lbusAgentDocuments = new busAgentDocuments();
                    lbusAgentDocuments.GetBus(lentAgentDocuments);
                    this.ilstbusAgentDocuments.Add(lbusAgentDocuments);
                }
            }

            if (aentAgent.PlstentAgentContact != null && aentAgent.PlstentAgentContact.Count > 0)
            {
                foreach (var lentAgentContact in aentAgent.PlstentAgentContact)
                {
                    busAgentContact lbusAgentContact = new busAgentContact();
                    lbusAgentContact.GetBus(lentAgentContact);
                    this.ilstbusAgentContact.Add(lbusAgentContact);
                }
            }

            this.ibusAgentLogo = new busAgentLogo();
            if (aentAgent.PentAgentLogo != null)
            {
                this.ibusAgentLogo.GetBus(aentAgent.PentAgentLogo);
            }

            this.ientAddress = new entAddress();
            if (aentAgent.PentAddress != null)
            {
                this.ientAddress = aentAgent.PentAddress;
            }

            this.ientPhotoFile = new entPhotoFile();
            if (aentAgent.PentPhotoFile != null)
            {
                this.ientPhotoFile = aentAgent.PentPhotoFile;
            }
        }

        public entAgent GetProto()
        {
            entAgent lentAgent = new entAgent();
            Mapper.GetProto(this.idoBase, lentAgent);
            lentAgent.PhotoFileId = Convert.ToInt64(this.idoBase.photo_file_id);
            if (this.ilstbusAgentDocuments != null && this.ilstbusAgentDocuments.Count > 0)
            {
                foreach (busAgentDocuments obj in this.ilstbusAgentDocuments)
                {
                    lentAgent.PlstentAgentDocuments.Add(obj.GetProto());
                }
            }

            if (this.ilstbusAgentContact != null && this.ilstbusAgentContact.Count > 0)
            {
                foreach (busAgentContact obj in this.ilstbusAgentContact)
                {
                    lentAgent.PlstentAgentContact.Add(obj.GetProto());
                }
            }

            lentAgent.PentAgentLogo = new entAgentLogo();
            lentAgent.PentAgentLogo = this?.ibusAgentLogo?.GetProto();

            lentAgent.PentAddress = new entAddress();
            lentAgent.PentAddress = this?.ientAddress;

            if (this.ientPhotoFile != null)
            {
                lentAgent.PentPhotoFile = this.ientPhotoFile;
            }
            else
            {
                lentAgent.PentPhotoFile = new entPhotoFile();
            }

            CommonMapper.SetMessages(this, lentAgent);
            return lentAgent;
        }
    }

    public partial class busAgentSearch
    {
        public void GetBus(entAgentSearch aentAgentSearch)
        {
            Mapper.GetBus(aentAgentSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentAgentSearch.Isortorder;
            this.Ascending = aentAgentSearch.Isortorder;
            this.isortcolumn = aentAgentSearch.Isortcolumn;
        }

        private void SetSortByColumn(busAgentSearch abusAgentSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusAgentSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusAgentSearch.isortcolumn))
                {
                    switch (abusAgentSearch.isortcolumn)
                    {
                        case "organizationName":
                            abusAgentSearch.OrderByColumnName = "AGT.ORGANIZATION_NAME";
                            abusAgentSearch.Ascending = abusAgentSearch.isortorder;
                            break;

                        case "agentNo":
                            abusAgentSearch.OrderByColumnName = "AGT.Agent_NO";
                            abusAgentSearch.Ascending = abusAgentSearch.isortorder;
                            break;

                        case "organizationTypeDescription":
                            abusAgentSearch.OrderByColumnName = "AGT.ORGANIZATION_TYPE_VALUE";
                            abusAgentSearch.Ascending = abusAgentSearch.isortorder;
                            break;

                        case "emailId":
                            abusAgentSearch.OrderByColumnName = "AGT.EMAIL_ID";
                            abusAgentSearch.Ascending = abusAgentSearch.isortorder;
                            break;

                        case "contactNumber":
                            abusAgentSearch.OrderByColumnName = "AGT.CONTACT_NUMBER";
                            abusAgentSearch.Ascending = abusAgentSearch.isortorder;
                            break;

                        default:
                            abusAgentSearch.OrderByColumnName = "AGT.AGENT_ID";
                            abusAgentSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entAgentSearch GetProto()
        {
            entAgentSearch lentAgentSearch = new entAgentSearch();
            Mapper.GetProto(this, lentAgentSearch);
            return lentAgentSearch;
        }
    }

    public partial class busAgentSearchSet
    {
        public entAgentSearchResultset GetProto()
        {
            entAgentSearchResultset lentAgentSearchResultset = new entAgentSearchResultset();
            Mapper.GetProto(this, lentAgentSearchResultset);
            return lentAgentSearchResultset;
        }
    }
}
