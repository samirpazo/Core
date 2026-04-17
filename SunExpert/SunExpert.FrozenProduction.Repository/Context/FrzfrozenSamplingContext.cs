using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTable PrfReport_sampling_RPdf(FrzfrozenSamplingCE obj)
        {
            if (obj.TypeCultive == 3)
            {
                var reader = SqlHelper.ExecuteDataReader(this
                   , "FrzSamplingReceptionPalta_Report"
                    //, SqlHelper.SqlParameter("RcfID", obj.RcfID)
                    , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                    , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               //, SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
               );

                DataTable rt = new DataTable();
                rt.Load(reader);
                return rt;
            }
            else
            {
                var reader = SqlHelper.ExecuteDataReader(this
                   , "FrzSamplingReceptionMangoes_Report"
                     , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                    , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               );

                DataTable rt = new DataTable();
                rt.Load(reader);
                return rt;
            }


        }
        public DataTableAdapter FrzfrozenSampling_P(DataTableRequest dt)
        {
            FrzfrozenSamplingCE usr = dt.GetFilter<FrzfrozenSamplingCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzfrozenSampling_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

                , SqlHelper.SqlParameter("MtpID", usr.MtpID)
                , SqlHelper.SqlParameter("LlpID", usr.LlpID)
                , SqlHelper.SqlParameter("DateBegin", usr.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", usr.DateEnd)
                , SqlHelper.SqlParameter("TypeTurn", usr.TypeTurn)
                , SqlHelper.SqlParameter("ItemStatePallet", usr.ItemStatePallet)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzfrozenSamplingCE> list = ObjContext.Translate<FrzfrozenSamplingCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public FrzfrozenSamplingCE FrzfrozenSampling_S(FrzfrozenSamplingCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzfrozenSampling_S"
                  //falta agregar el Typeship 
                  , SqlHelper.SqlParameter("TypeShip", dt.TypeShip)
                , SqlHelper.SqlParameter("RcfID", dt.RcfID)
                , SqlHelper.SqlParameter("PseID", dt.PseID)
                , SqlHelper.SqlParameter("FfsID", dt.FfsID)
                , SqlHelper.SqlParameter("MtpStatus", dt.MtpStatus)
                , SqlHelper.SqlParameter("MtpID", dt.MtpID)
                );

            FrzfrozenSamplingCE list = ObjContext.Translate<FrzfrozenSamplingCE>(reader).FirstOrDefault();
            reader.NextResult();

            if (list != null)
            {
                list.DataBrixFrozen = ObjContext.Translate<FrzBrixFrozenCE>(reader).ToList();
                reader.NextResult();

                list.DataColorFrozen = ObjContext.Translate<FrzColorFrozenCE>(reader).ToList();
                reader.NextResult();

                list.DataDamageFrozen = ObjContext.Translate<FrzDamageFrozenCE>(reader).ToList();
                reader.NextResult();


                list.DataMaturityFrozen = ObjContext.Translate<FrzMaturityFrozenCE>(reader).ToList();
                reader.NextResult();

                list.DataSizeFrozen = ObjContext.Translate<FrzSizeFrozenCE>(reader).ToList();
                reader.NextResult();


                if (dt.TypeShip == 2)
                {

                    list.DataAcidityFrozen = ObjContext.Translate<FrzAcidityFrozenCE>(reader).ToList();
                    reader.NextResult();
                }
                else
                {
                    list.DataFirmnessFrozen = ObjContext.Translate<FrzFirmnessFrozenCE>(reader).ToList();
                    reader.NextResult();

                    list.DataTasteFrozen = ObjContext.Translate<FrzTasteFrozenCE>(reader).ToList();
                    reader.NextResult();

                    list.DataPhFrozen = ObjContext.Translate<FrzPhFrozenCE>(reader).ToList();
                    reader.NextResult();

                    list.DataAcidityFrozen = ObjContext.Translate<FrzAcidityFrozenCE>(reader).ToList();
                    reader.NextResult();
                }
            }

            return list;
        }


        public FrzfrozenSamplingCE samplingSearch_LlpID(FrzfrozenSamplingCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzfrozenSampling_S_LlpID"
                  //falta agregar el Typeship 
                  , SqlHelper.SqlParameter("TypeShip", dt.TypeShip)
                , SqlHelper.SqlParameter("LlpID", dt.LlpID)
                //, SqlHelper.SqlParameter("PseID", dt.PseID)
                //, SqlHelper.SqlParameter("FfsID", dt.FfsID)
                , SqlHelper.SqlParameter("MtpStatus", dt.MtpStatus)
                //, SqlHelper.SqlParameter("MtpID", dt.MtpID)
                );

            FrzfrozenSamplingCE list = ObjContext.Translate<FrzfrozenSamplingCE>(reader).FirstOrDefault();
            reader.NextResult();

            if (list != null)
            {
                list.DataBrixFrozen = ObjContext.Translate<FrzBrixFrozenCE>(reader).ToList();
                reader.NextResult();

                list.DataColorFrozen = ObjContext.Translate<FrzColorFrozenCE>(reader).ToList();
                reader.NextResult();

                list.DataDamageFrozen = ObjContext.Translate<FrzDamageFrozenCE>(reader).ToList();
                reader.NextResult();


                list.DataMaturityFrozen = ObjContext.Translate<FrzMaturityFrozenCE>(reader).ToList();
                reader.NextResult();

                list.DataSizeFrozen = ObjContext.Translate<FrzSizeFrozenCE>(reader).ToList();
                reader.NextResult();


                if (dt.TypeShip == 2)
                {

                    list.DataAcidityFrozen = ObjContext.Translate<FrzAcidityFrozenCE>(reader).ToList();
                    reader.NextResult();
                }
                else
                {
                    list.DataFirmnessFrozen = ObjContext.Translate<FrzFirmnessFrozenCE>(reader).ToList();
                    reader.NextResult();

                    list.DataTasteFrozen = ObjContext.Translate<FrzTasteFrozenCE>(reader).ToList();
                    reader.NextResult();

                    list.DataPhFrozen = ObjContext.Translate<FrzPhFrozenCE>(reader).ToList();
                    reader.NextResult();

                    list.DataAcidityFrozen = ObjContext.Translate<FrzAcidityFrozenCE>(reader).ToList();
                    reader.NextResult();
                }
            }

            return list;
        }

    }
}
