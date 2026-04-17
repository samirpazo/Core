using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public void TasFarmLot_UpdateGeometryWkt(int fltId, string wkt)
        {
            SqlHelper.ExecuteSqlCommand(
                this,
                "TasFarmLot_UpdateGeometryWkt",
                SqlHelper.SqlParameter("@FltID", fltId),
                SqlHelper.SqlParameter("@Wkt", wkt)
            );
        }
        public void TasFarmLot_UpdatePoint(int fltId, double lat, double lon)
        {
            SqlHelper.ExecuteSqlCommand(
                this,
                "TasFarmLot_UpdatePoint",
                SqlHelper.SqlParameter("@FltID", fltId),
                SqlHelper.SqlParameter("@Lat", lat),
                SqlHelper.SqlParameter("@Lon", lon)
            );
        }
        public DataTableAdapter TasFarmLotByPagination(DataTableRequest dt)
        {
            TasFarmLotCE usr = dt.GetFilter<TasFarmLotCE>();
            TasFarmLotFilter filter = dt.GetFilter<TasFarmLotFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasFarmLotCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("FagID", usr.FagID)
                , SqlHelper.SqlParameter("FltLevel", (usr.FltLevel.HasValue && usr.FltLevel.Value > 0) ? (object)usr.FltLevel.Value : (object)System.DBNull.Value)
                , SqlHelper.SqlParameter("TypeSupplier", (filter.TypeSupplier > 0) ? (object)filter.TypeSupplier : (object)System.DBNull.Value)
                , SqlHelper.SqlParameter("TypeCrop", (filter.TypeCrop > 0) ? (object)filter.TypeCrop : (object)System.DBNull.Value)
                , SqlHelper.SqlParameter("Cultive", (filter.Cultive > 0) ? (object)filter.Cultive : (object)System.DBNull.Value)
                , SqlHelper.SqlParameter("VrtID", (filter.VrtID > 0) ? (object)filter.VrtID : (object)System.DBNull.Value)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasFarmLotCE> list = ObjContext.Translate<TasFarmLotCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<TasFarmLotCE> FarmLotCV_List(int Fundo)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasFarmLotCV_List",
                SqlHelper.SqlParameter("@FagID", Fundo)
                );
            List<TasFarmLotCE> list = ObjContext.Translate<TasFarmLotCE>(reader).ToList();
            return list;
        }

        #region obtener los lotes de los cuales se hacen la transferencia de frescos a congelado
        public TasFarmLotCE TasFarmLot_SearchLotTransfer(TasFarmLotFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TasFarmLot_SearchLotTransfer"
                    , SqlHelper.SqlParameter("OriginTransfer", obj.OriginTransfer)
                ); ;

            TasFarmLotCE lot = ObjContext.Translate<TasFarmLotCE>(reader).FirstOrDefault();

            return lot;
        }
        #endregion

        // Geo: listar lotes por FagID (retorna WKT)
        public List<SimpleGeoWktCE> TasFarmLot_GeoByFag(int fagId)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasFarmLot_GeoByFag",
                SqlHelper.SqlParameter("@FagID", fagId)
            );

            return ObjContext.Translate<SimpleGeoWktCE>(reader).ToList();
        }

        // Geo: listar sublotes por FkFltID (retorna WKT)
        public List<SimpleGeoWktCE> TasFarmSublot_GeoByParent(int parentFltId)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasFarmSublot_GeoByParent",
                SqlHelper.SqlParameter("@ParentFltID", parentFltId)
            );

            return ObjContext.Translate<SimpleGeoWktCE>(reader).ToList();
        }

        // Geo: un lote por ID (retorna WKT)
        public List<SimpleGeoWktCE> TasFarmLot_GeoById(int fltId)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasFarmLot_GeoById",
                SqlHelper.SqlParameter("@FltID", fltId)
            );

            return ObjContext.Translate<SimpleGeoWktCE>(reader).ToList();
        }

        #region Actualizar lotes aprobados
        public void TasFarmLotApproved_I(TasFarmLotCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "TasFarmLotApproved_I",
                    SqlHelper.SqlParameter("FltIDs", obj.FltIDs),
                    SqlHelper.SqlParameter("Xstatus", obj.Xstatus)
                );
        }
        #endregion

        public void TasFarmLot_UpdateMassiveSP(TasFarmLotCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                this,
                "TasFarmLot_UpdateMassiveSP",
                SqlHelper.SqlParameter("FltID", obj.FltID),
                SqlHelper.SqlParameter("FltHectares", obj.FltHectares),
                SqlHelper.SqlParameter("FltHectaresFull", obj.FltHectaresFull),
                SqlHelper.SqlParameter("FltPlants", obj.FltPlants),
                SqlHelper.SqlParameter("FltSowingYear", obj.FltSowingYear),
                SqlHelper.SqlParameter("FltFlow", obj.FltFlow),
                SqlHelper.SqlParameter("FltCylinder", obj.FltCylinder),
                SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
            );
        }
    }
}
