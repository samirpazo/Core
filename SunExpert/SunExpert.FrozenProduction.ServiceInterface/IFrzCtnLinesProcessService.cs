using System.Collections.Generic;
using System.Threading.Tasks;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzCtnLinesProcess FrzCtnLinesProcess_Save(FrzCtnLinesProcess obj);

        DataTableAdapter FrzCtnLinesProcess_P(DataTableRequest dr);

        List<FrzDollTableVP_ListCE> FrzDollTableVP_List(FrzDollTableVP_ListFilter obj);

        List<FrzCtnLinesProcessCE> FrzCtnLineIdCat_L(FrzCtnLinesProcessCE obj);


        List<FrzCtnLinesProcessCE> FrzCtnListLines_L(FrzCtnLinesProcessCE obj);


        List<FrzCtnLinesProcessCE> FrzCtnListTablesBy_ID(FrzCtnLinesProcessCE obj);


        List<FrzCtnLinesProcessCE> FrzCtnCmptGroupPerson(FrzCtnLinesProcessCE obj);


        List<FrzCtnLinesProcessCE> FrzCtnGroupsByTables_ID(FrzCtnLinesProcessCE obj);


        List<FrzCtnLinesProcessCE> FrzCtnExitCatByCategory_ID(FrzCtnLinesProcessCE obj);


        #region Obtener las lineas de producción activas
        List<FrzCtnLinesProcessCE> FrzCtnLinesProcess_ListActive(FrzCtnLinesProcessCE fil);
        #endregion


        int FrzCtnLinesProcess_SaveTrfs(FrzCtnLinesProcessCE obj);

        FrzProductionLineInitialCE FrzProductionLineInitial(FrzProductionLineInitialCE obj);

        int FrzCtnAssistanceGroupPerson_I(FrzCtnLinesProcessCE obj);

        int FrzCtnObservationsTables_I(FrzCtnLinesProcessCE obj);

        List<FrzCtnLinesProcessCE> FrzCtnObservationsTables_L(FrzCtnLinesProcessCE obj);

        FrzCtnLinesProcessCE FrzCtnLinesProcess_Start(FrzCtnLinesProcessCE obj);

        FrzCtnLinesProcessCE FrzCtnLinesProcess_End(FrzCtnLinesProcessCE obj);

        FrzCtnLinesProcessCE FrzCtnLinesProcessEnd(FrzCtnLinesProcessCE obj);

        FrzCtnLinesProcessCE FrzCtnLinesProcessEnd_L(FrzCtnLinesProcessCE obj);

        List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfigHour_L(FrzCtnLinesProcessCE obj);

        List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfInitial_L(FrzCtnLinesProcessCE obj);

        List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfigHour_Lst(FrzCtnLinesProcessCE obj);

        List<FrzProductionLineCE> FrzCtnListLines_LinesCreated(FrzCtnLinesProcessCE obj);
        Task<FrzDollTableCE> getDataLine(FrzCtnLinesProcessCE obj);

    }
}
