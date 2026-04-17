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

        public DataTableAdapter FrzCtnResponsibleStop_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCtnResponsibleStop_P(dr);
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

        public FrzCtnResponsibleStop FrzCtnResponsibleStop_Save(FrzCtnResponsibleStop obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CrpID != 0)
                    {

                        var list = obj.FrzCtnResponsibleStopDetail;

                        obj.FrzCtnResponsibleStopDetail = null;

                        uow.FrozenProductionRepository.Attach<FrzCtnResponsibleStop>(obj);


                        if (list != null)
                        {
                            foreach (var item in list)
                            {
                                item.CrpID = obj.CrpID;
                                if (item.RsdID == 0)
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
                        uow.FrozenProductionRepository.Add<FrzCtnResponsibleStop>(obj);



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

        public List<FrzCtnResponsibleStopCE> FrzCtnResponsibleStop_L(FrzCtnResponsibleStopCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnResponsibleStop_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


    }
}
