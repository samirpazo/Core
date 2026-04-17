using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.Domain.Filter;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {

        public SleStatementRegister SleStatementRegister_S(SleStatementRegister obj)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    var itemsDetail = obj.itemsDetail;
                    obj.itemsDetail = null;
                    // 🔹 1. Guardar padre
                    if (obj.StrID != 0)
                    {
                        uow.SaleRepository.Attach<SleStatementRegister>(obj);
                    }
                    else
                    {
                        uow.SaleRepository.Add<SleStatementRegister>(obj);
                    }

                    uow.SaveChangesTransaction();

                    // 🔹 2. Recorrer hijos
                    if (itemsDetail != null && itemsDetail.Count > 0)
                    {
                        foreach (var item in itemsDetail)
                        {
                            // 💡 asignar FK manual (tu caso especial)
                            item.StrID = obj.StrID;

                            if (item.SttID != 0)
                            {
                                uow.SaleRepository.Attach<SleStatement>(item);
                            }
                            else
                            {
                                uow.SaleRepository.Add<SleStatement>(item);
                            }
                        }

                        // 🔹 3. Guardar hijos
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return obj;
        }

        public DataTableAdapter SleStatementRegister_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.SaleRepository.SleStatementRegister_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }

        public SleStatementRegister SleStatementRegister_L(SleStatementRegisterFilter obj)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SaleRepository.SleStatementRegister_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
