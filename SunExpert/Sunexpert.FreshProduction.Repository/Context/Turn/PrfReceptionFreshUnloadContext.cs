using System.Collections.Generic;
using System.Data;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfReceptionFreshUnload_P(DataTableRequest dt)
        {
            PrfReceptionFreshUnloadCE usr = dt.GetFilter<PrfReceptionFreshUnloadCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionFreshUnload_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                 , SqlHelper.SqlParameter("TrnID", usr.TrnID)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfReceptionFreshUnloadCE> list = ObjContext.Translate<PrfReceptionFreshUnloadCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public DataTable PrfReceptionFreshUnload_R(PrfReceptionFreshUnloadCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "PrfReceptionFreshUnload_R"
               , SqlHelper.SqlParameter("TrnID", obj.TrnID)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        #region - verificar si la reception ya tiene un inicio de descarga
        public PrfReceptionFreshUnloadCE PrfReceptionFreshUnload_SearchByRcfID(int RcfID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfReceptionFreshUnload_SearchByRcfID",
                    SqlHelper.SqlParameter("RcfID", RcfID)
                );

            return ObjContext.Translate<PrfReceptionFreshUnloadCE>(reader).FirstOrDefault();
        }
        #endregion

        #region - obtener flujo de un camion por numero de guia
        public List<PrfReceptionFreshUnloadExcelCE> PrfReceptionFreshUnload_L(PrfReceptionFreshUnloadFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfReceptionFreshUnload_L",
                    SqlHelper.SqlParameter("guia", obj.guia),
                    SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", obj.DateEnd),
                    SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
                );

            return ObjContext.Translate<PrfReceptionFreshUnloadExcelCE>(reader).ToList();
        }
        #endregion


        #region Reception Unload - Cargar Placa
        public List<PrfReceptionUnloadGuideCE> PrfReceptionUnloadGuide_L(PrfReceptionUnloadGuideCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfReceptionUnloadGuide_L"
                );

            return ObjContext.Translate<PrfReceptionUnloadGuideCE>(reader).ToList();
        }
        #endregion

        public int PrfReceptionUnloadGuide_GetNumberPersonByGang(int AtaID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfReceptionUnloadGuide_GetNumberPersonByGang",
                    SqlHelper.SqlParameter("AtaID", AtaID)
                );

            return ObjContext.Translate<int>(reader).FirstOrDefault();
        }
    }
}
