using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public FrzDistributionBoxesPalletsCE FrzDistributionBoxesPallets_I(FrzDistributionBoxesPalletsCE obj)
        {
            return _DbContext.FrzDistributionBoxesPallets_I(obj);
        }
        public List<FrzDistributionBoxesPalletsCE> FrzDistributionBoxesPallets_L(FrzDistributionBoxesPalletsCE obj)
        {
            return _DbContext.FrzDistributionBoxesPallets_L(obj);
        }
        public FrzDistributionBoxesPalletsCE FrzDistributionBoxesPallets_U(FrzDistributionBoxesPalletsCE obj)
        {
            return _DbContext.FrzDistributionBoxesPallets_U(obj);
        }
        public int FrzDistributionBoxesPallets_RDST(int CipID, int CipIDOrigin, int CountOfDivide, int NumberBoxes, decimal WeightNetBoxes, int UsrUpdateID, int UsrCreateID)
        {
            return _DbContext.FrzDistributionBoxesPallets_RDST(CipID, CipIDOrigin, CountOfDivide, NumberBoxes, WeightNetBoxes, UsrUpdateID, UsrCreateID);
        }
        public int FrzDistributionBoxesPallets_EndProcess(int DbpID, int UsrUpdateID)
        {
            return _DbContext.FrzDistributionBoxesPallets_EndProcess(DbpID, UsrUpdateID);
        }




    }
}
