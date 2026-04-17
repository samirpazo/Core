using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region Paginación
        public DataTableAdapter PrfChamberWarehouse_P(DataTableRequest dtr)
        {
            return _DbContext.PrfChamberWarehouse_P(dtr);
        }
        #endregion

        public List<PrfChamberWarehouseCE> PrfChamberWarehouse_ByPltCorrelative(int PltCorrelative, int TypeDestiny)
        {
            return _DbContext.PrfChamberWarehouse_ByPltCorrelative(PltCorrelative, TypeDestiny);
        }

        public PrfCoolingChamber PrfChamberWarehouse_S(PrfCoolingChamber obj)
        {
            return _DbContext.PrfChamberWarehouse_S(obj);
        }
    }
}
