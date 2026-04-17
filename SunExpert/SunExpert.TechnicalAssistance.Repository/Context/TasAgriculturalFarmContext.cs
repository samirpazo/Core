
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public void TasAgriculturalFarm_UpdateGeometryWkt(int fagId, string wkt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAgriculturalFarm_UpdateGeometryWkt"
                , SqlHelper.SqlParameter("Wkt", wkt)
                , SqlHelper.SqlParameter("FagID", fagId)
            );
        }
        public void TasAgriculturalFarm_UpdatePoint(int fagId, double lat, double lon)
        {
            // No actualizar FagGeom aquí para respetar constraint que exige Polygon/MultiPolygon

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAgriculturalFarm_UpdatePoint"
                , SqlHelper.SqlParameter("Lat", lat)
                , SqlHelper.SqlParameter("Long", lon)
                , SqlHelper.SqlParameter("FagID", fagId)
                );
        }
        public DataTableAdapter TasAgriculturalFarmByPagination(DataTableRequest dt)
        {
            TasAgriculturalFarmCE usr = dt.GetFilter<TasAgriculturalFarmCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAgriculturalFarmCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("PrdID", usr.PrdID)
                , SqlHelper.SqlParameter("ZonID", usr.ZonID)
                , SqlHelper.SqlParameter("TypePartner", usr.TypePartner)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasAgriculturalFarmCE> list = ObjContext.Translate<TasAgriculturalFarmCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public TasAgriculturalFarmCE TasAgriculturalFarmsS(string codsenaza, int FagID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TasSenasa_List",
                    SqlHelper.SqlParameter("@CodSenasa", codsenaza),
                    SqlHelper.SqlParameter("@FagID", FagID)
                );

            TasAgriculturalFarmCE tasp = ObjContext.Translate<TasAgriculturalFarmCE>(reader).FirstOrDefault();

            return tasp;
        }
        public List<TasAgriculturalFarmCE> AgriculturalFarmLot(TasCodSenasaFilter Senasa)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
               "TasFarmLot_byCodSensa",
               SqlHelper.SqlParameter("@CodSenasa", Senasa.CodSenasa),
               SqlHelper.SqlParameter("@Date", Senasa.Date),
               SqlHelper.SqlParameter("@FagID", Senasa.FagID),
               SqlHelper.SqlParameter("@ValidateAlert", Senasa.ValidateAlert)
               );
            List<TasAgriculturalFarmCE> list = ObjContext.Translate<TasAgriculturalFarmCE>(reader).ToList();
            return list;
        }

        public List<TasAgriculturalFarmCE> TasFarmLots_byFltIDs(TasCodSenasaFilter Senasa)
        {

            var parameters = new List<SqlParameter>
            {
                 new SqlParameter("@FagID", Senasa.FagID)
            };

            var table = new DataTable();
            table.Columns.Add("FltID", typeof(string));

            foreach (var cod in Senasa.FltIDs.Where(c => c > 0))
            {
                table.Rows.Add(cod);
            }

            var tvpParam = new SqlParameter("@Codigos", SqlDbType.Structured)
            {
                TypeName = "dbo.FilterByFltIDTableType",  // NOMBRE EXACTO DEL TIPO EN SQL
                Value = table
            };

            parameters.Add(tvpParam);


            var reader = SqlHelper.ExecuteDataReader(this,
               "TasFarmLots_byFltIDs", parameters.ToArray()
               );
            List<TasAgriculturalFarmCE> list = ObjContext.Translate<TasAgriculturalFarmCE>(reader).ToList();
            return list;
        }

        // Geo: listar fundos por bbox (retorna WKT)
        public List<SimpleGeoWktCE> AgriculturalFarm_Geo(double? minLon, double? minLat, double? maxLon, double? maxLat)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasAgriculturalFarm_Geo",
                SqlHelper.SqlParameter("@MinLon", minLon),
                SqlHelper.SqlParameter("@MinLat", minLat),
                SqlHelper.SqlParameter("@MaxLon", maxLon),
                SqlHelper.SqlParameter("@MaxLat", maxLat)
            );

            return ObjContext.Translate<SimpleGeoWktCE>(reader).ToList();
        }

        public List<SimpleGeoWktCE> AgriculturalFarm_GeoById(int fagId)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasAgriculturalFarm_GeoById",
                SqlHelper.SqlParameter("@FagID", fagId)
            );

            return ObjContext.Translate<SimpleGeoWktCE>(reader).ToList();
        }
        public List<SimpleGeoWktCE> AgriculturalFarm_GeoNearby(double lat, double lon, int radius)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasAgriculturalFarm_GeoNearby",
                SqlHelper.SqlParameter("@Lat", lat),
                SqlHelper.SqlParameter("@Lon", lon),
                SqlHelper.SqlParameter("@RadiusMeters", radius)
            );

            return ObjContext.Translate<SimpleGeoWktCE>(reader).ToList();
        }
    }
}
