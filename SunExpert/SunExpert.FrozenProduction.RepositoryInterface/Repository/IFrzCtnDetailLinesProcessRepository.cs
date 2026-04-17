using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        FrzCtnDetailLinesProcessCE FrzCtnTablesByGroup(FrzCtnDetailLinesProcessCE obj);


        //int FrzCtnTransferGroup_Upd( int PdgID, int UsrCreateID, int UsrUpdateID);
        int FrzCtnTransferGroup_Upd(FrzCtnDetailLinesProcessCE obj);
    }
}
