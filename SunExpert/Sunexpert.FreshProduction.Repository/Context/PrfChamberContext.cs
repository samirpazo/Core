using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public DataTableAdapter PrfChamber_P(DataTableRequest dtr)
        {

            PrfChamberCE cha = new PrfChamberCE();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfChamber_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfChamberCE> list = ObjContext.Translate<PrfChamberCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }



        public List<PrfChamberCE> PrfChamber_L(PrfChamberCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "PrfChamber_L"
                    , SqlHelper.SqlParameter("TypeDestiny", filter.TypeDestiny)
                );

            List<PrfChamberCE> list = ObjContext.Translate<PrfChamberCE>(reader).ToList();

            return list;
        }


        #region Camaras psoiciones de Pallet
        public DataTableAdapter PrfChamberPosition_P(DataTableRequest dtr)
        {

            PrfChamberPositionCE cha = dtr.GetFilter<PrfChamberPositionCE>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfChamberPosition_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("ChaID", cha.ChaID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfChamberPositionCE> list = ObjContext.Translate<PrfChamberPositionCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
        #endregion


        #region CARGAR PALLET CON POSCIONES ASIGNADA EN CAMARA
        public List<PrfCoolingChamberCE> PrfCoolingChamberPosition_L(int ChpID, int? ChaID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfCoolingChamberPosition_L"
                    , SqlHelper.SqlParameter("ChpID", ChpID)
                    , SqlHelper.SqlParameter("ChaID", ChaID)
                );

            List<PrfCoolingChamberCE> list = ObjContext.Translate<PrfCoolingChamberCE>(reader).ToList();

            return list;
        }

        #endregion


        #region Cargar todas las posiciones de un cmaara
        public List<PrfChamberPositionCE> PrfChamberPosition_L(PrfChamberPositionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfChamberPosition_L"
                    , SqlHelper.SqlParameter("SitrapID", obj.ChaID)
                );

            List<PrfChamberPositionCE> list = ObjContext.Translate<PrfChamberPositionCE>(reader).ToList();
            if (list != null)
            {
                foreach (var item in list)
                {
                    item.children = PrfCoolingChamberPosition_L(item.ChpID, item.ChaID);
                }
            }

            return list;
        }
        #endregion

    }
}
