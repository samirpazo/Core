using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfSupplyingDetail_P(DataTableRequest dt)
        {
            PrfSupplyingDetailCE obj = dt.GetFilter<PrfSupplyingDetailCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "PrfSupplyingDetail_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText),
                SqlHelper.SqlParameter("BeginDate", obj.BeginDate),
                SqlHelper.SqlParameter("EndDate", obj.EndDate),
                SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny),
                SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop),
                SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive),
                SqlHelper.SqlParameter("VrtID", obj.VrtID)

                );
            int rp = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfSupplyingDetailCE> list = ObjContext.Translate<PrfSupplyingDetailCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rp);

            return dta;
        }



        #region Supplying - Listar detalles de Parihuelas para abastecer a Empaque
        public List<PrfSupplyingDetailCE> PrfSupplyingDetail_S(int LlpID, byte TypeDestiny)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfSupplyingByLote_S",
                     SqlHelper.SqlParameter("LlpID", LlpID)
                   , SqlHelper.SqlParameter("TypeDestiny", TypeDestiny)
                );

            List<PrfSupplyingDetailCE> list = ObjContext.Translate<PrfSupplyingDetailCE>(reader).ToList();

            return list;
        }
        #endregion
    }
}
