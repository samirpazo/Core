using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public DataTableAdapter FrzSelectionLot_P(DataTableRequest dt)
        {

            FrzSelectionLotFilter obj = dt.GetFilter<FrzSelectionLotFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzSelectionLot_P"
                     , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                    , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzSelectionLotCE> list = ObjContext.Translate<FrzSelectionLotCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        #region Company - Datos de la empresa
        public PrfCompanyCE PrfCompany_GetCompany()
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfCompany_GetCompany"
                );

            PrfCompanyCE dta = ObjContext.Translate<PrfCompanyCE>(reader).FirstOrDefault();

            return dta;
        }
        #endregion


    }
}
