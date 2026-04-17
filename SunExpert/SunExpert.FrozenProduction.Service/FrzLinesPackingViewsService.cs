using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {

        public List<FrzPackingLinesOutProcessCE> FrzPackingLines_L(FrzPackingLinesOutProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzPackingLines_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


        public FrzPackingLinesOutProcessCE FrzProductionLineInitial(FrzPackingLinesOutProcessCE obj)
        {
            var list = new FrzPackingLinesOutProcessCE();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzProductionLineInitial(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }


        public FrzPackingLinesOutProcessCE FrzPackingLineProcessEnd(FrzPackingLinesOutProcessCE obj)
        {
            var list = new FrzPackingLinesOutProcessCE();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingLineProcessEnd(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }


        public FrzPackingLinesOutProcessCE FrzPackingLineEnd_L(FrzPackingLinesOutProcessCE obj)
        {
            var list = new FrzPackingLinesOutProcessCE();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingLineEnd_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }

        public List<FrzPackingSealersBagProccessCE> Returnbagsprocess(FrzPackingSealersBagProccessCE obj)
        {
            var list = new List<FrzPackingSealersBagProccessCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.Returnbagsprocess(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }

        public List<FrzPackingSealersBagProccessLCE> getSealersByLineOutProcess_L(FrzPackingSealersBagProccessLCE obj)
        {
            var list = new List<FrzPackingSealersBagProccessLCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.getSealersByLineOutProcess_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }

        public List<FrzPackingSealersBagProccessCE> FrzPackingLinesOutByID_L(FrzPackingSealersBagProccessCE obj)
        {
            var list = new List<FrzPackingSealersBagProccessCE>();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzPackingLinesOutByID_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }




    }
}
