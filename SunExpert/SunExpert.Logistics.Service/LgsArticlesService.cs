using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.RepositoryInterface.UoW;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {

        public DataTableAdapter LgsArticless_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = null;// uow.LogisticsRepository.LgsArticless_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        //public LgsArticles LgsArticles_Save(LgsArticles obj)
        //{
        //    LgsArticles article = new LgsArticles();
        //    using (ILogisticsUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            if (obj.ArtID != 0)
        //                uow.LogisticsRepository.Attach<LgsArticles>(obj);
        //            else uow.LogisticsRepository.Add<LgsArticles>(obj);
        //            uow.SaveChangesTransaction();
        //            //article = uow.LogisticsRepository.LgsArticles_Save(obj);
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex.GetBaseException();
        //        }
        //    }
        //    return article;
        //}
        //public List<LgsArticlesCE> LgsArticles_List(string Search)
        //{
        //    List<LgsArticlesCE> dta = new List<LgsArticlesCE>();
        //    using (ILogisticsUoW ouw = GetUoWInstance())
        //    {
        //        dta = ouw.LogisticsRepository.LgsArticles_List(Search);
        //    }
        //    return dta;
        //}
    }

}
