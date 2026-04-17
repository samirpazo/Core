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
        public FrzProcessRegistration FrzProcessRegistration_Save(FrzProcessRegistration obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FprID == 0)
                    {
                        uow.FrozenProductionRepository.Add<FrzProcessRegistration>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Attach<FrzProcessRegistrationDetail>(obj.DataProcessRegistrationDetail);
                        uow.FrozenProductionRepository.Attach<FrzDiscardReceptionProcess>(obj.DataDiscardReceptionProcess);
                        obj.DataProcessRegistrationDetail = null;
                        obj.DataDiscardReceptionProcess = null;

                        uow.FrozenProductionRepository.Attach<FrzProcessRegistration>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }

        public DataTableAdapter FrzProcessRegistration_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzProcessRegistration_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public FrzProcessRegistrationCE FrzProcessRegistration_S(FrzProcessRegistrationCE obj)
        {
            FrzProcessRegistrationCE list = new FrzProcessRegistrationCE();

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzProcessRegistration_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }


        #region Obtener todos los saldos que son para verde proceso
        public List<FrzDiscardReceptionProcessCE> FrzDiscardReceptionProcess_Search(FrzDiscardReceptionProcessCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDiscardReceptionProcess_Search(obj);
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
