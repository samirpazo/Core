using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.RepositoryInterface.UoW;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {
        public DataTableAdapter LgsQuote_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsQuote_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }

        public LgsQuoteCE LgsQuote_S(DataTableRequest dr)
        {

            LgsQuoteCE list = new LgsQuoteCE();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsQuote_S(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }

        public void LgsQuoteSave(LgsQuote dr)
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.LogisticsRepository.Attach<LgsQuote>(dr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public void LgsQuoteGroupSave(LgsQuoteGroup dr)
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();
                    List<LgsQuote> quotes = dr.Quotes;
                    dr.Quotes = null;
                    uow.LogisticsRepository.Add<LgsQuoteGroup>(dr);
                    uow.SaveChanges();
                    foreach (var item in quotes)
                    {
                        item.GrqID = dr.GrqID;
                        //   item.details = null;
                        uow.LogisticsRepository.Add<LgsQuote>(item);
                        uow.SaveChanges();

                    }


                    uow.SaveChanges();
                    uow.Commit();
                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
