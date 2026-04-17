using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasReceptionTransfer_P(DataTableRequest dtr)
        {
            return _DbContext.TasReceptionTransfer_P(dtr);
        }
    }
}
