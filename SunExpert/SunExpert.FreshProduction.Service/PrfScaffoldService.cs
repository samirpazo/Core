using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    //class PrfScaffoldService
    public partial class FreshProductionService
    {
        public List<PrfScaffold> PrfScaffold_L()
        {
            try
            {
                List<PrfScaffold> list = new List<PrfScaffold>();
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    list = uow.FreshProductionRepository.PrfScaffold_L();
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public DataTableAdapter PrfScaffold_P(DataTableRequest dtr)
        {
            try
            {
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    var answer = uow.FreshProductionRepository.PrfScaffold_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public PrfScaffold PrfScaffold_S(PrfScaffold obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.ScfId != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfScaffold>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfScaffold>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
    }
}
