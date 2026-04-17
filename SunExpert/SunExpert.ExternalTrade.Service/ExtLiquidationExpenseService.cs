using System;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        public DataTableAdapter ExtLiquidationExpense_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtLiquidationExpense_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }


        public ExtLiquidationExpense ExtLiquidationExpense_Save(ExtLiquidationExpense obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.EleID != 0)
                    {

                        uow.ExternalTradeRepository.Attach<ExtLiquidationExpense>(obj);
                    }
                    else
                    {
                        uow.ExternalTradeRepository.Add<ExtLiquidationExpense>(obj);
                    }

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
