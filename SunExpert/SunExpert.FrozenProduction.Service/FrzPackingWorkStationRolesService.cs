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
        public FrzPackingWorkStationRoles FrzPackingWorkStationRoles_Save(FrzPackingWorkStationRoles obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.WsrID != 0)
                    {

                        var list = obj.FrzPackingWorkStationRolesDetail;

                        obj.FrzPackingWorkStationRolesDetail = null;

                        uow.FrozenProductionRepository.Attach<FrzPackingWorkStationRoles>(obj);
                        if (list != null)
                        {
                            foreach (var item in list)
                            {
                                item.WsrID = obj.WsrID;
                                if (item.SrdID == 0)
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
                        uow.FrozenProductionRepository.Add<FrzPackingWorkStationRoles>(obj);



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

        public List<FrzPackingWorkStationRolesDetailCE> FrzPackingWorkStationRoles_L(FrzPackingWorkStationRolesDetailCE obj)
        {
            List<FrzPackingWorkStationRolesDetailCE> list = new List<FrzPackingWorkStationRolesDetailCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingWorkStationRoles_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }


        public DataTableAdapter FrzPackingWorkStationRoles_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingWorkStationRoles_P(dr);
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
