using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize.PrfLayette;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        #region Layette - Cargar Parihuelas de USA
        public List<PrfLayettePalletCE> PrfLayettePallet_L(PrfLayetteFilterCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLayettePallet_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Layette - Listar todas las canastillas
        public List<PrfLayetteCE> PrfLayette_S()
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLayette_S();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Layette - Listar Parihuela asignada a una Canastilla
        public List<PrfLayetteDetailCE> PrfLayetteDetail_S(PrfLayetteFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLayetteDetail_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Layette - Save

        public PrfLayette PrfLayette_Save(PrfLayette obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LytID != 0)
                    {
                        List<PrfLayetteDetail> details = obj.itemsDetail;
                        obj.itemsDetail = null;
                        uow.FreshProductionRepository.Attach(obj);

                        if (details != null)
                        {
                            for (int i = 0; i < details.Count; i++)
                            {
                                details[i].LytID = obj.LytID;
                                uow.FreshProductionRepository.Attach(details[i]);
                            }
                        }
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfLayette>(obj);
                    }

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Layette - Save, envio a congelado

        public PrfLayetteFrozen PrfLayetteFrozen_Save(PrfLayetteFrozen obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FrzID == 0)
                    {
                        uow.FreshProductionRepository.Add<PrfLayetteFrozen>(obj);
                    }
                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Layette - Guardar para reproceso

        public PrfLayetteRework PrfLayetteRework_Save(PrfLayetteRework obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FreshProductionRepository.Add<PrfLayetteRework>(obj);

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Layette - Listar Canastillas formada, ya pasada por el proceso de hidro
        public List<PrfLayetteFormedCE> PrfLayetteFormed_L(PrfLayetteFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLayetteFormed_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Obtencion posiciones de canastillas
        public List<PrfLayettePositionCE> PrfLayettePosition_L(PrfLayettePositionCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLayettePosition_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Layette -  Guardar Poscion 

        public PrfLayetteDetail PrfLayetteUpdatePosition_U(PrfLayetteDetail obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LydID != 0)

                    {
                        uow.FreshProductionRepository.Attach<PrfLayetteDetail>(obj);
                    }

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region crud-  poscione en canastillas

        public DataTableAdapter PrfLayettePosition_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLayettePosition_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public PrfLayettePosition PrfLayettePosition_S(PrfLayettePosition obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LypID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfLayettePosition>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfLayettePosition>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return obj;

        }

        #endregion


        #region Canastillas en Piso
        public List<PrfLayetteDetailOnFloorCE> PrfLayetteDetailOnFloor_L(int lytID)
        {
            List<PrfLayetteDetailOnFloorCE> list = new List<PrfLayetteDetailOnFloorCE>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLayetteDetailOnFloor_L(lytID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public List<PrfLayetteDetailOnFloorCE> PrfLayetteDetailTableOnFloor_L(PrfLayetteDetailTableOnFloorCE obj)
        {
            List<PrfLayetteDetailOnFloorCE> list = new List<PrfLayetteDetailOnFloorCE>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLayetteDetailTableOnFloor_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public List<PrfLayetteCoolingCE> PrfLayetteOnFloor_L()
        {
            List<PrfLayetteCoolingCE> list = new List<PrfLayetteCoolingCE>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLayetteOnFloor_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public PrfLayetteCoolingCE PrfLayetteOnFloorPickUp(PrfLayetteDetailOnFloorCE det)
        {
            PrfLayetteCoolingCE obj = new PrfLayetteCoolingCE();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.FreshProductionRepository.PrfLayetteOnFloorPickUp(det);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }
        #endregion
    }
}
