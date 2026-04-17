using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Logistics.RepositoryInterface.UoW;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService

    {
        #region actualizar dias desbloqueo
        public int LgsArticleSap_UpdateDayUnlock(LgsArticleCE obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsArticleSap_UpdateDayUnlock(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region listado de artículos SAP
        public List<LgsArticleCE> LgsArticleSap_List(LgsArticleSapFilter fil)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsArticleSap_List(fil);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public DataTableAdapter LgsArticles_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsArticles_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTableAdapter LgsArticlesOutput_List(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsArticlesOutput_List(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTableAdapter LgsArticlesInput_List(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsArticlesInput_List(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public LgsArticleCE LgsArticle_Save(LgsArticleCE obj)
        {
            LgsArticleCE article = new LgsArticleCE();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    article = uow.LogisticsRepository.LgsArticleCE_Save(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return article;
        }
        public DataTable LgsArticleReport(DataTableRequest dr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsArticleReport(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
