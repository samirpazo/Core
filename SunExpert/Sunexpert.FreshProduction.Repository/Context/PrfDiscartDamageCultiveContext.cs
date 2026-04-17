using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public DataTableAdapter PrfDiscartDamageCultive_P(DataTableRequest dtr)
        {

            PrfDiscartDamageCultiveCE filter = dtr.GetFilter<PrfDiscartDamageCultiveCE>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfDiscartDamageCultive_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("TypeDamage", filter.TypeDamage),
                    SqlHelper.SqlParameter("TypeCultive", filter.TypeCultive)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfDiscartDamageCultiveCE> list = ObjContext.Translate<PrfDiscartDamageCultiveCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }


        public List<PrfDiscartDamageCultiveCE> PrfDiscartDamageCultive_L(byte TypeCultive, int RcfID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfDiscartDamageCultive_L",
                    SqlHelper.SqlParameter("TypeCultive", TypeCultive)
                    , SqlHelper.SqlParameter("RcfID", RcfID)
                );

            List<PrfLotDiscartDamage> list = ObjContext.Translate<PrfLotDiscartDamage>(reader).ToList();

            //reader.NextResult();

            //if(list != null)
            //{
            //    list.
            //    List<PrfDiscartDamageCultiveCE> resul = ObjContext.Translate<PrfDiscartDamageCultiveCE>(reader).ToList();
            //}





            return null;
        }


    }
}
