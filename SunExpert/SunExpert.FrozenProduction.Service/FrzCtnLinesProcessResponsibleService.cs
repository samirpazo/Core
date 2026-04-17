using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public FrzCtnLinesProcess FrzCtnLinesProcessResponsible_Save(FrzCtnLinesProcess obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    var list = obj.FrzCtnLinesProcessResponsibleDetail;

                    foreach (var item in list)
                    {
                        item.ClpID = obj.ClpID;
                        if (item.LprID == 0)
                        {
                            uow.FrozenProductionRepository.Add(item);
                        }
                        else
                        {
                            uow.FrozenProductionRepository.Attach(item);

                        }

                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }


        public List<FrzCtnLinesProcessResponsibleDetailCE> FrzCtnLinesProcessResponsible_L(FrzCtnLinesProcessResponsibleDetailCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCtnLinesProcessResponsible_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
