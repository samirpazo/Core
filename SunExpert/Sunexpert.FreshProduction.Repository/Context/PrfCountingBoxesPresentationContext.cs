using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public void PrfCountingBoxesPresentation_S(PrfCountingBoxesPresentation cbp)
        {

            SqlHelper.ExecuteSqlCommand(
                this,
                "PrfCountingBoxesPresentation_I",
                SqlHelper.SqlParameter("CbpCode", cbp.CbpCode),
                SqlHelper.SqlParameter("UsrCreateID", cbp.UsrCreateID),
                SqlHelper.SqlParameter("TypeDestiny", cbp.TypeDestiny),
                SqlHelper.SqlParameter("TypeLine", cbp.TypeLine),
                SqlHelper.SqlParameter("TypeBelt", cbp.TypeBelt),
                SqlHelper.SqlParameter("PrcID", cbp.PrcID),
                SqlHelper.SqlParameter("TypeCaliber", cbp.TypeCaliber),
                SqlHelper.SqlParameter("TrnID", cbp.TrnID),
                SqlHelper.SqlParameter("TypeArea", cbp.TypeArea)

                );

        }


        public List<PrfCountingBoxesPresentationCE> PrfCountingBoxesPresentation_PackingBoxes(PrfCountingBoxesPresentationCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "PrfCountingBoxesPresentation_PackingBoxes"
                   , SqlHelper.SqlParameter("TypeView", obj.TypeView)
                   , SqlHelper.SqlParameter("LinePacking", obj.LinePacking)
                   , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                   , SqlHelper.SqlParameter("TypeLine", obj.TypeLine)
                   , SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
                   , SqlHelper.SqlParameter("CbpBeginDate", obj.CbpBeginDate)
                   , SqlHelper.SqlParameter("PrcID", obj.PrcID)
                   , SqlHelper.SqlParameter("StartHour", obj.StartHour)
                   , SqlHelper.SqlParameter("EndHour", obj.EndHour)
                );

            List<PrfCountingBoxesPresentationCE> dta = ObjContext.Translate<PrfCountingBoxesPresentationCE>(reader).ToList();
            reader.NextResult();

            if (dta != null)
            {
                foreach (var item in dta)
                {
                    item.details = ObjContext.Translate<PrfCountingBoxesPresentationCE>(reader).ToList();
                }
            }


            return dta;
        }


        #region Paginacion
        public DataTableAdapter PrfCountingBoxesPresentation_P(DataTableRequest dt)
        {
            PrfCountingBoxesPresentationFilter usr = dt.GetFilter<PrfCountingBoxesPresentationFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfCountingBoxesPresentation_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("CbpNumberDocument", usr.CbpNumberDocument)
                , SqlHelper.SqlParameter("TypeDestiny", usr.TypeDestiny)
                , SqlHelper.SqlParameter("TypeLine", usr.TypeLine)
                , SqlHelper.SqlParameter("TypeBelt", usr.TypeBelt)
                , SqlHelper.SqlParameter("TypeTurn", usr.TypeTurn)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfCountingBoxesPresentationCE> list = ObjContext.Translate<PrfCountingBoxesPresentationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }

        public DataTableAdapter PrfCountingBoxesConsolidated_P(DataTableRequest dt)
        {
            PrfCountingBoxesPresentationFilter usr = dt.GetFilter<PrfCountingBoxesPresentationFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfCountingBoxesConsolidated_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("CbpNumberDocument", usr.CbpNumberDocument)
                , SqlHelper.SqlParameter("TypeDestiny", usr.TypeDestiny)
                , SqlHelper.SqlParameter("TypeLine", usr.TypeLine)
                , SqlHelper.SqlParameter("TypeBelt", usr.TypeBelt)
                , SqlHelper.SqlParameter("CbpBeginDate", usr.CbpBeginDate)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfCountingBoxesPresentationCE> list = ObjContext.Translate<PrfCountingBoxesPresentationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        #endregion

    }
}
