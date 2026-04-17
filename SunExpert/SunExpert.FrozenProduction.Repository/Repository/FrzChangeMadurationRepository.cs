namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public int FrzChangeMaduration_Save(int IDMaturation, int IDPallet, int type, int LlpID, int requestID, int TypeStateMp, int TypeCultive, int VrtID)
        {
            return _DbContext.FrzChangeMaduration_Save(IDMaturation, IDPallet, type, LlpID, requestID, TypeStateMp, TypeCultive, VrtID);
        }
    }
}
