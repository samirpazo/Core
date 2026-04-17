using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasProducerByPagination(DataTableRequest dt)
        {
            TasAgriculturalFarmCE usr = dt.GetFilter<TasAgriculturalFarmCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasProducerCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("FagID", usr.FagID)
                , SqlHelper.SqlParameter("IsPrimary", usr.IsPrimary)
                , SqlHelper.SqlParameter("PrdStatusSap", usr.PrdStatusSap)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasProducerCE> list = ObjContext.Translate<TasProducerCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public TasProducerCE TasProducerS(string dni)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "TasVProductor_List",
                SqlHelper.SqlParameter("@dni", dni)
                );

            TasProducerCE tasp = ObjContext.Translate<TasProducerCE>(reader).FirstOrDefault();

            return tasp;
        }


        public void CreateProducerSAP(TasProducer obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "TasCreateProducerSAP",
                SqlHelper.SqlParameter("@PrdCardName", obj.PrdCardName),
                SqlHelper.SqlParameter("@PrdID", obj.PrdID)
                );

        }

        public TasProducerBankCE TasProducerBank_S(int PrdID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "TasProducerBank_S",
                SqlHelper.SqlParameter("PrdID", PrdID)
                );

            TasProducerBankCE list = ObjContext.Translate<TasProducerBankCE>(reader).FirstOrDefault();

            return list;
        }
    }
}
