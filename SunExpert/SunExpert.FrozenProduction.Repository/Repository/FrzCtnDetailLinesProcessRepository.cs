using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public FrzCtnDetailLinesProcessCE FrzCtnTablesByGroup(FrzCtnDetailLinesProcessCE obj)
        {
            return _DbContext.FrzCtnTablesByGroup(obj);
        }


        //public int FrzCtnTransferGroup_Upd(int PgdID, int PdgID, int UsrCreateID, int UsrUpdateID)
        public int FrzCtnTransferGroup_Upd(FrzCtnDetailLinesProcessCE obj)
        {
            //return _DbContext.FrzCtnTransferGroup_Upd(PgdID, PdgID, UsrCreateID, UsrUpdateID);
            return _DbContext.FrzCtnTransferGroup_Upd(obj);
        }
    }
}
