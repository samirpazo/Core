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
        DataTableAdapter TasRawMaterialAnalysis_P(DataTableRequest dtr);
        TasRawMaterialAnalysis TasRawMaterialAnalysis_S(TasRawMaterialAnalysis obj);
    }
}
