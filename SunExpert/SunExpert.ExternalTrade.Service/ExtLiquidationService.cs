using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        public DataTableAdapter ExtLiquidation_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtLiquidation_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }


        public ExtLiquidation ExtLiquidation_Save(ExtLiquidation obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.ExlID != 0)
                    {


                        List<ExtLiquidationDetail> details = obj.ExtLiquidationDetail;
                        obj.ExtLiquidationDetail = null;
                        uow.ExternalTradeRepository.Attach(obj);

                        if (details != null)
                        {
                            for (int i = 0; i < details.Count; i++)
                            {
                                details[i].ExlID = obj.ExlID;
                                uow.ExternalTradeRepository.Attach(details[i]);
                            }
                        }


                        uow.ExternalTradeRepository.Attach<ExtLiquidation>(obj);
                    }
                    else
                    {
                        uow.ExternalTradeRepository.Add<ExtLiquidation>(obj);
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
