using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        DataTableAdapter GenNumerationDocumentByPagination(DataTableRequest dt);
        GenNumerationDocumentCE GenNumerationDocumentCurrent(GenNumerationDocumentCE obj);
        GenNumerationDocument GenNumerationDocumentInsert(GenNumerationDocument ndc, int usrCreate);
        GenNumerationDocument GenNumerationDocumentUpdate(GenNumerationDocument ndc, int usrUpdate);
    }
}
