using Galaxy.BaseObjects;
using Galaxy.Common;
using PayGalax.BusinessObjects;
using PaymentInterface.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.Entity
{
    public partial class entImmigrationPaymentTransaction
    {
        public void GetBus(busImmigrationPaymentTransaction abusImmigrationPaymentTransaction)
        {
            Mapper.GetBus(this, abusImmigrationPaymentTransaction);
            if (this.IentProviderMaster != null)
            {
                this.IentProviderMaster.GetBus(abusImmigrationPaymentTransaction.ibusProviderMaster);
            }
            if (this.IlstentWalletProviderMaster != null && this.IlstentWalletProviderMaster.Count > 0)
            {
                foreach (var obj in this.IlstentWalletProviderMaster)
                {
                    busProviderMaster lbusProviderMaster = new busProviderMaster();
                    obj.GetBus(lbusProviderMaster);
                    abusImmigrationPaymentTransaction.ilstbusWalletProviderMaster.Add(lbusProviderMaster);
                }
            }
            if (this.IlstentBankProviderMaster != null && this.IlstentBankProviderMaster.Count > 0)
            {
                foreach (var obj in this.IlstentBankProviderMaster)
                {
                    busProviderMaster lbusProviderMaster = new busProviderMaster();
                    obj.GetBus(lbusProviderMaster);
                    abusImmigrationPaymentTransaction.ilstbusBankProviderMaster.Add(lbusProviderMaster);
                }
            }
        }

        public entImmigrationPaymentTransaction GetProto(busImmigrationPaymentTransaction abusImmigrationPaymentTransaction)
        {
            Mapper.GetProto(abusImmigrationPaymentTransaction.idoBase, this);
            if (abusImmigrationPaymentTransaction.ibusProviderMaster != null)
            {
                this.IentProviderMaster = new entProviderMaster();
                this.IentProviderMaster.GetProto(abusImmigrationPaymentTransaction.ibusProviderMaster);
            }

            if (abusImmigrationPaymentTransaction.ilstbusWalletProviderMaster != null && abusImmigrationPaymentTransaction.ilstbusWalletProviderMaster.Count > 0)
            {
                foreach (var obj in abusImmigrationPaymentTransaction.ilstbusWalletProviderMaster)
                {
                    obj.ibusImmigrationProviderAccount = new busImmigrationProviderAccount();
                    this.IlstentWalletProviderMaster.Add(new entProviderMaster().GetProto(obj));
                }
            }
            if (abusImmigrationPaymentTransaction.ilstbusBankProviderMaster != null && abusImmigrationPaymentTransaction.ilstbusBankProviderMaster.Count > 0)
            {
                foreach (var obj in abusImmigrationPaymentTransaction.ilstbusBankProviderMaster)
                {
                    obj.ibusImmigrationProviderAccount = new busImmigrationProviderAccount();
                    this.IlstentBankProviderMaster.Add(new entProviderMaster().GetProto(obj));
                }
            }

            ITGAdminServiceContract.CommonMapper.SetMessages(abusImmigrationPaymentTransaction, this);
            return this;
        }
    }

    public partial class entImmigrationPaymentTransactionForPayment
    {
        public void GetBus(busImmigrationPaymentTransaction abusImmigrationPaymentTransaction)
        {
            Mapper.GetBus(this, abusImmigrationPaymentTransaction.idoBase);
            if (this.IentProviderMaster != null)
            {
                this.IentProviderMaster.GetBus(abusImmigrationPaymentTransaction.ibusProviderMaster);
            }
            if (this.IentBSPRequestMessage != null)
            {
                this.IentBSPRequestMessage.GetBus(abusImmigrationPaymentTransaction.ibusBSPRequestMessage);
            }
            if (this.IentBSPResponceMessage != null)
            {
                this.IentBSPResponceMessage.GetBus(abusImmigrationPaymentTransaction.ibusBSPResponceMessage);
            }
            if (this.IlstentWalletProviderMaster != null && this.IlstentWalletProviderMaster.Count > 0)
            {
                foreach (var obj in this.IlstentWalletProviderMaster)
                {
                    busProviderMaster lbusProviderMaster = new busProviderMaster();
                    obj.GetBus(lbusProviderMaster);
                    abusImmigrationPaymentTransaction.ilstbusWalletProviderMaster.Add(lbusProviderMaster);
                }
            }
            if (this.IlstentBankProviderMaster != null && this.IlstentBankProviderMaster.Count > 0)
            {
                foreach (var obj in this.IlstentBankProviderMaster)
                {
                    busProviderMaster lbusProviderMaster = new busProviderMaster();
                    obj.GetBus(lbusProviderMaster);
                    abusImmigrationPaymentTransaction.ilstbusBankProviderMaster.Add(lbusProviderMaster);
                }
            }
            if (this.IlstentCardProviderMaster != null && this.IlstentCardProviderMaster.Count > 0)
            {
                foreach (var obj in this.IlstentCardProviderMaster)
                {
                    busProviderMaster lbusProviderMaster = new busProviderMaster();
                    obj.GetBus(lbusProviderMaster);
                    abusImmigrationPaymentTransaction.ilstbusCardProviderMaster.Add(lbusProviderMaster);
                }
            }
        }

        public entImmigrationPaymentTransactionForPayment GetProto(busImmigrationPaymentTransaction abusImmigrationPaymentTransaction)
        {
            Mapper.GetProto(abusImmigrationPaymentTransaction.idoBase, this);
            if (abusImmigrationPaymentTransaction.ibusProviderMaster != null)
            {
                abusImmigrationPaymentTransaction.ibusProviderMaster.ibusImmigrationProviderAccount = new busImmigrationProviderAccount();
                this.IentProviderMaster = new entProviderMaster();
                this.IentProviderMaster.GetProto(abusImmigrationPaymentTransaction.ibusProviderMaster);
            }
            if (abusImmigrationPaymentTransaction.ibusBSPRequestMessage != null)
            {
                this.IentBSPRequestMessage = new entBSPRequestMessage();
                this.IentBSPRequestMessage.GetProto(abusImmigrationPaymentTransaction.ibusBSPRequestMessage);
            }
            if (abusImmigrationPaymentTransaction.ibusBSPResponceMessage != null)
            {
                this.IentBSPResponceMessage = new entBSPResponceMessage();
                this.IentBSPResponceMessage.GetProto(abusImmigrationPaymentTransaction.ibusBSPResponceMessage);
            }
            if (abusImmigrationPaymentTransaction.ilstbusWalletProviderMaster != null && abusImmigrationPaymentTransaction.ilstbusWalletProviderMaster.Count > 0)
            {
                foreach (var obj in abusImmigrationPaymentTransaction.ilstbusWalletProviderMaster)
                {
                    obj.ibusImmigrationProviderAccount = new busImmigrationProviderAccount();
                    this.IlstentWalletProviderMaster.Add(new entProviderMaster().GetProto(obj));
                }
            }
            if (abusImmigrationPaymentTransaction.ilstbusBankProviderMaster != null && abusImmigrationPaymentTransaction.ilstbusBankProviderMaster.Count > 0)
            {
                foreach (var obj in abusImmigrationPaymentTransaction.ilstbusBankProviderMaster)
                {
                    obj.ibusImmigrationProviderAccount = new busImmigrationProviderAccount();
                    this.IlstentBankProviderMaster.Add(new entProviderMaster().GetProto(obj));
                }
            }
            if (abusImmigrationPaymentTransaction.ilstbusCardProviderMaster != null && abusImmigrationPaymentTransaction.ilstbusCardProviderMaster.Count > 0)
            {
                foreach (var obj in abusImmigrationPaymentTransaction.ilstbusCardProviderMaster)
                {
                    obj.ibusImmigrationProviderAccount = new busImmigrationProviderAccount();
                    this.IlstentCardProviderMaster.Add(new entProviderMaster().GetProto(obj));
                }
            }
            ITGAdminServiceContract.CommonMapper.SetMessages(abusImmigrationPaymentTransaction, this);
            return this;
        }
    }

    public partial class entPaymentTransactionRequest
    {
        public void GetBus(busPaymentTransactionRequest abusPaymentTransactionRequest)
        {
            Mapper.GetBus(this, abusPaymentTransactionRequest);
        }

        public entPaymentTransactionRequest GetProto(busPaymentTransactionRequest abusPaymentTransactionRequest)
        {
            Mapper.GetProto(abusPaymentTransactionRequest, this);
            ITGAdminServiceContract.CommonMapper.SetMessages(abusPaymentTransactionRequest, this);
            return this;
        }
    }


    public partial class entBSPRequestMessage
    {
        public void GetBus(busBSPRequestMessage request)
        {
            Mapper.GetBus(request, this);
        }

        public entBSPRequestMessage GetProto(busBSPRequestMessage request)
        {
            Mapper.GetProto(request, this);
            return this;
        }
    }

    public partial class entBSPResponceMessage
    {
        public void GetBus(busBSPResponceMessage request)
        {
            Mapper.GetBus(request, this);
        }

        public entBSPResponceMessage GetProto(busBSPResponceMessage request)
        {
            Mapper.GetProto(request, this);
            return this;
        }
    }
    public partial class entImmigrationPaymentTransactionForPaymentList
    {
        public entImmigrationPaymentTransactionForPaymentList GetProto(List<busImmigrationPaymentTransaction> request)
        {
            if (request != null && request.Count > 0)
            {
                foreach (var obj in request)
                {
                    this.IlstentImmigrationPaymentTransactionForPayment.Add(new entImmigrationPaymentTransactionForPayment().GetProto(obj));
                }
            }

            return this;
        }
    }

    public partial class entImmigrationPaymentTransactionSearch
    {
        public void GetBus(busImmigrationPaymentTransactionSearch request)
        {
            Mapper.GetBus(this, request);
        }
        public entImmigrationPaymentTransactionSearch GetProto(busImmigrationPaymentTransactionSearch transactionSearch)
        {
            Mapper.GetProto(transactionSearch, this);
            return this;
        }
    }
    public partial class entImmigrationPaymentTransactionSearchResultSet
    {
        public void GetBus(busImmigrationPaymentTransactionSearchResultSet request)
        {
            Mapper.GetBus(this, request);
        }
        public entImmigrationPaymentTransactionSearchResultSet GetProto(busImmigrationPaymentTransactionSearchResultSet transactionSearchResultSet)
        {
            Mapper.GetProto(transactionSearchResultSet, this);
            if(transactionSearchResultSet.ibusBSPRequestMessage != null)
            {
                this.IentBSPRequestMessage = new entBSPRequestMessage();
                this.IentBSPRequestMessage.GetProto(transactionSearchResultSet.ibusBSPRequestMessage);
            }
            return this;
        }
    }
    public partial class entImmigrationPaymentTransactionSearchResult
    {
        public entImmigrationPaymentTransactionSearchResult GetProto(busSearchResultSet<busImmigrationPaymentTransactionSearchResultSet> SearchResult)
        {
            if(SearchResult != null )
            {
                foreach(var obj in SearchResult.SearchResult)
                {
                    entImmigrationPaymentTransactionSearchResultSet transactionSearchResultSet = new entImmigrationPaymentTransactionSearchResultSet();
                    transactionSearchResultSet.GetProto(obj);
                    this.SearchResult.Add(transactionSearchResultSet);
                }
            }
            Mapper.GetProto(SearchResult, this);
            return this;
        }
    }
}
