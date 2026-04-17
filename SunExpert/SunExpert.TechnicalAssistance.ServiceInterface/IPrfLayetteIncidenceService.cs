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
        PrfLayetteIncidence PrfLayetteIncidence_Save(PrfLayetteIncidence obj);
        DataTableAdapter PrfLayetteIncidence_P(DataTableRequest dr);
    }
}

