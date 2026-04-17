using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    //internal class FrzchamberdispatchtunnelsLevelRepository
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzchamberdispatchtunnelsLevel_P(DataTableRequest obj)
        {
            return _DbContext.FrzchamberdispatchtunnelsLevel_P(obj);
        }
    }
}
