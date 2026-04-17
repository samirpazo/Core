using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        TasTypeCertificationDetail TypeCertificationDetail_Save(TasTypeCertificationDetail obj);
        DataTableAdapter TypeCertificationDetail_P(DataTableRequest dr);
    }
}
