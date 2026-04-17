using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        DataTableAdapter TasRawMaterialAnalysisDetail_P(DataTableRequest dtr);
        TasRawMaterialAnalysisDetail TasRawMaterialAnalysisDetail_S(TasRawMaterialAnalysisDetail obj);
    }
}
