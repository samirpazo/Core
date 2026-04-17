using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzCreateTable_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzCreateTable_P(dr);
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

        public FrzCreateTable FrzCreateTable_Save(FrzCreateTable obj, int NumTable)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (NumTable == 1)
                    {
                        if (obj.CttID != 0)
                        {
                            uow.FrozenProductionRepository.Attach<FrzCreateTable>(obj);
                        }
                        else
                        {
                            uow.FrozenProductionRepository.Add<FrzCreateTable>(obj);
                        }

                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        string Name = obj.CttName;
                        byte position = 1;
                        for (int i = 1; i <= NumTable; i++)
                        {
                            if (i % 2 == 0)
                            {
                                position = 2;
                            }
                            else
                            {
                                position = 1;
                            }
                            obj.CttPosition = position;
                            obj.CttName = Name + '-' + i;
                            uow.FrozenProductionRepository.Add<FrzCreateTable>(obj);
                            uow.SaveChangesTransaction();
                        }

                    }

                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }

        }

        public FrzCreateTable FrzCreateTable_Save(FrzCreateTable obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CttID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzCreateTable>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzCreateTable>(obj);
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

        public void FrzCreateTable_DeleteMassive(List<FrzCreateTable> obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj != null)
                    {
                        uow.FrozenProductionRepository.Attach<FrzCreateTable>(obj);
                    }

                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

        }

        public List<FrzCreateTableCE> FrzTablesLineas_L(FrzCreateTableCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzTablesLineas_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        #region Lista de mesas en proceso
        public List<FrzCreateTableCE> FrzCreateTable_InProcess(FrzCreateTableFilter fil)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCreateTable_InProcess(fil);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion


    }
}
