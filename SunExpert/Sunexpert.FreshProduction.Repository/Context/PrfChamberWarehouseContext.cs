using SunExpert.Framework.Sql;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region Paginación
        public DataTableAdapter PrfChamberWarehouse_P(DataTableRequest dtr)
        {
            PrfCoolingChamberFilter obj = dtr.GetFilter<PrfCoolingChamberFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                    , "PrfChamberWarehouse_P"
                    , SqlHelper.SqlParameter("Length", dtr.length)
                    , SqlHelper.SqlParameter("Start", dtr.start)
                    , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                    , SqlHelper.SqlParameter("Search", dtr.searchText)
                    , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                    , SqlHelper.SqlParameter("UwoCustomerID", obj.UwoCustomerID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfCoolingChamberCE> list = ObjContext.Translate<PrfCoolingChamberCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }
        #endregion

        public List<PrfChamberWarehouseCE> PrfChamberWarehouse_ByPltCorrelative(int PltCorrelative, int TypeDestiny)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfChamberWarehouse_ByPltCorrelative",
                     SqlHelper.SqlParameter("PltCorrelative", PltCorrelative),
                     SqlHelper.SqlParameter("TypeDestiny", TypeDestiny)
                );
            List<PrfChamberWarehouseCE> list = ObjContext.Translate<PrfChamberWarehouseCE>(reader).ToList();

            return list;
        }

        public PrfCoolingChamber PrfChamberWarehouse_S(PrfCoolingChamber obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "PrfChamberWarehouse_S"
                , SqlHelper.SqlParameter("CocID", obj.CocID)
                , SqlHelper.SqlParameter("PltID", obj.PltID)
                , SqlHelper.SqlParameter("ChaID", obj.ChaID)
                , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
            );

            return obj;

        }
    }
}
