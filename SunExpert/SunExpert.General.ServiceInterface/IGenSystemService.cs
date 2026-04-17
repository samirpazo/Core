using System.Data;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        #region ZONE company - system - component
        DataTableAdapter GenZoneCompany_P(DataTableRequest dt);
        DataTableAdapter GenSystem_P(DataTableRequest dt);
        DataTableAdapter GenSystemComponent_P(DataTableRequest dt);

        void GenZoneCompany_Save(GenZoneCompany obj);
        void GenSystemComponent_save(GenSystemComponent obj);
        void GenSystem_Save(GenSystem obj);
        //inicio ingrid
        DataTable GenZoneCompanyReportReceive();
        //fin Ingrid
        #endregion
    }
}
