using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        /*public FrzChamberIncomePalletCE FrzCameraIncomePallet_Search(int PapID)
        {
            return _DbContext.FrzCameraIncomePallet_Search(PapID);
        }*/

        public List<FrzChamberIncomePalletCE> getTunnelChamber(FrzChamberIncomePalletCE obj)
        {
            return _DbContext.getTunnelChamber(obj);
        }

        public List<FrzChamberIncomePalletCE> getPalletBygroupID(FrzChamberIncomePalletCE obj)
        {
            return _DbContext.getPalletBygroupID(obj);
        }

        public FrzChamberIncomePalletCE getDataPallet(FrzChamberIncomePalletCE obj)
        {
            return _DbContext.getDataPallet(obj);
        }


        /*public DataTableAdapter FrzAssingBingToLine_P(DataTableRequest dr)
        {
            return _DbContext.FrzAssingBingToLine_P(dr);
        }*/
    }
}
