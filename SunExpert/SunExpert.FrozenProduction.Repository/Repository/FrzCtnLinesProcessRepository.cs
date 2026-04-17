using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzCtnLinesProcess_P(DataTableRequest dt)
        {
            return _DbContext.FrzCtnLinesProcess_P(dt);
        }

        public List<FrzDollTableVP_ListCE> FrzDollTableVP_List(FrzDollTableVP_ListFilter obj)
        {
            return _DbContext.FrzDollTableVP_List(obj);
        }

        public List<FrzCtnLinesProcessCE> FrzCtnLineIdCat_L(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnLineIdCat_L(obj);
        }


        public List<FrzCtnLinesProcessCE> FrzCtnListLines_L(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnListLines_L(obj);
        }


        public List<FrzCtnLinesProcessCE> FrzCtnListTablesBy_ID(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnListTablesBy_ID(obj);
        }


        public List<FrzCtnLinesProcessCE> FrzCtnCmptGroupPerson(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnCmptGroupPerson(obj);
        }


        public List<FrzCtnLinesProcessCE> FrzCtnGroupsByTables_ID(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnGroupsByTables_ID(obj);
        }


        public List<FrzCtnLinesProcessCE> FrzCtnExitCatByCategory_ID(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnExitCatByCategory_ID(obj);
        }

        #region Obtener las lineas de producción activas
        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcess_ListActive(FrzCtnLinesProcessCE fil)
        {
            return _DbContext.FrzCtnLinesProcess_ListActive(fil);
        }
        #endregion


        public int FrzCtnLinesProcess_SaveTrfs(int PgdID, int PdgIDOrigin, int PdgIDDestiny, int UsrCreateID, int UsrUpdateID, int ClpID, DateTime LpmHourTransferPerson, int TrnID, int? CttID)
        {
            return _DbContext.FrzCtnLinesProcess_SaveTrfs(PgdID, PdgIDOrigin, PdgIDDestiny, UsrCreateID, UsrUpdateID, ClpID, LpmHourTransferPerson, TrnID, CttID);
        }

        public FrzProductionLineInitialCE FrzProductionLineInitial(FrzProductionLineInitialCE obj)
        {
            return _DbContext.FrzProductionLineInitial(obj);
        }


        public int FrzCtnAssistanceGroupPerson_I(int PgdID, int ClpID, int PdgID, DateTime LpmHourInitial, int UsrCreateID, int UsrUpdateID)
        {
            return _DbContext.FrzCtnAssistanceGroupPerson_I(PgdID, ClpID, PdgID, LpmHourInitial, UsrCreateID, UsrUpdateID);
        }


        public int FrzCtnObservationsTables_I(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnObservationsTables_I(obj);
        }


        public List<FrzCtnLinesProcessCE> FrzCtnObservationsTables_L(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnObservationsTables_L(obj);
        }

        public FrzCtnLinesProcessCE FrzCtnLinesProcess_Start(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnLinesProcess_Start(obj);
        }

        public FrzCtnLinesProcessCE FrzCtnLinesProcess_End(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnLinesProcess_End(obj);
        }

        public FrzCtnLinesProcessCE FrzCtnLinesProcessEnd(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnLinesProcessEnd(obj);
        }

        public FrzCtnLinesProcessCE FrzCtnLinesProcessEnd_L(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnLinesProcessEnd_L(obj);
        }

        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfigHour_L(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnLinesProcessConfigHour_L(obj);
        }

        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfInitial_L(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnLinesProcessConfInitial_L(obj);
        }
        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfigHour_Lst(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnLinesProcessConfigHour_Lst(obj);
        }

        public List<FrzProductionLineCE> FrzCtnListLines_LinesCreated(FrzCtnLinesProcessCE obj)
        {
            return _DbContext.FrzCtnListLines_LinesCreated(obj);
        }

        public async Task<FrzDollTableCE> getDataLine(FrzCtnLinesProcessCE obj)
        {
            return await _DbContext.getDataLine(obj);
        }

    }
}
