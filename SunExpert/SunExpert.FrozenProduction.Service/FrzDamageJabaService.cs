using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {

        #region #region Listar todos las jabas dañadas
        public List<FrzDamageJabaCE> FrzDamageJaba_L(FrzDamageJabaCE obj)
        {
            List<FrzDamageJabaCE> list;

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzDamageJaba_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }
        #endregion



        #region Listar todos los lotes recepcionados filtrado por fechas
        public List<FrzReceptionFrozenSapCE> FrzDamageJaba_ListReceptionFrozen(FrzReceptionFrozenFilter obj)
        {

            if (obj.DateBegin == null)
            {
                obj.DateBegin = DateTime.Now;
            }
            if (obj.DateEnd == null)
            {
                obj.DateEnd = DateTime.Now;
            }

            List<FrzReceptionFrozenSapCE> list;

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzDamageJaba_ListReceptionFrozen(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }
        #endregion


        #region Guardar jaba dañada
        public FrzDamageJaba FrzDamageJaba_Save(FrzDamageJaba obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DmgID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzDamageJaba>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzDamageJaba>(obj);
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
        #endregion

    }
}
