using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        #region HmnHouseholdAllowance
        DataTableAdapter HmnHouseholdAllowanceByPagination(DataTableRequest dtr, int parameter);
        HmnHouseholdAllowance HmnHouseholdAllowanceInsert(HmnHouseholdAllowance had, int usrCreate);
        HmnHouseholdAllowance HmnHouseholdAllowanceUpdate(HmnHouseholdAllowance had, int usrUpdate);
        HmnHouseHoldAllowanceCE HmnHouseHoldAllowanceCERecord(HmnHouseHoldAllowanceCE had);

        #endregion
        #region Report
        DataTable HmnHouseholdAllowanceReportReceive(HmnHouseholdAllowance obj);
        DataTable HmnHouseholdAllowanceReport18Years(HmnHouseholdAllowance obj);
        DataTable HmnHouseHoldAllowanceReport_Only18Years();
        DataTable HmnHouseholdAllowanceReportChild(HmnHouseholdAllowance obj);
        #endregion

        #region HmnHouseholdAllowanceDetail
        DataTableAdapter HmnHouseholdAllowanceDetailByPagination(DataTableRequest dt, HmnHouseHoldAllowanceDetailCE had);
        HmnHouseholdAllowanceDetail HmnHouseholdAllowanceDetailInsert(HmnHouseholdAllowanceDetail had, int usrCreate);
        HmnHouseholdAllowanceDetail HmnHouseholdAllowanceDetailUpdate(HmnHouseholdAllowanceDetail had, int usrUpdate);
        #endregion

        #region HouseHoldAllowanceDocument
        HmnHouseholdAllowanceDocument HmnHouseholdAllowanceDocumentSave(HmnHouseholdAllowanceDocument hdc, int usrCreate);
        DataTableAdapter HmnHouseholdAllowanceDocumentByPagination(DataTableRequest dtr);
        #endregion
    }
}
