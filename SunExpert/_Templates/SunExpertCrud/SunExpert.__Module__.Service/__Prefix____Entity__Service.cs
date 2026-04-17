using System;
using System.Collections.Generic;
using SunExpert.__Module__.Domain.Entity;
using SunExpert.__Module__.Domain.Customize;
using SunExpert.__Module__.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.__Module__.Service
{
    public partial class __Module__Service
    {
        #region Save __Prefix____Entity__
        public __Prefix____Entity__ __Prefix____Entity___Save(__Prefix____Entity__ obj)
        {
            using (I__Module__UoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.__Id__ != 0)
                    {
                        uow.__Module__Repository.Attach<__Prefix____Entity__>(obj);
                    }
                    else
                    {
                        uow.__Module__Repository.Add<__Prefix____Entity__>(obj);
                    }
                    uow.SaveChangesTransaction();

                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Pagination __Prefix____Entity__
        public DataTableAdapter __Prefix____Entity___P(DataTableRequest dt)
        {
            using (I__Module__UoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.__Module__Repository.__Prefix____Entity___P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        
        #region List __Prefix____Entity__
        public List<__Prefix____Entity__CE> __Prefix____Entity___L()
        {
            using (I__Module__UoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.__Module__Repository.__Prefix____Entity___L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}