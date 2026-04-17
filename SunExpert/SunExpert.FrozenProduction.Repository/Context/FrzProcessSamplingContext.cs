using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    //public class FrzProcessSamplingContext
    public partial class FrozenProductionContext
    {
        public List<FrzProcessSamplingCE> FrzCtnLinesProcessSampling_L(FrzProcessSamplingCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzCtnLinesProcessSampling_L"
                /* , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                 , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                 , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                 , SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)*/
                );

            return ObjContext.Translate<FrzProcessSamplingCE>(reader).ToList();
        }


        public DataTableAdapter FrzCtnProcessSampling_P(DataTableRequest dt)
        {
            FrzProcessSamplingCE filter = dt.GetFilter<FrzProcessSamplingCE>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzCtnProcessSampling_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzProcessSamplingCE> list = ObjContext.Translate<FrzProcessSamplingCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }



        /////

        /* public FrzProcessSamplingCE FrzProcessSamplingById_S(FrzProcessSamplingCE filter)
         {

             var reader = SqlHelper.ExecuteDataReader(this
                 , "FrzProcessSamplingById_S"
                 , SqlHelper.SqlParameter("RcfID", filter.RcfID)
                 );

             var obj = ObjContext.Translate<FrzProcessSamplingCE>(reader).FirstOrDefault();

             reader.NextResult();

             obj.Detail = ObjContext.Translate<FrzProcessSamplingDetailCE>(reader).ToList();

             return obj;
         }*/


        public List<FrzProcessSamplingCE> FrzCtnLinesProcessSampling_List(FrzProcessSamplingCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "FrzCtnLinesProcessSampling_List"
            //, SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
            , SqlHelper.SqlParameter("ClpID", obj.ClpID)
            , SqlHelper.SqlParameter("DtbID", obj.DtbID)
            , SqlHelper.SqlParameter("PchID", obj.PchID)



           );

            List<FrzProcessSamplingCE> list = ObjContext.Translate<FrzProcessSamplingCE>(reader).ToList();

            return list;
        }

        public List<FrzCtnLinesProcessCE> FrzCtnProcessSampling_ListPeriod(FrzProcessSamplingCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                   , "FrzCtnProcessSampling_ListPeriod"
                   , SqlHelper.SqlParameter("ClpID", obj.ClpID)
           );

            List<FrzCtnLinesProcessCE> list = ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();

            return list;
        }

    }
}
