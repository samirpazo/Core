using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter ConfigurationPrice_P(DataTableRequest dtr)
        {
            TasConfigurationPriseCE usr = dtr.GetFilter<TasConfigurationPriseCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasConfigurationPrice_P"
                , SqlHelper.SqlParameter("Length", dtr.length)
                , SqlHelper.SqlParameter("Start", dtr.start)
                , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                , SqlHelper.SqlParameter("Search", dtr.searchText)
                , SqlHelper.SqlParameter("TypePrice", usr.TypePrice)
                , SqlHelper.SqlParameter("CrtID", usr.CrtID)
                , SqlHelper.SqlParameter("PrdID", usr.PrdID)
                , SqlHelper.SqlParameter("VrtID", usr.VrtID)
                , SqlHelper.SqlParameter("TypeDestiny", usr.TypeDestiny)
                , SqlHelper.SqlParameter("TypeCrop", usr.TypeCrop)
                , SqlHelper.SqlParameter("TypeCurrency", usr.TypeCurrency)
                , SqlHelper.SqlParameter("ZneID", usr.ZneID)
                , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasConfigurationPriseCE> list = new List<TasConfigurationPriseCE>();

            if (reader.HasRows)
            {
                list = ObjContext.Translate<TasConfigurationPriseCE>(reader).ToList();
            }

            ////List<TasConfigurationPriseCE> list = ObjContext.Translate<TasConfigurationPriseCE>(reader).ToList();

            //DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            //return dta;

            //int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            //reader.NextResult();

            //List<TasConfigurationPriseCE> list = ObjContext.Translate<TasConfigurationPriseCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
        public List<TasPaymentCategoryCE> Payment_list(string search, int typeCultive, int TypeDestiny)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "TasPaymentCategoryDetail_L",
                SqlHelper.SqlParameter("@TypeCultive", typeCultive),
                SqlHelper.SqlParameter("@TypeDestiny", TypeDestiny),
                SqlHelper.SqlParameter("@Search", search));
            List<TasPaymentCategoryCE> list = ObjContext.Translate<TasPaymentCategoryCE>(reader).ToList();
            return list;
        }


        #region Configuration Price - Verificar si existen precios espciales
        public TasConfigurationPriceExistsCE TasConfigurationPrice_Exsists()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                                                    "TasConfiurationPriceExists");

            return ObjContext.Translate<TasConfigurationPriceExistsCE>(reader).FirstOrDefault();
        }
        #endregion

        #region Configuration Price - Grabar Alerta de precio no existe
        public void TasConfigurationPriceAlert_Save(int UsrCreateID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                                                    "TasConfiurationPriceAlert_I"
                                                    , SqlHelper.SqlParameter("UsrCreateID", UsrCreateID));
        }
        #endregion

    }
}
