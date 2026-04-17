using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public int FrzChangeMaduration_Save(int IDMaturation, int IDPallet, int type, int LlpID, int requestID, int TypeStateMp, int TypeCultive, int VrtID)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.FrozenProductionRepository.FrzChangeMaduration_Save(IDMaturation, IDPallet, type, LlpID, requestID, TypeStateMp, TypeCultive, VrtID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return 0;
        }

        public int FrzChangeMaduration_Save_Group(List<FrzMaturationTunnelPalletCE> objs, int IDPallet, int type, int requestID, int TypeStateMp)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    foreach (var item in objs)
                    {
                        int? IDMaturation = 0;
                        if (item.MtpID != null)
                        {
                            IDMaturation = item.MtpID;
                        }
                        if (item.McpID != null)
                        {
                            IDMaturation = item.McpID;
                        }
                        if (item.MapID != null)
                        {
                            IDMaturation = item.MapID;
                        }
                        uow.FrozenProductionRepository.FrzChangeMaduration_Save(IDMaturation ?? 0, IDPallet, type, item.LlpID ?? 0, requestID, TypeStateMp, item.TypeCultive ?? 0, item.VrtID ?? 0);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return 0;
        }


    }
}
