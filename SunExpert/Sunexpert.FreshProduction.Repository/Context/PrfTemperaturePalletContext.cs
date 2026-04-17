using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region Temperature Pallet - Paginated
        public DataTableAdapter PrfTemperaturePallet_P(DataTableRequest dt)
        {
            PrfTemperaturePalletFilter obj = dt.GetFilter<PrfTemperaturePalletFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTemperaturePallet_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("CocID", obj.CocID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfTemperaturePalletPulpeCE> list = ObjContext.Translate<PrfTemperaturePalletPulpeCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion


        #region Listar temperaturas por camara
        public List<PrfTemperaturePalletEnvironmentCE> PrfCoolingChamberTempEnvironment_L(PrfTemperaturePalletEnvironmentCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfCoolingChamberTempEnvironment_L"
                , SqlHelper.SqlParameter("ChaID", obj.ChaID)
            );

            List<PrfTemperaturePalletEnvironmentCE> list = ObjContext.Translate<PrfTemperaturePalletEnvironmentCE>(reader).ToList();

            return list;
        }
        #endregion


        #region Listar temperaturas de pulpa por camara
        public List<PrfTemperaturePalletPulpeCE> PrfCoolingChamberTempPulpe_L(PrfTemperaturePalletPulpeCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfCoolingChamberTempPulpe_L"
                , SqlHelper.SqlParameter("ChaID", obj.ChaID)
            );

            List<PrfTemperaturePalletPulpeCE> list = ObjContext.Translate<PrfTemperaturePalletPulpeCE>(reader).ToList();

            return list;
        }
        #endregion


    }
}
