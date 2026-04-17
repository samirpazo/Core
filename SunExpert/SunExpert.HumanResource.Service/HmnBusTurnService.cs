using System;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region Insertar un turno de bus - cuando inicie o termine
        public HmnBusTurn HmnBusTurn_Save(HmnBusTurn obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.BtrID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnBusTurn>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnBusTurn>(obj);
                    }
                    uow.SaveChangesTransaction();

                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Insertar un ingreso al bus
        public HmnEntryPersonBus HmnEntryPersonBus_Save(HmnEntryPersonBus obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.EpbID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnEntryPersonBus>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnEntryPersonBus>(obj);
                    }
                    uow.SaveChangesTransaction();

                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    uow.HumanResourceRepository.HmnEntryPersonBus_Log(obj);
                    throw ex;
                }
            }
        }
        #endregion


        #region Validar si hay un turno activo
        public HmnBusTurnCE HmnBusTurn_Active(HmnBusTurnCE obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.HumanResourceRepository.HmnBusTurn_Active(obj);

                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Obtener cuantas personas van subiendo
        public HmnBusTurnCE HmnEntryPersonBus_QuantityByTurnActive(HmnBusTurnCE obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.HumanResourceRepository.HmnEntryPersonBus_QuantityByTurnActive(obj);

                    return obj;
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
