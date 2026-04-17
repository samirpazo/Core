using System.Collections.Generic;
using System.Data;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {


        public List<PrfCoolingChamberCE> PrfCoolingChamber_L(PrfCoolingChamberFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfCoolingChamber_L",
                    SqlHelper.SqlParameter("ChaID", obj.ChaID)
                    , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                    , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                    , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                    , SqlHelper.SqlParameter("InCamera", obj.InCamera)

                );

            List<PrfCoolingChamberCE> list = ObjContext.Translate<PrfCoolingChamberCE>(reader).ToList();

            return list;
        }


        #region Paginación
        public DataTableAdapter PrfCoolingChamber_P(DataTableRequest dtr)
        {
            PrfCoolingChamberFilter obj = dtr.GetFilter<PrfCoolingChamberFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "PrfCoolingChamber_P"
                    , SqlHelper.SqlParameter("Length", dtr.length)
                    , SqlHelper.SqlParameter("Start", dtr.start)
                    , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                    , SqlHelper.SqlParameter("Search", dtr.searchText)
                    , SqlHelper.SqlParameter("ChaID", obj.ChaID)
                    , SqlHelper.SqlParameter("UwoCustomerID", obj.UwoCustomerID)
                    , SqlHelper.SqlParameter("PppPrePackingNumber", obj.PppPrePackingNumber)
                    
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfCoolingChamberCE> list = ObjContext.Translate<PrfCoolingChamberCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }
        #endregion


        #region Cooling Chamber - Cargar Informacion de Pallet en Camara
        public PrfCoolingChamberCE PrfCoolingChamberPalletInCamera_S(PrfCoolingChamberFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfCoolingChamberInCamera_S",
                    SqlHelper.SqlParameter("PltID", obj.PltID)

                );

            PrfCoolingChamberCE resul = ObjContext.Translate<PrfCoolingChamberCE>(reader).FirstOrDefault();

            return resul;
        }

        #endregion


        #region reporte - distribución de pallets y medida de temperatura en tunel
        public DataTable PrfDistributionPalletTemperatureTunnelReport(int ChaID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfPalletTemperatureInTunnel_R",
                    SqlHelper.SqlParameter("ChaID", ChaID)

                );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #endregion


        #region reporte - Control de temperatura en camara de producto terminado
        public DataTable PrfControlTemperatureChamberProductFinishReport(int ChaID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfPalletTemperatureInChamber_R",
                    SqlHelper.SqlParameter("ChaID", ChaID)

                );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #endregion


        #region - Reporte de productividad de tunel
        public List<PrfCoolingChamberBatchExcelCE> PrfCoolingChamberBatch_Report(PrfCoolingChamberBatchFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfCoolingChamberBatch_Report",
                    SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", obj.DateEnd),
                    SqlHelper.SqlParameter("ChaID", obj.ChaID)
                );

            return ObjContext.Translate<PrfCoolingChamberBatchExcelCE>(reader).ToList();
        }
        #endregion


    }
}
