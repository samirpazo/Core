using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region Tank - Lista de Canastillas formadas
        public List<PrfTankLayetteCE> PrfTankLayette_S(PrfTankFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTankLayette_S"
                 , SqlHelper.SqlParameter("TypeDestinyName", obj.TypeDestinyName)
            );

            return ObjContext.Translate<PrfTankLayetteCE>(reader).ToList();
        }
        #endregion

        #region Tank - Listar todas los tanques
        public List<PrfTankCE> PrfTank_L(string typeDestinyName)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfTank_L"
                    , SqlHelper.SqlParameter("TypeDestinyName", typeDestinyName)
                );

            List<PrfTankCE> list = ObjContext.Translate<PrfTankCE>(reader).ToList();

            return list;
        }

        #endregion

        #region Tank - listar todas las canastillas asignadas a un tanque
        public List<PrfTankDetailCE> PrfTankDetail_S(int TnkID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTankDetail_S"
                , SqlHelper.SqlParameter("TnkID", TnkID)
            );

            return ObjContext.Translate<PrfTankDetailCE>(reader).ToList();
        }
        #endregion

        public DataTableAdapter PrfTank_P(DataTableRequest dt)
        {
            PrfPackingFilter obj = dt.GetFilter<PrfPackingFilter>();
            List<PrfPackingCE> list;
            int rt = 0;

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTank_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)


            //, SqlHelper.SqlParameter("typeBalance", obj.cBalance)
            );

            rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            list = ObjContext.Translate<PrfPackingCE>(reader).ToList();


            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
