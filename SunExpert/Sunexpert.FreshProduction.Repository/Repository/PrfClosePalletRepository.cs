using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using Sunexpert.FreshProduction.Domain.Customize;
using System.Data.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public List<PrfClosePallet> PrfClosePallet_L(PrfClosePalletFilter obj)
        {
            return _DbContext.PrfClosePallet_L(obj);
        }
    }
}