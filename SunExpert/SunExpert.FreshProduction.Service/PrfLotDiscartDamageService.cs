using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        #region  Lot Discart Damage - Pagination 

        public DataTableAdapter PrfLotDiscardDamage_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLotDiscardDamage_P(dr);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        #endregion

        #region Save - Guardar Daños de Lote despues de Calibrado
        public PrfLotDiscartDamageHeader PrfLotDiscartDamage_S(PrfLotDiscartDamageHeader obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    int suma = 0;
                    foreach (var item in obj.itemsDetails)
                    {
                        suma += item.LddValue;
                    }

                    if (suma != obj.LdhQuantityShows)
                    {
                        throw new Exception("Error, La Cantidad de fruta muestreado es: " + suma + ", no coincide con la cantidad ingresada para muestreo: " + obj.LdhQuantityShows + " || Diferencia => " + (obj.LdhQuantityShows - suma));
                    }

                    if (obj.LdhID != 0)
                    {
                        var details = obj.itemsDetails;
                        obj.itemsDetails = null;

                        uow.FreshProductionRepository.Attach<PrfLotDiscartDamageHeader>(obj);

                        if (details != null)
                        {
                            foreach (var item in details)
                            {
                                item.LdhID = obj.LdhID;
                                if (item.LddID != 0)
                                {
                                    uow.FreshProductionRepository.Attach<PrfLotDiscartDamage>(item);
                                }
                                else
                                {
                                    uow.FreshProductionRepository.Add<PrfLotDiscartDamage>(item);
                                }
                            }
                            obj.itemsDetails = details;
                        }
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfLotDiscartDamageHeader>(obj);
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

        #region Lot Discart Damage - Listar todos los daños
        public List<PrfLotDiscartDamageCE> PrfLotDiscartDamage_L(byte TypeCultive, int RcfID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotDiscartDamage_L(TypeCultive, RcfID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        #endregion

        #region Lot Discart Damage - Cabecera
        public PrfLotDiscartDamageHeaderCE PrfLotDiscartDamageHeader_S(int RcfID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotDiscartDamageHeader_S(RcfID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        #endregion

        #region Lot Discart Damage - Tranferir a Congelado
        public PrfReceptionFreshCE PrfLotDiscartDamageTranfer_S(PrfReceptionFreshCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotDiscartDamageTranfer_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        #endregion
    }
}
