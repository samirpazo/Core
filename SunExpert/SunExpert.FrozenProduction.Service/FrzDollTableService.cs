using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        #region Guardar
        public FrzDollTable FrzDollTable_Save(FrzDollTable obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DtbID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzDollTable>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzDollTable>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
                return obj;
            }
        }
        #endregion

        #region Obtener la lista de muñecos por mesa
        public List<FrzDollTableCE> FrzDollTable_List(FrzDollTableFilter fil)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzDollTable_List(fil);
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
