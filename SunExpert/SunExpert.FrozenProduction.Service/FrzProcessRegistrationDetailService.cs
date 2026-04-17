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

        public FrzProcessRegistrationDetail FrzProcessRegistrationDetail_Save(FrzProcessRegistrationDetail obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FpdID == 0)
                    {
                        uow.FrozenProductionRepository.Add<FrzProcessRegistrationDetail>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Attach<FrzProcessRegistrationDetail>(obj);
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

        public DataTableAdapter FrzProcessRegistrationDetail_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzProcessRegistrationDetail_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        #region Obtener todos los detalles de un pallet abastecido
        public List<FrzProcessRegistrationDetailCE> FrzProcessRegistrationDetail_Search(FrzProcessRegistrationDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzProcessRegistrationDetail_Search(obj);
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
