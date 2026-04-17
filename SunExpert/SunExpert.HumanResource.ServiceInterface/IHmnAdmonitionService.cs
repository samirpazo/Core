using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        //class IHmnAdmonitionService
        #region Admonition
        DataTableAdapter HmnAdmonitionByPagination(DataTableRequest dtr, HmnAdmonitionCE obj);
        HmnAdmonitionCE HmnAdminitionByNtpID(int NtpID);
        HmnAdmonitionCE HmnAdmonitionCERecord(HmnAdmonitionCE obj);
        HmnAdmonition HmnAdmonitionInsert(HmnAdmonition adm, int usrCreate);
        HmnAdmonition HmnAdmonitionUpdate(HmnAdmonition adm, int usrUpdate);
        HmnAdmonitionCE HmnAdmonitionCE_Admonition(HmnAdmonitionCE obj);
        DataTable HmnAdmonitionReportReceive(HmnAdmonitionCE obj);
        #endregion
        #region AdmonitionDocument
        DataTableAdapter HmnAdmonitionDocumentCEByAdmonitionPagination(DataTableRequest dtr);
        HmnAdmonitionDocument HmnAdmonitionDocumentInsert(HmnAdmonitionDocument hdc, int usrCreate);
        HmnAdmonitionDocument HmnAdmonitionDocumentUpdate(HmnAdmonitionDocument hdc, int usrUpdate);
        #endregion
        HmnAdmonitionCE HmnAdmonition_changeStatus(HmnAdmonitionCE obj);

    }
}
