using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzCtnLinesProcess_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCtnLinesProcess_P(dr);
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

        public List<FrzDollTableVP_ListCE> FrzDollTableVP_List(FrzDollTableVP_ListFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDollTableVP_List(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public FrzCtnLinesProcess FrzCtnLinesProcess_Save(FrzCtnLinesProcess obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.ClpID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzCtnLinesProcess>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzCtnLinesProcess>(obj);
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


        public List<FrzCtnLinesProcessCE> FrzCtnLineIdCat_L(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnLineIdCat_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }



        public List<FrzCtnLinesProcessCE> FrzCtnListLines_L(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnListLines_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }



        public List<FrzCtnLinesProcessCE> FrzCtnListTablesBy_ID(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnListTablesBy_ID(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


        public List<FrzCtnLinesProcessCE> FrzCtnCmptGroupPerson(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnCmptGroupPerson(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


        public List<FrzCtnLinesProcessCE> FrzCtnGroupsByTables_ID(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnGroupsByTables_ID(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }



        public List<FrzCtnLinesProcessCE> FrzCtnExitCatByCategory_ID(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnExitCatByCategory_ID(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


        #region Obtener las lineas de producción activas
        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcess_ListActive(FrzCtnLinesProcessCE fil)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnLinesProcess_ListActive(fil);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion




        public int FrzCtnLinesProcess_SaveTrfs(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj.List)
                    {
                        uow.FrozenProductionRepository.FrzCtnLinesProcess_SaveTrfs(item, obj.PdgIDOrigin.Value, obj.PdgIDDestiny, obj.UsrCreateID.Value, obj.UsrUpdateID.Value, obj.ClpID.Value, obj.LpmHourTransferPerson, obj.TrnID.Value, obj.CttID.Value);
                    }
                    return 0;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public FrzProductionLineInitialCE FrzProductionLineInitial(FrzProductionLineInitialCE obj)
        {
            var list = new FrzProductionLineInitialCE();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj.ProductionLines)
                    {
                        if (item.SecStatus == 1)
                        {
                            obj.LncID = item.LncID;
                            list = uow.FrozenProductionRepository.FrzProductionLineInitial(obj);
                        }
                    }

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }



        public int FrzCtnAssistanceGroupPerson_I(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj.List)
                    {
                        uow.FrozenProductionRepository.FrzCtnAssistanceGroupPerson_I(item, obj.PdgID.Value, obj.ClpID.Value, obj.LpmHourInitial, obj.UsrCreateID.Value, obj.UsrUpdateID.Value);
                    }
                    return 0;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public int FrzCtnObservationsTables_I(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnObservationsTables_I(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }



        public List<FrzCtnLinesProcessCE> FrzCtnObservationsTables_L(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnObservationsTables_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


        public FrzCtnLinesProcessCE FrzCtnLinesProcess_Start(FrzCtnLinesProcessCE obj)
        {
            var list = new FrzCtnLinesProcessCE();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCtnLinesProcess_Start(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }


        public FrzCtnLinesProcessCE FrzCtnLinesProcess_End(FrzCtnLinesProcessCE obj)
        {
            var list = new FrzCtnLinesProcessCE();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCtnLinesProcess_End(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }


        public FrzCtnLinesProcessCE FrzCtnLinesProcessEnd(FrzCtnLinesProcessCE obj)
        {
            var list = new FrzCtnLinesProcessCE();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCtnLinesProcessEnd(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }


        public FrzCtnLinesProcessCE FrzCtnLinesProcessEnd_L(FrzCtnLinesProcessCE obj)
        {
            var list = new FrzCtnLinesProcessCE();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCtnLinesProcessEnd_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }

        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfigHour_L(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnLinesProcessConfigHour_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfInitial_L(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnLinesProcessConfInitial_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfigHour_Lst(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnLinesProcessConfigHour_Lst(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzProductionLineCE> FrzCtnListLines_LinesCreated(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnListLines_LinesCreated(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


        public async Task<FrzDollTableCE> getDataLine(FrzCtnLinesProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return await uow.FrozenProductionRepository.getDataLine(obj);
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
