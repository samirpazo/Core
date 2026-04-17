using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnDangerSST_P(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnDangerSST_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnDangerSSTCE> list = ObjContext.Translate<HmnDangerSSTCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }

        public DataTableAdapter HmnDangerSSTDetail_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnDangerSSTFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnDangerSSTDetail_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("DgsID", filter.DgsID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnDangerSSTDetailCE> list = ObjContext.Translate<HmnDangerSSTDetailCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }

        public DataTableAdapter HmnDangerSSTRecommendation_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnDangerSSTFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnDangerSSTRecommendation_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("DgsID", filter.DgsID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnDangerSSTRecommendation> list = ObjContext.Translate<HmnDangerSSTRecommendation>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }

        public HmnDangerSSTDataCE HmnDangerSST_L(HmnDangerSSTDataCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "HmnDangerSST_L",
                SqlHelper.SqlParameter("AreID", obj.AreID),
                SqlHelper.SqlParameter("PstID", obj.PstID)
            );
            // Obtener dato principal
            HmnDangerSSTDataCE result = ObjContext.Translate<HmnDangerSSTDataCE>(reader).FirstOrDefault();
            if (result != null)
            {
                // Obtener detalles
                reader.NextResult();
                result.DangerSSTDetail = ObjContext.Translate<HmnDangerSSTDetailCE>(reader).ToList();
                // Obtener recomendaciones
                reader.NextResult();
                result.DangerSSTRecommendation = ObjContext.Translate<HmnDangerSSTRecommendation>(reader).ToList();
            }
            return result;
        }
        public HmnDangerSST HmnDangerSST_Duplicate(HmnDangerSST obj)
        {
            SqlHelper.ExecuteSqlCommand(this
                , "HmnDangerSST_Duplicate"
                , SqlHelper.SqlParameter("DgsID", obj.DgsID)
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("PstID", obj.PstID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
            );

            return obj;
        }
    }
}
