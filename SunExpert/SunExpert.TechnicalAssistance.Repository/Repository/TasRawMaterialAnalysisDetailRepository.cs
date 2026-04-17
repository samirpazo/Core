using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasRawMaterialAnalysisDetail_P(DataTableRequest dtr)
        {
            return _DbContext.TasRawMaterialAnalysisDetail_P(dtr);
        }
    }
}
