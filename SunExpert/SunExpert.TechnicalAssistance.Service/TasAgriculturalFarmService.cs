using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Filter;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasAgriculturalFarm_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAgriculturalFarm_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<TasAgriculturalFarmCE> AgriculturalFarmLot(TasCodSenasaFilter Senasa)
        {
            List<TasAgriculturalFarmCE> dta = new List<TasAgriculturalFarmCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                dta = uow.TechnicalAssistanceRepository.AgriculturalFarmLot(Senasa);
            }
            return dta;
        }

        public List<TasAgriculturalFarmCE> TasFarmLots_byFltIDs(TasCodSenasaFilter Senasa)
        {
            List<TasAgriculturalFarmCE> dta = new List<TasAgriculturalFarmCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                dta = uow.TechnicalAssistanceRepository.TasFarmLots_byFltIDs(Senasa);
            }
            return dta;
        }

        public TasAgriculturalFarm TasAgriculturalFarmInsert(TasAgriculturalFarm taf, int usrCreate)
        {
            taf.UsrCreateID = usrCreate;
            //  taf.FrcDateBegin = DateTime.Now;
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<TasAgriculturalFarm>(taf);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
                return taf;
            }
        }


        public TasAgriculturalFarm TasAgriculturalFarmUpdate(TasAgriculturalFarm taf, int usrUpdate)
        {
            taf.UsrUpdateID = usrUpdate;

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<TasAgriculturalFarm>(taf);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return taf;
        }

        public TasAgriculturalFarmCE TasAgriculturalFarmsS(string codsenaza)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasAgriculturalFarmsS(codsenaza);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

        // Geometry updates
        public void TasAgriculturalFarm_UpdateGeometryWkt(int fagId, string wkt)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                uow.TechnicalAssistanceRepository.TasAgriculturalFarm_UpdateGeometryWkt(fagId, wkt);
            }
        }
        public void TasAgriculturalFarm_UpdatePoint(int fagId, double lat, double lon)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                uow.TechnicalAssistanceRepository.TasAgriculturalFarm_UpdatePoint(fagId, lat, lon);
            }
        }
        public List<SimpleGeoWktCE> AgriculturalFarm_GeoNearby(double lat, double lon, int radius)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.AgriculturalFarm_GeoNearby(lat, lon, radius);
            }
        }
        public List<SimpleGeoWktCE> AgriculturalFarm_Geo(double? minLon, double? minLat, double? maxLon, double? maxLat)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.AgriculturalFarm_Geo(minLon, minLat, maxLon, maxLat);
            }
        }
        public List<SimpleGeoWktCE> AgriculturalFarm_GeoById(int fagId)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.AgriculturalFarm_GeoById(fagId);
            }
        }

        //public TasAgriculturalFarm TasAgriculturalFarm_Save(TasAgriculturalFarm obj)
        //{
        //    TasAgriculturalFarm agf = new TasAgriculturalFarm();
        //    using (ITechnicalAssistanceUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            if (obj.FagID != 0)
        //                uow.TechnicalAssistanceRepository.Attach<TasAgriculturalFarm>(obj);
        //            else uow.TechnicalAssistanceRepository.Add<TasAgriculturalFarm>(obj);
        //            uow.SaveChangesTransaction();
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex.GetBaseException();
        //        }
        //        return agf;
        //    }
        //}
    }
}
