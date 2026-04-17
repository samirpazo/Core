using System.Data;
using SunExpert.Framework.Sql;
using SunExpert.Sale.Domain.Filter;

namespace SunExpert.Sale.Repository
{
    public partial class SaleContext
    {
        #region SIRE
        public DataTable AccSire_List(AccSireFilter fil)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "AccSire_List"
                    , SqlHelper.SqlParameter("BeginDate", fil.BeginDate)
                    , SqlHelper.SqlParameter("EndDate", fil.EndDate)
                );

            DataTable dta = new DataTable();
            dta.Load(reader);
            return dta;
        }
        #endregion
    }
}
