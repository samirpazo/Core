using System;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.RepositoryInterface.UoW;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {

        public DataTableAdapter LgsItemsGroupArticle_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsItemsGroupArticle_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }


        public void LgsItemsGroupArticle_Save(LgsItemsGroupArticle obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.IgaID != 0)
                    {
                        uow.LogisticsRepository.Attach<LgsItemsGroupArticle>(obj);
                    }
                    else
                    {
                        uow.LogisticsRepository.Add<LgsItemsGroupArticle>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }

            }
        }
    }
}
