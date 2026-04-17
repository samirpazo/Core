using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        TasTypeCertification TypeCertification_Save(TasTypeCertification obj);
        DataTableAdapter TypeCertification_P(DataTableRequest dr);
    }
}
