using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Quality.Domain.Customize;
using SunExpert.Quality.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Quality.Repository
{
    public partial class QualityContext
    {
        public DataTableAdapter QaRawMaterialSupplier_P(DataTableRequest dtr)
        {
            var flt = dtr.GetFilter<QaRawMaterialSupplierFilter>();
            var reader = SqlHelper.ExecuteDataReader(
            this, "QaRawMaterialSuppliers_P"
                , SqlHelper.SqlParameter("length", dtr.length)
                , SqlHelper.SqlParameter("Start", dtr.start)
                , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                , SqlHelper.SqlParameter("Search", flt.Search)
                , SqlHelper.SqlParameter("CmaID", flt.CmaID)
                //, SqlHelper.SqlParameter("TypeCultive", flt.TypeCultive)
                //, SqlHelper.SqlParameter("TypeCrop", flt.TypeCrop)
                , SqlHelper.SqlParameter("Status", flt.Status)
                , SqlHelper.SqlParameter("BeginStart", flt.BeginStart)
                , SqlHelper.SqlParameter("BeginDate", flt.BeginDate)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<QaRawMaterialSupplierCE> list = ObjContext.Translate<QaRawMaterialSupplierCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<QaRawMaterialSupplierCE> QaRawMaterialSupplier_L(QaRawMaterialSupplierFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "QaRawMaterialSuppliers_L"
                , SqlHelper.SqlParameter("Search", flt.Search)
                , SqlHelper.SqlParameter("CmaID", flt.CmaID)
                //, SqlHelper.SqlParameter("TypeCultive", flt.TypeCultive)
                //, SqlHelper.SqlParameter("TypeCrop", flt.TypeCrop)
                , SqlHelper.SqlParameter("Status", flt.Status)
                , SqlHelper.SqlParameter("BeginStart", flt.BeginStart)
                , SqlHelper.SqlParameter("BeginDate", flt.BeginDate)
              );

            List<QaRawMaterialSupplierCE> list = ObjContext.Translate<QaRawMaterialSupplierCE>(reader).ToList();

            return list;
        }
    }
}
