using System;
using System.Collections.Generic;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.RepositoryInterface.UoW;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {
        public List<LgsArticleCategoryCE> Lgs_article_category_search(LgsArticleCategoryCE obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.Lgs_article_category_search(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
