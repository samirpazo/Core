using System;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzProductionGroup_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzProductionGroup_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public FrzProductionGroup FrzProductionGroup_Save(FrzProductionGroup obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PdgID != 0)
                    {

                        var list = obj.FrzProductionGroupDetail;

                        obj.FrzProductionGroupDetail = null;

                        uow.FrozenProductionRepository.Attach<FrzProductionGroup>(obj);

                        if (list != null)
                        {

                            foreach (var item in list)
                            {
                                item.PdgID = obj.PdgID;
                                if (item.PgdID == 0)
                                {
                                    uow.FrozenProductionRepository.Add(item);
                                }
                                else
                                {
                                    uow.FrozenProductionRepository.Attach(item);

                                }

                            }
                        }

                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzProductionGroup>(obj);



                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
    }
}
