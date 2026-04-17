using System.Collections.Generic;
using System.Data;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        #region Agregar observaciones a un cargo
        GenPositionObservation GenPositionObservation_Save(GenPositionObservation obj);
        #endregion

        #region Listar observaciondes por puesto
        List<GenPositionObservationCE> GenPositionObservation_L(GenPositionObservationFilter filter);
        List<GenPositionFunctionRecordCE> GenPositionObservation_L_R(GenPositionFunctionRecordCE filter);

        List<GenPositionReportRecordCE> GenPositionreport_L_R(GenPositionReportRecordCE filter);
        List<GenPositionIndicatorRecordCE> GenPositionIndicator_L_R(GenPositionIndicatorRecordCE filter);
        List<GenPositionProfileRecordCE> GenPositionProfile_L_R(GenPositionProfileRecordCE filter);

        #endregion

        #region GenPosition
        List<GenLaborRegimeCE> GenLaborRegimeList();
        DataTableAdapter GenPositionByPagination(DataTableRequest dt);
        GenPositionCE GenPositionReport(GenPositionCE obj);
        int GenPositionInsert(GenPosition pst, int usrCreate);
        int GenPositionUpdate(GenPosition pst, int usrUpdate);
        GenPositionCriticCE GenPositionByID(int PstID);
        GenPositionCE GenPositionRecord(int PstID);
        List<GenPositionCE> GenPositionsOrganization(byte TypePosition);
        GenPositionCE GenPositionParent(GenPositionCE obj);
        DataTable GenPositionsExport();
        List<GenPositionReportCE> GenPositionReports(GenPosition obj);
        #endregion
        #region GenPositionFunctions
        DataTableAdapter GenPositionFunctionByPagination(DataTableRequest dt);
        List<GenPositionFunctionCE> GenPositionFunctionsPrincipal(GenPosition obj);
        int GenPositionFunctionInsert(GenPositionFunction pfn, int usrCreate);
        int GenPositionFunctionUpdate(GenPositionFunction pfn, int usrUpdate);
        #endregion
        #region GenPositionProfiles
        DataTableAdapter GenPositionProfileByPagination(DataTableRequest dt, GenPosition obj);
        List<GenPositionProfileCE> GenPositionProfilesDetail(GenPosition obj, int group);
        int GenPositionProfileInsert(GenPositionProfile ppr, int usrCreate);
        int GenPositionProfileUpdate(GenPositionProfile ppr, int usrUpdate);
        #endregion
        #region GenPositionReport
        DataTableAdapter GenPositionReportByPagination(DataTableRequest dt, GenPosition obj);
        int GenPositionReportInsert(GenPositionReport rpp, int usrCreate);
        int GenPositionReportUpdate(GenPositionReport rpp, int usrUpdate);
        #endregion
        #region GenPositionWorkingConditions
        DataTableAdapter GenPositionWorkingConditionByPagination(DataTableRequest dt, GenPosition obj);
        int GenPositionWorkingConditionInsert(GenPositionWorkingCondition pwc, int usrCreate);
        int GenPositionWorkingConditionUpdate(GenPositionWorkingCondition pwc, int usrUpdate);
        #endregion
        #region GenPositionBackground
        int GenPositionBackgroundSave(GenPositionBackground pwc, int usrCreate);
        DataTableAdapter GenPositionBackgroundByPagination(DataTableRequest dt, GenPosition obj);
        #endregion
        #region GenPositionIndicator
        DataTableAdapter GenPositionIndicatorP(DataTableRequest dt);
        int GenPositionIndicatorSave(GenPositionIndicator pwc);
        #endregion

        DataTable GenPositionsReportExport(GenPositionCE obj);
        DataTable GenPosition_SaveMassive(GenPositionCE obj);
        GenPositionProfileAllCE GenPositionProfileCE_PO(int PstID);
        GenPositionCE GenPosition_StructureDetailByPstID(int PstID);
        GenPositionCE GenPosition_GetPositionDescriptionByPstID(int PstID);
        GenPositionPrintPackageCE GenPosition_PrintPackage(int ReqID, int PstID, string printType);
    }
}
