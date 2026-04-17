using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public PrfSampleQualityDamageHead PrfSampleQualityDamageHead_Save(PrfSampleQualityDamageHead obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SqhID != 0)
                    {
                        if (obj.PrfSampleQualityDamage != null)
                        {
                            uow.FreshProductionRepository.Attach<PrfSampleQualityDamage>(obj.PrfSampleQualityDamage);

                        }
                        obj.PrfSampleQualityDamage = null;

                        uow.FreshProductionRepository.Attach<PrfSampleQualityDamageHead>(obj);
                    }
                    else
                    {

                        uow.FreshProductionRepository.Add<PrfSampleQualityDamageHead>(obj);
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



        public List<PrfSampleQualityDamageHeadCE> PrfSampleQualityDamageHead_L(PrfSampleQualityDamageHeadCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfSampleQualityDamageHead_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        #region Actualizar en grupo las cabeceras con con la general
        public void PrfSampleQualityDamageHead_UpdateGroup(PrfSampleQuality obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FreshProductionRepository.PrfSampleQualityDamageHead_UpdateGroup(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Buscar los detalles (PrfSampleQualityDamage) por su cabecera (PrfSampleQualityDamageHead)
        public List<PrfSampleQualityDamageCE> PrfSampleQualityDamage_SearchByHead(int SqhID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfSampleQualityDamage_SearchByHead(SqhID);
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
