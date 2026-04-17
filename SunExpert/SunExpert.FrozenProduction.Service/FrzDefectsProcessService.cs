using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzDefectsProcess_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzDefectsProcess_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public FrzDefectsProcess FrzDefectsProcess_S(FrzDefectsProcess obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DfpID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzDefectsProcess>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzDefectsProcess>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                return obj;
            }
        }
        public List<FrzDefectsProcessCE> FrzDefectsProcess_L(FrzDefectsProcessCE obj)
        {
            List<FrzDefectsProcessCE> list = new List<FrzDefectsProcessCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzDefectsProcess_L(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
    }
}
