using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region Reception Fresh - Driver
        public List<PrfReceptionFreshDriverCE> PrfReceptionFreshDriver_S(PrfReceptionFreshDriverCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionFreshDriver_S"
                , SqlHelper.SqlParameter("AdvPlaqueVehicle", obj.AdvPlaqueVehicle)
                , SqlHelper.SqlParameter("DriverName", obj.DriverName)
            );
            List<PrfReceptionFreshDriverCE> list = ObjContext.Translate<PrfReceptionFreshDriverCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Reception Fresh
        //Validated Reception
        #region ValidatedReceptionFresh
        public int PrfReceptionValidatedDocuments(int xFlag, string xNumberHarvestGuide)
        {
            int resul;
            var reader = SqlHelper.ExecuteDataReader(this
               , "PrfReceptionFresh_V"
               , SqlHelper.SqlParameter("@xFlag", xFlag)
               , SqlHelper.SqlParameter("@xCriterio", xNumberHarvestGuide)
            );
            resul = ObjContext.Translate<int>(reader).FirstOrDefault();
            return resul;


        }

        public int PrfReceptionValidatedHarvestedCots(int xFlag, string xHarvestNumberProgramming)
        {
            int resul;
            var reader = SqlHelper.ExecuteDataReader(this
               , "PrfReceptionFresh_V"
               , SqlHelper.SqlParameter("@xFlag", xFlag)
               , SqlHelper.SqlParameter("@xCriterio", xHarvestNumberProgramming)
            );
            resul = ObjContext.Translate<int>(reader).FirstOrDefault();
            return resul;


        }

        #endregion

        #region Reception Fresh - Paginated
        public DataTableAdapter PrfReceptionFresh_P(DataTableRequest dt)
        {
            //PrfReceptionFreshCE filter = dt.GetFilter<PrfReceptionFreshCE>();
            PrfReceptionFreshFilter obj = dt.GetFilter<PrfReceptionFreshFilter>();
            //if (obj.cState == 2) { obj.cState = 0; }

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionFresh_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("xTypeServiceID", obj.cTypeServiceID)
                //, SqlHelper.SqlParameter("xFundMaquiladorID", obj.cFundoMaquiladorID)
                , SqlHelper.SqlParameter("xDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("xDateFinal", obj.cDateFin)
                //, SqlHelper.SqlParameter("xDestinyID", obj.cDestiny)
                //, SqlHelper.SqlParameter("xState", obj.cState)
                , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("VrtID", obj.VrtID)
                , SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant)
                //, SqlHelper.SqlParameter("filterAll", obj.filterAll)
                , SqlHelper.SqlParameter("TcrID", obj.TcrID)
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                 , SqlHelper.SqlParameter("TypeState", obj.TypeState)
                 , SqlHelper.SqlParameter("RcfStatusSap", obj.RcfStatusSap)
                 , SqlHelper.SqlParameter("TypeBaler", obj.TypeBaler)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfReceptionFreshCE> list = ObjContext.Translate<PrfReceptionFreshCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion

        #endregion

        #region Reception Fresh - Gang
        public List<PrfReceptionFreshGangCE> PrfReceptionFreshGang_S(PrfReceptionFreshGangCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionFreshGang_S"
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
            );

            return ObjContext.Translate<PrfReceptionFreshGangCE>(reader).ToList();
        }
        #endregion

        #region Reception Fresh - Transport
        public List<PrfReceptionFreshTransportCE> PrfReceptionFreshTransport_S(PrfReceptionFreshTransportCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionFreshTransport_S"
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
            );

            return ObjContext.Translate<PrfReceptionFreshTransportCE>(reader).ToList();
        }
        #endregion

        #region Reporte de Pesado
        public List<PrfReceptionFreshHeavyCE> PrfReceptionFreshHeavy_R(PrfReceptionFreshFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionFreshHeavy_R"
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                 , SqlHelper.SqlParameter("cDateEnd", obj.cDateFin)
                 , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
            );

            return ObjContext.Translate<PrfReceptionFreshHeavyCE>(reader).ToList();
        }
        #endregion

        #region Reception Fresh - Save Derive Frozen
        public PrfReceptionFreshDeriveFrozen PrfReceptionFresh_DeriveFrozen(PrfReceptionFreshDeriveFrozen obj)
        {
            SqlHelper.ExecuteSqlCommand(this
                , "PrfReceptionFresh_DeriveFrozen"
                , SqlHelper.SqlParameter("RcfGngID", obj.RcfGngID)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                , SqlHelper.SqlParameter("numberGuideInternal", obj.numberGuideInternal)
                , SqlHelper.SqlParameter("GrossWeight", obj.GrossWeight)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID));

            return obj;
        }
        #endregion

        #region Reception Fresh - Otener guias que se han modificado
        public List<PrfReceptionFreshAnalysisGuideCE> TasReceptionFreshAnalysisGuide_L(PrfReceptionFreshFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionFreshAnalysisGuide_L"
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
            );

            return ObjContext.Translate<PrfReceptionFreshAnalysisGuideCE>(reader).ToList();
        }
        #endregion

        #region Habilitar o deshabilitar  RcfID
        public List<PrfReceptionFreshCE> HabilitarLoteReceptionFresh(PrfReceptionFreshFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfUpdateRcfState"
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("status", obj.status)
                , SqlHelper.SqlParameter("UserID", obj.UserID)
            );

            return ObjContext.Translate<PrfReceptionFreshCE>(reader).ToList();
        }
        #endregion
        #region Reception Fresh - List Cantidad de Kilos 
        public List<PrfReceptionFreshKGCE> PrfReceptionFreshKG_L(PrfReceptionFreshFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionFreshKG_L"
                , SqlHelper.SqlParameter("ViewZonLocation", obj.ViewZonLocation)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("TrnID", obj.TrnID)

            );

            return ObjContext.Translate<PrfReceptionFreshKGCE>(reader).ToList();
        }
        #endregion

        #region Reception Fresh - Transfer
        public PrfReceptionFreshTransferCE TasReceptionFresh_Transfer(PrfReceptionFreshTransferCE obj)
        {
            SqlHelper.ExecuteSqlCommand(this
                , "PrfReceptionFresh_Transfer"
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID));

            return obj;
        }
        #endregion

        /***************** CONGELADO **********************/
        #region Reception - List Cantidad de Kilos 
        public List<PrfReceptionFreshKGCE> FrzReceptionKG_L(PrfReceptionFreshFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzReceptionKG_L"
                , SqlHelper.SqlParameter("ViewZonLocation", obj.ViewZonLocation)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("TrnID", obj.TrnID)

            );

            return ObjContext.Translate<PrfReceptionFreshKGCE>(reader).ToList();
        }
        #endregion

        public PrfReceptionFreshCE PrfReceptionFresh_syncLot(PrfReceptionFreshCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionFresh_syncLot"
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("FltID", obj.FltID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)

            );

            return ObjContext.Translate<PrfReceptionFreshCE>(reader).FirstOrDefault();
        }

        public void GenerateCorrelative_S(PrfReceptionFreshCorrelative obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionFreshCorrelative_S"
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                , SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
            );
        }

        public DataTable PrfReportPagination(PrfReceptionFreshCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "PrfReceptionFresh_R"
                     , SqlHelper.SqlParameter("RcfID", obj.RcfID)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        #region Recepcion Frescos Leyner
        public List<PrfReceptionFreshCE> PrfReceptionFresh_L(PrfReceptionFreshFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionFresh_L"
                //, SqlHelper.SqlParameter("Search", flt.searchText)
                , SqlHelper.SqlParameter("xTypeServiceID", flt.cTypeServiceID)
                , SqlHelper.SqlParameter("xDateInitial", flt.cDateInitial)
                , SqlHelper.SqlParameter("xDateFinal", flt.cDateFin)
                , SqlHelper.SqlParameter("TypeCrop", flt.TypeCrop)
                , SqlHelper.SqlParameter("TypeCultive", flt.TypeCultive)
                , SqlHelper.SqlParameter("VrtID", flt.VrtID)
                , SqlHelper.SqlParameter("TypeProcessingPlant", flt.TypeProcessingPlant)
                , SqlHelper.SqlParameter("TcrID", flt.TcrID)
                , SqlHelper.SqlParameter("TypeDestiny", flt.TypeDestiny)
                , SqlHelper.SqlParameter("TypeState", flt.TypeState)
                , SqlHelper.SqlParameter("RcfStatusSap", flt.RcfStatusSap)
                , SqlHelper.SqlParameter("TypePrice", flt.TypePrice)
                //, SqlHelper.SqlParameter("TypeShip", flt.TypeShip)
                , SqlHelper.SqlParameter("TypeZonLocation", flt.TypeZonLocation)
                , SqlHelper.SqlParameter("PrdID", flt.PrfID) //<-- ProductorFundo -->
                , SqlHelper.SqlParameter("TypeNegociation", flt.TypeNegociation)
            );

            return ObjContext.Translate<PrfReceptionFreshCE>(reader).ToList();
        }
        #endregion
    }
}
