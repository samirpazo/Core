namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        int FrzChangeMaduration_Save(int IDMaturation, int IDPallet, int type, int LlpID, int requestID, int TypeStateMp, int TypeCultive, int VrtID);
    }
}
