using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzPackingGroup_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingGroup_P(dr);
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

        public List<FrzPackingGroupDetailCE> FrzPackingGroupDetail_L(FrzPackingGroup obj)
        {
            List<FrzPackingGroupDetailCE> list = new List<FrzPackingGroupDetailCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingGroupDetail_L(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<FrzPackingGroupDetailCE> FrzPackingGroup_ListLinesIn(FrzPackingAssistanceLineInProcess obj)
        {
            List<FrzPackingGroupDetailCE> list = new List<FrzPackingGroupDetailCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingGroup_ListLinesIn(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }



        public FrzPackingGroup FrzPackingGroup_Save(FrzPackingGroup obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PggID != 0)
                    {
                        var list = obj.frzPackingGroupDetailList;

                        obj.frzPackingGroupDetailList = null;

                        uow.FrozenProductionRepository.Attach<FrzPackingGroup>(obj);

                        foreach (var item in list)
                        {
                            item.PggID = obj.PggID;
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
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzPackingGroup>(obj);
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

        public List<FrzPackingGroup> FrzPackingGroup_L(FrzPackingGroup obj)
        {
            List<FrzPackingGroup> list = new List<FrzPackingGroup>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingGroup_L(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<FrzPackingGroupDetailCE> FrzPackingGroup_ListLinesOut(FrzPackingAssistanceLineOutProcess obj)
        {
            List<FrzPackingGroupDetailCE> list = new List<FrzPackingGroupDetailCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingGroup_ListLinesOut(obj);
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
