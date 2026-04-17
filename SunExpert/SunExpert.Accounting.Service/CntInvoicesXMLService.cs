using SunExpert.Accounting.Domain.Customize;
using SunExpert.Accounting.Domain.Entity;
using SunExpert.Accounting.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;

namespace SunExpert.Accounting.Service
{
    public partial class AccountingService
    {
        public DataTableAdapter CntInvoicesXML_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.AccountingRepository.CntInvoicesXML_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<CntInvoicesXMLDetailCE> CntInvoicesXML_Detail(CntInvoicesXMLCE dr)
        {

            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.AccountingRepository.CntInvoicesXML_Detail(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<CntInvoicesXMLCE> CntInvoicesXML_Save(ref CntInvoicesXML obj)
        {
            List<CntInvoicesXMLCE> result = new List<CntInvoicesXMLCE>();
            using (IAccountingUoW uow = GetUoWInstance())
            {
                try
                {
                    List<CntInvoicesXMLDetail> details = obj.Detail;
                    obj.Detail = null;

                    if (obj.VxmID == 0)
                    {
                        uow.AccountingRepository.Add(obj);
                    }
                    else
                    {
                        uow.AccountingRepository.Attach(obj);
                    }

                    if (details != null)
                    {
                        foreach (var detail in details)
                        {
                            detail.VxmID = obj.VxmID;

                            if (detail.DxmID == 0)
                            {
                                uow.AccountingRepository.Add(detail);
                            }
                            else
                            {
                                uow.AccountingRepository.Attach(detail);
                            }
                        }
                    }

                    uow.SaveChangesTransaction();

                    return result;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
