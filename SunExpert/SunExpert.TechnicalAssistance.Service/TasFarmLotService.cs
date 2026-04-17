using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Filter;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasFarmLot_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasFarmLot_P(dr);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }


        public TasFarmLot TasFarmLot_Save(TasFarmLot obj)
        {
            TasFarmLot flt = new TasFarmLot();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FltID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasFarmLot>(obj);
                    else
                        uow.TechnicalAssistanceRepository.Add<TasFarmLot>(obj);
                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return flt;
            }
        }

        public List<TasFarmLotCE> FarmLotCV_List(int Fundo)
        {
            List<TasFarmLotCE> dta = new List<TasFarmLotCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.FarmLotCV_List(Fundo);
            }
            return dta;
        }


        #region obtener los lotes de los cuales se hacen la transferencia de frescos a congelado
        public TasFarmLotCE TasFarmLot_SearchLotTransfer(TasFarmLotFilter obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasFarmLot_SearchLotTransfer(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

            }
        }
        #endregion


        #region Actualizar lotes aprobados
        public void TasFarmLotApproved_I(TasFarmLotCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.TechnicalAssistanceRepository.TasFarmLotApproved_I(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

            }
        }
        #endregion

        public void TasFarmLot_UpdateMassive(List<TasFarmLotCE> obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in obj)
                    {
                        uow.TechnicalAssistanceRepository.TasFarmLot_UpdateMassiveSP(item);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        // Geometry updates
        public void TasFarmLot_UpdateGeometryWkt(int fltId, string wkt)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                uow.TechnicalAssistanceRepository.TasFarmLot_UpdateGeometryWkt(fltId, wkt);
            }
        }
        public void TasFarmLot_UpdatePoint(int fltId, double lat, double lon)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                uow.TechnicalAssistanceRepository.TasFarmLot_UpdatePoint(fltId, lat, lon);
            }
        }
        public List<SimpleGeoWktCE> TasFarmLot_GeoByFag(int fagId)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.TasFarmLot_GeoByFag(fagId);
            }
        }
        public List<SimpleGeoWktCE> TasFarmSublot_GeoByParent(int parentFltId)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.TasFarmSublot_GeoByParent(parentFltId);
            }
        }
        public List<SimpleGeoWktCE> TasFarmLot_GeoById(int fltId)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.TasFarmLot_GeoById(fltId);
            }
        }
    }
}
